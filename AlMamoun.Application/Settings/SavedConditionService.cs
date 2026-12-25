using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Domain.Settings.Conditions;

namespace AlMamoun.Application.Settings;

/// <summary>الشروط المحفوظة.</summary>
public sealed class SavedConditionService(
    IRepository<SavedCondition> conditions, ConditionFilter filter, IUsageChecker usage, IUnitOfWork unitOfWork) : ISavedConditionService
{
    public async Task<IReadOnlyList<SavedConditionResponse>> GetAllAsync(SavedConditionKind? kind = null, CancellationToken ct = default) =>
        await conditions.Query().AsNoTracking().Where(c => kind == null || c.Kind == kind).OrderBy(c => c.Name)
            .Select(c => new SavedConditionResponse(c.Id, c.Kind, c.Name, c.Description, c.Date)).ToListAsync(ct);

    public async Task<SavedConditionDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var c = await conditions.GetRequiredAsync(id, ct);
        var isMaterial = c.Kind == SavedConditionKind.Material;
        return new SavedConditionDetails(c.Id, c.Kind, c.Name, c.Description, c.Date,
            [.. c.Items.OrderBy(i => i.Number).Select(i => new SavedConditionLine
            {
                MaterialField = isMaterial ? (MaterialConditionField)i.FieldNumber : null,
                CustomerField = isMaterial ? null : (CustomerConditionField)i.FieldNumber,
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
        condition.SetItems([.. request.Items.Select(i => new SavedConditionItem(FieldNumberOf(condition, i), i.Operator, i.Value, i.Link))]);
        await filter.EnsureApplicableAsync(condition, ct);
    }

    private static int FieldNumberOf(SavedCondition condition, SavedConditionLine line) =>
        (condition.Kind == SavedConditionKind.Material ? (int?)line.MaterialField : (int?)line.CustomerField)
        ?? throw new DomainException("Required", Messages.ValueRequired,
            condition.Kind == SavedConditionKind.Material ? nameof(line.MaterialField) : nameof(line.CustomerField));
}
