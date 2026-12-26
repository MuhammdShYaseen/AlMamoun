using AlMamoun.Domain.Settings.CustomFields;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Settings;

/// <summary>
/// قيم الحقول الإضافية في البطاقات والمستندات. تستعملها خدمة كل بطاقة عند القراءة والحفظ والحذف.
/// في الفواتير والسندات لا يظهر من الحقول إلا ما اختير في النمط. المصدر: rep_GetCustomFieldForMapping و rep_GetSelectedCustomField.
/// </summary>
public sealed class CustomFieldEditor(
    IRepository<CustomFieldMapping> mappings,
    IRepository<CustomField> fields,
    IRepository<CustomFieldValue> listValues,
    IRepository<CustomFieldSelection> selections,
    ICustomFieldStore store)
{
    // ── القيم ────────────────────────────────────────────────────────────────

    /// <param name="typeId">نمط الفاتورة أو السند.</param>
    // المصدر: PrcGetCFBillRecToPrint و prcGetEntryCFsToPrint و PrcGetCFMatRecToPrint
    internal async Task<IReadOnlyList<CustomFieldValueResponse>> GetAsync(
        CustomFieldTarget target, Guid ownerId, CancellationToken ct, Guid? typeId = null)
    {
        if (await FindLinkAsync(target, ct) is not { } link)
            return [];
        var all = await LoadFieldsAsync(link.CustomFieldGroupId, ct);
        var shown = await ShownAsync(all, typeId, ct);
        var stored = await store.GetAsync(link.CustomFieldTable, ownerId, ct);
        // قيمة محفوظة في حقل أُخفي من النمط لاحقاً تبقى ظاهرة
        return [.. all.Select(f => (Field: f, Value: f.Read(stored.GetValueOrDefault(f.ColumnName))))
            .Where(x => x.Value is not null || shown.Contains(x.Field.Id))
            .Select(x => new CustomFieldValueResponse(x.Field.Id, LocalName.Of(x.Field.Name, x.Field.LatinName), x.Field.FieldType,
                CustomField.Write(x.Value)))];
    }

    /// <param name="requested">في التعديل: null تُبقي القيم كما هي، والحقل الذي لا يُرسل يبقى كما هو.</param>
    /// <param name="isNew">السجل الجديد يأخذ القيم الافتراضية لما لم يُرسل.</param>
    internal async Task SaveAsync(
        CustomFieldTarget target, Guid ownerId, IReadOnlyList<CustomFieldInput>? requested, bool isNew, CancellationToken ct, Guid? typeId = null)
    {
        if (requested is null && !isNew)
            return;
        requested ??= [];
        if (await FindLinkAsync(target, ct) is not { } link)
        {
            if (requested.Count > 0)
                throw new DomainException("CustomFieldUnknown", Messages.CustomFieldUnknown);
            return;
        }

        var all = await LoadFieldsAsync(link.CustomFieldGroupId, ct);
        if (all.Count == 0 && requested.Count == 0)
            return;
        var shown = await ShownAsync(all, typeId, ct);
        var stored = isNew ? new Dictionary<string, object?>() : await store.GetAsync(link.CustomFieldTable, ownerId, ct);
        var values = all.ToDictionary(f => f, f => isNew && shown.Contains(f.Id) ? f.DefaultValue : f.Read(stored.GetValueOrDefault(f.ColumnName)));
        var changed = new HashSet<CustomField>();

        foreach (var input in requested)
        {
            var field = all.Find(f => f.Id == input.FieldId) ?? throw new DomainException("CustomFieldUnknown", Messages.CustomFieldUnknown);
            var value = field.Parse(input.Value);
            if (Equals(value, values[field]))
                continue;
            if (!shown.Contains(field.Id))
                throw new DomainException("CustomFieldNotAllowed", Messages.CustomFieldNotAllowed, field);
            if (field.FieldType == CustomFieldType.List && value is string text
                && !await listValues.Query().AnyAsync(v => v.CustomFieldId == field.Id && v.Value == text, ct))
                throw new DomainException("CustomFieldList", Messages.CustomFieldNotInList, text, field);
            if (field.IsUnique && value is not null
                && await store.IsValueUsedAsync(link.CustomFieldTable, link.OriginalTable, field, value, ownerId, ct))
                throw new DomainException("CustomFieldUnique", Messages.CustomFieldRepeated, CustomField.Write(value)!, field);
            values[field] = value;
            changed.Add(field);
        }

        if (all.Find(f => f.IsMandatory && shown.Contains(f.Id) && values[f] is null) is { } missing)
            throw new DomainException("CustomFieldRequired", Messages.CustomFieldRequired, missing);
        // سجل القيم الجديد تُكتب كل أعمدته
        var isNewRow = stored.Count == 0;
        if (isNewRow || changed.Count > 0)
            await store.SaveAsync(link.CustomFieldTable, link.OriginalTable, ownerId,
                all.Where(f => isNewRow || changed.Contains(f)).ToDictionary(f => f.ColumnName, f => values[f] ?? f.EmptyValue), ct);
    }

    /// <summary>
    /// ينقل قيم مستند إلى مستند جديد: الحقول التي تظهر في نمط الجديد فقط، دون الحقول التي لا تتكرر قيمها.
    /// المصدر: prcBillCopyCustomFields و prcCopyCustomFields.
    /// </summary>
    internal async Task CopyAsync(CustomFieldTarget target, Guid fromId, Guid toId, Guid toTypeId, CancellationToken ct)
    {
        List<CustomFieldInput> values = [];
        if (await FindLinkAsync(target, ct) is { } link)
        {
            var all = await LoadFieldsAsync(link.CustomFieldGroupId, ct);
            var shown = await ShownAsync(all, toTypeId, ct);
            var stored = await store.GetAsync(link.CustomFieldTable, fromId, ct);
            if (stored.Count > 0)
                values = [.. all.Where(f => shown.Contains(f.Id) && !f.IsUnique).Select(f => new CustomFieldInput
                {
                    FieldId = f.Id, Value = CustomField.Write(f.Read(stored.GetValueOrDefault(f.ColumnName)))
                })];
        }
        await SaveAsync(target, toId, values, isNew: true, ct, toTypeId);
    }

    // المصدر: الـ trigger الذي ينشئه trg_CFMapping_Insert على جدول البطاقة
    internal async Task DeleteAsync(CustomFieldTarget target, Guid ownerId, CancellationToken ct)
    {
        if (await FindLinkAsync(target, ct) is { } link)
            await store.DeleteAsync(link.CustomFieldTable, ownerId, ct);
    }

    // ── حقول النمط ───────────────────────────────────────────────────────────

    /// <summary>الحقول التي تظهر في فواتير النمط أو سنداته، بترتيبها.</summary>
    internal async Task<IReadOnlyList<Guid>> GetSelectedAsync(CustomFieldTarget target, Guid typeId, CancellationToken ct)
    {
        if (await FindLinkAsync(target, ct) is not { } link)
            return [];
        var all = await LoadFieldsAsync(link.CustomFieldGroupId, ct);
        var shown = await ShownAsync(all, typeId, ct);
        return [.. all.Select(f => f.Id).Where(shown.Contains)];
    }

    /// <param name="requested">null تُبقي الحقول الحالية.</param>
    internal async Task SetSelectedAsync(CustomFieldTarget target, Guid typeId, IReadOnlyList<Guid>? requested, CancellationToken ct)
    {
        if (requested is null)
            return;
        var allowed = await FindLinkAsync(target, ct) is { } link ? (await LoadFieldsAsync(link.CustomFieldGroupId, ct)).ConvertAll(f => f.Id) : [];
        if (requested.Any(id => !allowed.Contains(id)))
            throw new DomainException("CustomFieldUnknown", Messages.CustomFieldUnknown);
        await DeleteSelectionsAsync(typeId, ct);
        await selections.AddRangeAsync(requested.Distinct().Select(id => new CustomFieldSelection(id, typeId)), ct);
    }

    internal async Task DeleteSelectionsAsync(Guid typeId, CancellationToken ct) =>
        selections.RemoveRange(await selections.Query().Where(s => s.TypeId == typeId).ToListAsync(ct));

    // ── الشروط المحفوظة ──────────────────────────────────────────────────────

    /// <summary>رقم الحقل في بنود الشروط. المصدر: fnGetCustFld.</summary>
    internal async Task<(CustomField Field, int Number)> GetConditionFieldAsync(CustomFieldTarget target, Guid fieldId, CancellationToken ct)
    {
        if (await FindLinkAsync(target, ct) is { } link
            && (await LoadFieldsAsync(link.CustomFieldGroupId, ct)).Find(f => f.Id == fieldId) is { } field
            && (await store.GetConditionNumbersAsync(link.CustomFieldTable, ct)).TryGetValue(field.ColumnName, out var number))
            return (field, number);
        throw new DomainException("CustomFieldUnknown", Messages.CustomFieldUnknown);
    }

    /// <summary>جدول القيم، والحقول التي أرقامها في بنود الشروط.</summary>
    internal async Task<(string Table, IReadOnlyDictionary<int, CustomField> Fields)> GetConditionFieldsAsync(CustomFieldTarget target, CancellationToken ct)
    {
        if (await FindLinkAsync(target, ct) is not { } link)
            return ("", new Dictionary<int, CustomField>());
        var numbers = await store.GetConditionNumbersAsync(link.CustomFieldTable, ct);
        return (link.CustomFieldTable, (await LoadFieldsAsync(link.CustomFieldGroupId, ct)).Where(f => numbers.ContainsKey(f.ColumnName))
            .ToDictionary(f => numbers[f.ColumnName]));
    }

    // ── أدوات ────────────────────────────────────────────────────────────────

    private Task<CustomFieldMapping?> FindLinkAsync(CustomFieldTarget target, CancellationToken ct)
    {
        var table = CustomFieldTables.NameOf(target);
        return mappings.Query().AsNoTracking().FirstOrDefaultAsync(m => m.OriginalTable == table && m.IsMapped, ct);
    }

    private Task<List<CustomField>> LoadFieldsAsync(Guid groupId, CancellationToken ct) =>
        fields.Query().AsNoTracking().Where(f => f.CustomFieldGroupId == groupId).OrderBy(f => f.SortNumber).ToListAsync(ct);

    /// <summary>كل الحقول في البطاقات، والمختار منها في النمط.</summary>
    private async Task<HashSet<Guid>> ShownAsync(List<CustomField> all, Guid? typeId, CancellationToken ct) =>
        typeId is null
            ? [.. all.Select(f => f.Id)]
            : [.. await selections.Query().Where(s => s.TypeId == typeId && s.IsSelected).Select(s => s.CustomFieldId).ToListAsync(ct)];
}
