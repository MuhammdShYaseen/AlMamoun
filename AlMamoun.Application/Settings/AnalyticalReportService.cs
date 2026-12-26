using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Domain.Settings.Customization;

namespace AlMamoun.Application.Settings;

/// <summary>تصميم التقارير التحليلية ومجموعاتها. المصدر: repGetAnlyseRep.</summary>
public sealed class AnalyticalReportService(
    IRepository<AnalyticalReportGroup> groups,
    IRepository<AnalyticalReport> reports,
    IRepository<Store> stores,
    IRepository<CostCenter> costCenters,
    IUnitOfWork unitOfWork) : IAnalyticalReportService
{
    // ── المجموعات ────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<AnalyticalReportGroupResponse>> GetGroupsAsync(CancellationToken ct = default)
    {
        var found = await groups.Query().AsNoTracking().OrderBy(g => g.Number).ToListAsync(ct);
        var members = (await reports.Query().OrderBy(r => r.Number)
            .Select(r => new { r.GroupId, Report = new AnalyticalReportResponse(r.Id, r.Number, r.Name, r.LatinName, r.Notes, r.LatinNotes) })
            .ToListAsync(ct)).ToLookup(r => r.GroupId, r => r.Report);
        return found.ConvertAll(g => new AnalyticalReportGroupResponse(g.Id, g.Number, g.Name, g.LatinName, [.. members[g.Id]]));
    }

    public Task<Guid> CreateGroupAsync(AnalyticalReportGroupRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var group = new AnalyticalReportGroup(request.Name ?? "", await groups.Query().NextNumberAsync(g => g.Number, ct));
            group.Update(latinName: request.LatinName, number: request.Number);
            await groups.AddAsync(group, ct);
            return group.Id;
        }, ct);

    public Task UpdateGroupAsync(Guid id, AnalyticalReportGroupRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            (await groups.GetRequiredAsync(id, ct)).Update(request.Name, request.LatinName, request.Number);
            return true;
        }, ct);

    public Task DeleteGroupAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var group = await groups.GetRequiredAsync(id, ct);
            if (await reports.Query().AnyAsync(r => r.GroupId == id, ct))
                throw new DomainException("InUse", Messages.CardInUse, group);
            groups.Remove(group);
            return true;
        }, ct);

    // ── التقارير ─────────────────────────────────────────────────────────────

    public async Task<AnalyticalReportDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var r = await reports.GetRequiredAsync(id, ct);
        return new AnalyticalReportDetails
        {
            Id = r.Id, GroupId = r.GroupId, Number = r.Number, Name = r.Name, LatinName = r.LatinName, Notes = r.Notes, LatinNotes = r.LatinNotes,
            Items = [.. r.Items.OrderBy(i => i.Number).Select(i => new AnalyticalReportLine
            {
                Name = i.Name, LatinName = i.LatinName, Type = i.Type, SubType = i.SubType, ObjectId = i.ObjectId, StoreId = i.StoreId,
                CostCenterId = i.CostCenterId, ConstantValue = i.ConstantValue, SourceIds = [.. i.Sources.Select(s => s.SourceId)]
            })]
        };
    }

    public Task<Guid> CreateAsync(AnalyticalReportRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var groupId = request.GroupId ?? Guid.Empty;
            var report = new AnalyticalReport(groupId, request.Name ?? "",
                await reports.Query().Where(r => r.GroupId == groupId).NextNumberAsync(r => r.Number, ct));
            await ApplyAsync(report, request, ct);
            await reports.AddAsync(report, ct);
            return report.Id;
        }, ct);

    public Task UpdateAsync(Guid id, AnalyticalReportRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await reports.GetRequiredAsync(id, ct), request, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            reports.Remove(await reports.GetRequiredAsync(id, ct));
            return true;
        }, ct);

    private async Task ApplyAsync(AnalyticalReport report, AnalyticalReportRequest r, CancellationToken ct)
    {
        if (r.GroupId is { } groupId)
        {
            await groups.GetRequiredAsync(groupId, ct);
            report.MoveTo(groupId);
        }
        report.Update(r.Name, r.LatinName, r.Notes, r.LatinNotes, r.Number);
        if (r.Items is null)
            return;

        await stores.LoadRequiredAsync(r.Items.Select(i => i.StoreId).Where(id => id != Guid.Empty), ct);
        await costCenters.LoadRequiredAsync(r.Items.Select(i => i.CostCenterId).Where(id => id != Guid.Empty), ct);
        report.SetItems([.. r.Items.Select(i => new AnalyticalReportItem(
            i.Name, i.LatinName, i.Type, i.SubType, i.ObjectId, i.StoreId, i.CostCenterId, i.ConstantValue, i.SourceIds))]);
    }
}
