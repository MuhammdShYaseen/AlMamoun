using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Domain.Settings.Conditions;
using AlMamoun.Domain.Settings.CustomFields;

namespace AlMamoun.Application.Settings;

/// <summary>الشروط المحفوظة.</summary>
public sealed class SavedConditionService(
    IRepository<SavedCondition> conditions, ConditionFilter filter, CustomFieldEditor customFields, IUsageChecker usage,
    IUnitOfWork unitOfWork) : ISavedConditionService
{
    public async Task<IReadOnlyList<SavedConditionResponse>> GetAllAsync(SavedConditionKind? kind = null, CancellationToken ct = default) =>
        await conditions.Query().AsNoTracking().Where(c => kind == null || c.Kind == kind).OrderBy(c => c.Name)
            .Select(c => new SavedConditionResponse(c.Id, c.Kind, c.Name, c.Description, c.Date)).ToListAsync(ct);

    public async Task<SavedConditionDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var c = await conditions.GetRequiredAsync(id, ct);
        var custom = c.Items.Any(i => i.IsCustomField)
            ? (await customFields.GetConditionFieldsAsync(TargetOf(c.Kind), ct)).Fields
            : new Dictionary<int, CustomField>();
        return new SavedConditionDetails(c.Id, c.Kind, c.Name, c.Description, c.Date,
            [.. c.Items.OrderBy(i => i.Number).Select(i => new SavedConditionLine
            {
                MaterialField = c.Kind == SavedConditionKind.Material && !i.IsCustomField ? (MaterialConditionField)i.FieldNumber : null,
                CustomerField = c.Kind == SavedConditionKind.Customer && !i.IsCustomField ? (CustomerConditionField)i.FieldNumber : null,
                BillField = c.Kind == SavedConditionKind.Bill && !i.IsCustomField ? (BillConditionField)i.FieldNumber : null,
                OrderField = c.Kind == SavedConditionKind.Order && !i.IsCustomField ? (OrderConditionField)i.FieldNumber : null,
                VoucherField = c.Kind == SavedConditionKind.Voucher && !i.IsCustomField ? (VoucherConditionField)i.FieldNumber : null,
                CustomFieldId = custom.GetValueOrDefault(i.FieldNumber)?.Id,
                Operator = i.Operator, Value = i.Value, Link = Enum.IsDefined(i.Link) ? i.Link : ConditionLink.None
            })]);
    }

    public Task<Guid> CreateAsync(SavedConditionRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var condition = new SavedCondition(request.Kind ?? 0, request.Name ?? "", DateTime.Today);
            await ApplyAsync(condition, request with { Items = request.Items ?? [] }, ct);
            await conditions.AddAsync(condition, ct);
            return condition.Id;
        }, ct);

    public Task UpdateAsync(Guid id, SavedConditionRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await conditions.GetRequiredAsync(id, ct), request, ct);
            return true;
        }, ct);

    // المصدر: prcDeleteCondtion و fnCondIsUsed
    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var condition = await conditions.GetRequiredAsync(id, ct);
            if (await usage.IsUsedAsync<SavedCondition>(id, ct))
                throw new DomainException("InUse", Messages.CardInUse, condition);
            conditions.Remove(condition);
            return true;
        }, ct);

    private async Task ApplyAsync(SavedCondition condition, SavedConditionRequest request, CancellationToken ct)
    {
        condition.Update(name: request.Name, description: request.Description);
        if (request.Items is null)
            return;
        var items = new List<SavedConditionItem>();
        foreach (var line in request.Items)
        {
            var (number, value) = (FieldNumberOf(condition.Kind, line), line.Value);
            if (number is null)
            {
                (var field, number) = await customFields.GetConditionFieldAsync(TargetOf(condition.Kind), line.CustomFieldId!.Value, ct);
                value = field.ToConditionValue(line.Operator, value);
            }
            items.Add(new SavedConditionItem(number.Value, line.Operator, value, line.Link));
        }
        condition.SetItems(items);
        await filter.EnsureApplicableAsync(condition, ct);
    }

    /// <summary>null إذا كان البند على حقل إضافي.</summary>
    private static int? FieldNumberOf(SavedConditionKind kind, SavedConditionLine line)
    {
        var (number, name) = kind switch
        {
            SavedConditionKind.Material => ((int?)line.MaterialField, nameof(line.MaterialField)),
            SavedConditionKind.Customer => ((int?)line.CustomerField, nameof(line.CustomerField)),
            SavedConditionKind.Bill => ((int?)line.BillField, nameof(line.BillField)),
            SavedConditionKind.Order => ((int?)line.OrderField, nameof(line.OrderField)),
            _ => ((int?)line.VoucherField, nameof(line.VoucherField))
        };
        return number is null && line.CustomFieldId is null ? throw new DomainException("Required", Messages.ValueRequired, name) : number;
    }

    private static CustomFieldTarget TargetOf(SavedConditionKind kind) => kind switch
    {
        SavedConditionKind.Material => CustomFieldTarget.Material,
        SavedConditionKind.Customer => CustomFieldTarget.Customer,
        SavedConditionKind.Bill or SavedConditionKind.Order => CustomFieldTarget.Bill,
        _ => CustomFieldTarget.Voucher
    };
}
