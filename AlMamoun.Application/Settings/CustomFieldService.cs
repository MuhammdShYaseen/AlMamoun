using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Domain.Settings.Conditions;
using AlMamoun.Domain.Settings.CustomFields;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Settings;

/// <summary>
/// تعريف الحقول الإضافية. المصدر: rep_GetCustomField و prcDeleteCustomFieldGroup، والـ triggers على CFGroup000 و CFFlds000 و CFMapping000
/// التي تنشئ جداول القيم وأعمدتها.
/// </summary>
public sealed class CustomFieldService(
    IRepository<CustomFieldGroup> groups,
    IRepository<CustomField> fields,
    IRepository<CustomFieldValue> listValues,
    IRepository<CustomFieldMapping> mappings,
    IRepository<CustomFieldSelection> selections,
    IRepository<BillTypeCustomField> billTypeFields,
    IRepository<SavedCondition> conditions,
    ICustomFieldStore store,
    IUnitOfWork unitOfWork) : ICustomFieldService
{
    // ── القراءة ──────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<CustomFieldGroupResponse>> GetGroupsAsync(CustomFieldTarget? target = null, CancellationToken ct = default)
    {
        var all = await ReadAsync(groups.Query(), ct);
        return target is { } wanted ? [.. all.Where(g => g.Targets.Contains(wanted))] : all;
    }

    public async Task<CustomFieldGroupResponse> GetGroupAsync(Guid id, CancellationToken ct = default) =>
        (await ReadAsync(groups.Query().Where(g => g.Id == id), ct)).FirstOrDefault() ?? throw RepositoryExtensions.NotFound<CustomFieldGroup>();

    private async Task<List<CustomFieldGroupResponse>> ReadAsync(IQueryable<CustomFieldGroup> query, CancellationToken ct)
    {
        var found = await query.AsNoTracking().OrderBy(g => g.Name).ToListAsync(ct);
        var ids = found.ConvertAll(g => g.Id);
        var fieldsOf = (await fields.Query().AsNoTracking().Where(f => ids.Contains(f.CustomFieldGroupId))
            .OrderBy(f => f.SortNumber).ToListAsync(ct)).ToLookup(f => f.CustomFieldGroupId);
        var valuesOf = (await listValues.Query().AsNoTracking().OrderBy(v => v.Value).ToListAsync(ct)).ToLookup(v => v.CustomFieldId, v => v.Value);
        var targetsOf = (await mappings.Query().AsNoTracking().Where(m => m.IsMapped).ToListAsync(ct))
            .ToLookup(m => m.CustomFieldGroupId, m => CustomFieldTables.TargetOf(m.OriginalTable));

        return found.ConvertAll(g => new CustomFieldGroupResponse(g.Id, g.Name, g.LatinName,
            [.. targetsOf[g.Id].OfType<CustomFieldTarget>().Order()],
            [.. fieldsOf[g.Id].Select(f => new CustomFieldResponse(f.Id, f.Name, f.LatinName, f.FieldType, f.Format, f.IsMandatory, f.IsUnique,
                CustomField.Write(f.DefaultValue), [.. valuesOf[f.Id]]))]));
    }

    // ── المجموعات ────────────────────────────────────────────────────────────

    public Task<Guid> CreateGroupAsync(CustomFieldGroupRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var group = new CustomFieldGroup(request.Name ?? "", await groups.Query().Select(g => g.TableName).ToListAsync(ct));
            group.Update(latinName: request.LatinName);
            await groups.AddAsync(group, ct);
            await store.CreateTableAsync(group.TableName, ct);
            await SetTargetsAsync(group, request.Targets, ct);
            return group.Id;
        }, ct);

    public Task UpdateGroupAsync(Guid id, CustomFieldGroupRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var group = await groups.GetRequiredAsync(id, ct);
            group.Update(request.Name, request.LatinName);
            await SetTargetsAsync(group, request.Targets, ct);
            if (request.FieldOrder is { } order)
                await ReorderAsync(group, order, ct);
            return true;
        }, ct);

    public Task DeleteGroupAsync(Guid id, bool withValues = false, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var group = await groups.GetRequiredAsync(id, ct);
            var linked = await mappings.Query().Where(m => m.CustomFieldGroupId == id).ToListAsync(ct);
            await EnsureNotInConditionsAsync(group, linked, null, ct);
            var groupFields = await fields.Query().Where(f => f.CustomFieldGroupId == id).ToListAsync(ct);
            foreach (var field in groupFields)
                await RemoveFieldAsync(group, field, withValues, ct);
            await UnlinkAsync(linked, groupFields, ct);
            await store.DropTableAsync(group.TableName, ct);
            groups.Remove(group);
            return true;
        }, ct);

    /// <param name="requested">null تُبقي الربط الحالي.</param>
    private async Task SetTargetsAsync(CustomFieldGroup group, IReadOnlyList<CustomFieldTarget>? requested, CancellationToken ct)
    {
        if (requested is null)
            return;
        if (requested.Any(t => !Enum.IsDefined(t)))
            throw new DomainException("Required", Messages.ValueRequired, nameof(CustomFieldGroupRequest.Targets));

        var all = await mappings.Query().ToListAsync(ct);
        // الجداول التي لا نعرفها يبقى ربطها كما هو
        var removed = all.Where(m => m.CustomFieldGroupId == group.Id
            && CustomFieldTables.TargetOf(m.OriginalTable) is { } target && !requested.Contains(target)).ToList();
        await EnsureNotInConditionsAsync(group, removed, null, ct);
        await UnlinkAsync(removed, await fields.Query().Where(f => f.CustomFieldGroupId == group.Id).ToListAsync(ct), ct);

        foreach (var target in requested.Distinct())
        {
            var existing = all.Where(m => CustomFieldTables.TargetOf(m.OriginalTable) == target).ToList();
            if (existing.Any(m => m.IsMapped && m.CustomFieldGroupId == group.Id))
                continue;
            if (existing.Any(m => m.IsMapped))
                throw new DomainException("CustomFieldTarget", Messages.CustomFieldTargetUsed, target.ToText());
            // ربط ملغى من قاعدة قديمة
            await UnlinkAsync(existing, [], ct);
            await mappings.AddAsync(new CustomFieldMapping(group, target), ct);
            await store.LinkAsync(group.TableName, CustomFieldTables.NameOf(target), ct);
        }
    }

    // المصدر: trg_CFMapping_Insert
    private async Task UnlinkAsync(List<CustomFieldMapping> removed, List<CustomField> groupFields, CancellationToken ct)
    {
        foreach (var mapping in removed)
        {
            await store.UnlinkAsync(mapping.OriginalTable, ct);
            if (IsBill(mapping))
                await store.MoveBillColumnsAsync(groupFields.Select(f => f.SortNumber).Distinct().ToDictionary(n => n, _ => (int?)null), ct);
        }
        mappings.RemoveRange(removed);
    }

    private async Task ReorderAsync(CustomFieldGroup group, IReadOnlyList<Guid> order, CancellationToken ct)
    {
        var current = await fields.Query().Where(f => f.CustomFieldGroupId == group.Id).ToDictionaryAsync(f => f.Id, ct);
        if (order.Count != current.Count || order.Distinct().Count(current.ContainsKey) != current.Count)
            throw new DomainException("CustomFieldOrder", Messages.CustomFieldOrderInvalid, group);
        await RenumberAsync(group, [.. order.Select(id => current[id])], [], ct);
    }

    /// <summary>يرقّم الحقول بترتيبها، بدءاً من أصغر رقم موجود، ويعدّل تصاميم طباعة الفاتورة. المصدر: trg_CFFlds000_Delete.</summary>
    private async Task RenumberAsync(CustomFieldGroup group, List<CustomField> ordered, Dictionary<int, int?> moves, CancellationToken ct)
    {
        var first = ordered.Select(f => f.SortNumber).Concat(moves.Keys).DefaultIfEmpty(1).Min();
        for (var i = 0; i < ordered.Count; i++)
        {
            if (ordered[i].SortNumber == first + i)
                continue;
            moves[ordered[i].SortNumber] = first + i;
            ordered[i].MoveTo(first + i);
        }
        if (moves.Count > 0 && (await mappings.Query().Where(m => m.CustomFieldGroupId == group.Id).ToListAsync(ct)).Exists(IsBill))
            await store.MoveBillColumnsAsync(moves, ct);
    }

    // ── الحقول ───────────────────────────────────────────────────────────────

    public Task<Guid> AddFieldAsync(Guid groupId, CustomFieldRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var group = await groups.GetRequiredAsync(groupId, ct);
            var siblings = fields.Query().Where(f => f.CustomFieldGroupId == groupId);
            var field = new CustomField(groupId, request.Type, request.Name ?? "",
                await siblings.NextNumberAsync(f => f.Number, ct), await siblings.NextNumberAsync(f => f.SortNumber, ct));
            await ApplyAsync(field, request, ct);
            await fields.AddAsync(field, ct);
            await store.AddColumnAsync(group.TableName, field, (field.IsMandatory ? field.DefaultValue : null) ?? field.EmptyValue, ct);
            return field.Id;
        }, ct);

    public Task UpdateFieldAsync(Guid id, CustomFieldRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var field = await fields.GetRequiredAsync(id, ct);
            var wasUnique = field.IsUnique;
            await ApplyAsync(field, request, ct);
            if (field.IsUnique && !wasUnique
                && await store.HasRepeatedValuesAsync((await groups.GetRequiredAsync(field.CustomFieldGroupId, ct)).TableName, field, ct))
                throw new DomainException("CustomFieldUnique", Messages.CustomFieldHasRepeatedValues, field);
            return true;
        }, ct);

    public Task DeleteFieldAsync(Guid id, bool withValues = false, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var field = await fields.GetRequiredAsync(id, ct);
            var group = await groups.GetRequiredAsync(field.CustomFieldGroupId, ct);
            await EnsureNotInConditionsAsync(group, await mappings.Query().Where(m => m.CustomFieldGroupId == group.Id).ToListAsync(ct), field, ct);
            await RemoveFieldAsync(group, field, withValues, ct);
            await store.DropColumnAsync(group.TableName, field, ct);

            var rest = await fields.Query().Where(f => f.CustomFieldGroupId == group.Id && f.Id != id).OrderBy(f => f.SortNumber).ToListAsync(ct);
            await RenumberAsync(group, rest, new() { [field.SortNumber] = null }, ct);
            return true;
        }, ct);

    private async Task ApplyAsync(CustomField field, CustomFieldRequest request, CancellationToken ct)
    {
        if (request.Name is { } name && await fields.Query().AnyAsync(
            f => f.CustomFieldGroupId == field.CustomFieldGroupId && f.Name == name && f.Id != field.Id, ct))
            throw new DomainException("NameUsed", Messages.CustomFieldNameUsed, name);
        field.Update(request.Name, request.LatinName, request.Format, request.IsMandatory, request.IsUnique, request.DefaultValue);

        var values = await listValues.Query().Where(v => v.CustomFieldId == field.Id).ToListAsync(ct);
        if (request.ListValues is { } wanted)
        {
            if (field.FieldType != CustomFieldType.List && wanted.Count > 0)
                throw new DomainException("CustomFieldList", Messages.CustomFieldListOnly, field);
            listValues.RemoveRange(values);
            values = [.. wanted.Distinct().Select(v => new CustomFieldValue(field.Id, v))];
            await listValues.AddRangeAsync(values, ct);
        }
        if (field is { FieldType: CustomFieldType.List, DefaultValue: string text } && !values.Exists(v => v.Value == text))
            throw new DomainException("CustomFieldList", Messages.CustomFieldNotInList, text, field);
    }

    /// <summary>يحذف الحقل وما يتبعه، دون عموده في جدول القيم.</summary>
    private async Task RemoveFieldAsync(CustomFieldGroup group, CustomField field, bool withValues, CancellationToken ct)
    {
        if (!withValues && await store.HasValuesAsync(group.TableName, field, ct))
            throw new DomainException("CustomFieldHasData", Messages.CustomFieldHasData, field);
        listValues.RemoveRange(await listValues.Query().Where(v => v.CustomFieldId == field.Id).ToListAsync(ct));
        selections.RemoveRange(await selections.Query().Where(s => s.CustomFieldId == field.Id).ToListAsync(ct));
        billTypeFields.RemoveRange(await billTypeFields.Query().Where(f => f.CustomFieldId == field.Id).ToListAsync(ct));
        fields.Remove(field);
    }

    /// <summary>بند الشرط يحفظ رقم العمود، فحذف الحقل أو فك ربطه يجعل البند بلا معنى.</summary>
    /// <param name="field">null تعني كل حقول المجموعة.</param>
    private async Task EnsureNotInConditionsAsync(
        CustomFieldGroup group, List<CustomFieldMapping> links, CustomField? field, CancellationToken ct)
    {
        var kinds = links.Where(m => m.IsMapped).Select(m => KindOf(CustomFieldTables.TargetOf(m.OriginalTable))).OfType<SavedConditionKind>().ToList();
        if (kinds.Count == 0)
            return;
        // حقول الفواتير هي نفسها حقول الطلبيات
        if (kinds.Contains(SavedConditionKind.Bill))
            kinds.Add(SavedConditionKind.Order);
        var numbers = (await store.GetConditionNumbersAsync(group.TableName, ct))
            .Where(n => field is null || n.Key.Equals(field.ColumnName, StringComparison.OrdinalIgnoreCase)).Select(n => n.Value).ToList();
        if (await conditions.Query().FirstOrDefaultAsync(
            c => kinds.Contains(c.Kind) && c.Items.Any(i => numbers.Contains(i.FieldNumber)), ct) is { } condition)
            throw new DomainException("InUse", Messages.CustomFieldInCondition, field is null ? group : field, condition);
    }

    private static SavedConditionKind? KindOf(CustomFieldTarget? target) => target switch
    {
        CustomFieldTarget.Material => SavedConditionKind.Material,
        CustomFieldTarget.Customer => SavedConditionKind.Customer,
        CustomFieldTarget.Bill => SavedConditionKind.Bill,
        CustomFieldTarget.Voucher => SavedConditionKind.Voucher,
        _ => null
    };

    private static bool IsBill(CustomFieldMapping mapping) => CustomFieldTables.TargetOf(mapping.OriginalTable) == CustomFieldTarget.Bill;
}
