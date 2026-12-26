using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Settings.Customization;

namespace AlMamoun.Application.Settings;

/// <summary>كيف يرى المستخدم التقارير. المصدر: prcGetReportState و prcSaveReportState و prcClearReportState و GetBillindexOrder.</summary>
public sealed class ReportLayoutService(
    IRepository<ReportLayout> layouts,
    IRepository<ReportState> states,
    IRepository<BillTypeReportOrder> orders,
    IRepository<BillType> billTypes,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IReportLayoutService
{
    private readonly Guid _userId = currentUser.UserId;

    // ── الأشكال المحفوظة ─────────────────────────────────────────────────────

    public async Task<IReadOnlyList<ReportLayoutResponse>> GetListAsync(int? reportId = null, CancellationToken ct = default) =>
        await Visible().Where(l => reportId == null || l.ReportId == reportId)
            .OrderBy(l => l.ReportId).ThenBy(l => l.Index).ThenBy(l => l.Name)
            .Select(l => new ReportLayoutResponse(l.Id, l.ReportId, l.Name, l.LatinName, l.Index, l.CreatedAt, l.IsShared, l.IsDefault,
                l.IsDeletable, l.UserId == _userId))
            .ToListAsync(ct);

    public async Task<ReportLayoutDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var l = await GetVisibleAsync(id, ct);
        return new ReportLayoutDetails(new ReportLayoutResponse(l.Id, l.ReportId, l.Name, l.LatinName, l.Index, l.CreatedAt, l.IsShared,
            l.IsDefault, l.IsDeletable, l.UserId == _userId), l.Content);
    }

    public Task<Guid> CreateAsync(ReportLayoutRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var layout = new ReportLayout(request.ReportId ?? 0, _userId, request.Name ?? "", DateTime.Now);
            layout.Update(index: await OfSameReport(layout).NextNumberAsync(l => l.Index, ct));
            await ApplyAsync(layout, request, ct);
            await layouts.AddAsync(layout, ct);
            return layout.Id;
        }, ct);

    public Task UpdateAsync(Guid id, ReportLayoutRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var layout = await GetVisibleAsync(id, ct);
            layout.EnsureOwnedBy(_userId);
            await ApplyAsync(layout, request, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var layout = await GetVisibleAsync(id, ct);
            layout.EnsureCanDelete(_userId);
            layouts.Remove(layout);
            return true;
        }, ct);

    private async Task ApplyAsync(ReportLayout layout, ReportLayoutRequest r, CancellationToken ct)
    {
        if (r.IsDefault == true)
            foreach (var other in await OfSameReport(layout).Where(l => l.IsDefault).ToListAsync(ct))
                other.Update(isDefault: false);
        layout.Update(r.Name, r.LatinName, r.Content, r.Index, r.IsShared, r.IsDefault);
    }

    private IQueryable<ReportLayout> OfSameReport(ReportLayout layout)
    {
        var (reportId, userId) = (layout.ReportId, layout.UserId);
        return layouts.Query().Where(l => l.ReportId == reportId && l.UserId == userId);
    }

    /// <summary>أشكال المستخدم، وما شاركه غيره.</summary>
    private IQueryable<ReportLayout> Visible() => layouts.Query().Where(l => l.UserId == _userId || l.IsShared);

    private async Task<ReportLayout> GetVisibleAsync(Guid id, CancellationToken ct) =>
        await Visible().FirstOrDefaultAsync(l => l.Id == id, ct) ?? throw RepositoryExtensions.NotFound<ReportLayout>();

    // ── آخر حالة للشاشة ──────────────────────────────────────────────────────

    public async Task<ReportStateResponse> GetStateAsync(int reportId, Guid? sourceId = null, CancellationToken ct = default) =>
        new(await States(reportId, sourceId).Select(s => s.State).FirstOrDefaultAsync(ct));

    public Task SaveStateAsync(int reportId, ReportStateRequest request, Guid? sourceId = null, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var state = await States(reportId, sourceId).FirstOrDefaultAsync(ct);
            if (state is null)
                await states.AddAsync(state = new ReportState(_userId, reportId, sourceId ?? Guid.Empty), ct);
            state.Update(request.State);
            return true;
        }, ct);

    public Task ClearStateAsync(int reportId, Guid? sourceId = null, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            states.RemoveRange(await States(reportId, sourceId).ToListAsync(ct));
            return true;
        }, ct);

    private IQueryable<ReportState> States(int reportId, Guid? sourceId)
    {
        var source = sourceId ?? Guid.Empty;
        return states.Query().Where(s => s.UserId == _userId && s.ReportId == reportId && s.SourceId == source);
    }

    // ── ترتيب أنماط الفواتير ─────────────────────────────────────────────────

    public async Task<IReadOnlyList<BillTypeOrderResponse>> GetBillTypeOrderAsync(
        string reportName, string category = "", CancellationToken ct = default)
    {
        var rows = await Orders(reportName, category).Join(billTypes.Query(), o => o.BillTypeId, t => t.Id,
            (o, t) => new { t.Id, t.Name, t.LatinName, o.Position }).OrderBy(x => x.Position).ToListAsync(ct);
        return rows.ConvertAll(x => new BillTypeOrderResponse(x.Id, LocalName.Of(x.Name, x.LatinName), x.Position));
    }

    public Task SetBillTypeOrderAsync(
        string reportName, IReadOnlyList<Guid> billTypeIds, string category = "", CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var wanted = billTypeIds.Distinct().ToList();
            await billTypes.LoadRequiredAsync(wanted, ct);
            var current = await Orders(reportName, category).ToListAsync(ct);
            orders.RemoveRange(current.Where(o => !wanted.Contains(o.BillTypeId)));
            for (var i = 0; i < wanted.Count; i++)
                if (current.Find(o => o.BillTypeId == wanted[i]) is { } order)
                    order.MoveTo(i + 1);
                else
                    await orders.AddAsync(new BillTypeReportOrder(wanted[i], reportName, category, i + 1), ct);
            return true;
        }, ct);

    private IQueryable<BillTypeReportOrder> Orders(string reportName, string category) =>
        orders.Query().Where(o => o.ReportName == reportName && o.Category == category);
}
