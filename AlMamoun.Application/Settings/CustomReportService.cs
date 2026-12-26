using System.Linq.Expressions;
using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Domain.Settings.Customization;

namespace AlMamoun.Application.Settings;

/// <summary>التقارير التي يضيفها المستخدم إلى القوائم.</summary>
public sealed class CustomReportService(IRepository<CustomReport> reports, IUnitOfWork unitOfWork) : ICustomReportService
{
    private static readonly Expression<Func<CustomReport, CustomReportResponse>> Response = r => new CustomReportResponse(
        r.Id, r.Number, r.Type, r.Name, r.LatinName, r.Abbreviation, r.LatinAbbreviation, r.FileName, r.MainMenu, r.SubMenu, r.MenuGroup,
        r.Notes, r.Security, r.ApplyStyle);

    private static readonly Func<CustomReport, CustomReportResponse> ToResponse = Response.Compile();

    public async Task<IReadOnlyList<CustomReportResponse>> GetAllAsync(CancellationToken ct = default) =>
        await reports.Query().OrderBy(r => r.MainMenu).ThenBy(r => r.SubMenu).ThenBy(r => r.MenuGroup).ThenBy(r => r.Number)
            .Select(Response).ToListAsync(ct);

    public async Task<CustomReportDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var report = await reports.GetRequiredAsync(id, ct);
        return new CustomReportDetails(ToResponse(report), report.Template);
    }

    public Task<Guid> CreateAsync(CustomReportRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var report = new CustomReport(request.Name ?? "", await reports.Query().NextNumberAsync(r => r.Number, ct));
            Apply(report, request);
            await reports.AddAsync(report, ct);
            return report.Id;
        }, ct);

    public Task UpdateAsync(Guid id, CustomReportRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            Apply(await reports.GetRequiredAsync(id, ct), request);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            reports.Remove(await reports.GetRequiredAsync(id, ct));
            return true;
        }, ct);

    private static void Apply(CustomReport report, CustomReportRequest r)
    {
        report.Update(type: r.Type, name: r.Name, latinName: r.LatinName, abbreviation: r.Abbreviation, latinAbbreviation: r.LatinAbbreviation,
            fileName: r.FileName, template: r.Template, notes: r.Notes, security: r.Security, applyStyle: r.ApplyStyle);
        report.PlaceInMenu(mainMenu: r.MainMenu, subMenu: r.SubMenu, menuGroup: r.MenuGroup, number: r.Number);
    }
}
