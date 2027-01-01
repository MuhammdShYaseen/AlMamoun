using AlMamoun.Contracts.DTOs.Printing;
using AlMamoun.Domain.Printing;

namespace AlMamoun.Application.Printing;

/// <summary>ورق اللصاقات.</summary>
public sealed class LabelPaperService(IRepository<LabelPaper> papers, IUnitOfWork unitOfWork) : ILabelPaperService
{
    public async Task<IReadOnlyList<LabelPaperResponse>> GetListAsync(CancellationToken ct = default) =>
        (await papers.Query().AsNoTracking().OrderBy(p => p.Name).ToListAsync(ct)).ConvertAll(ToResponse);

    public async Task<LabelPaperResponse> GetAsync(Guid id, CancellationToken ct = default) => ToResponse(await papers.GetRequiredAsync(id, ct));

    public Task<Guid> CreateAsync(LabelPaperRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var paper = new LabelPaper(request.Name ?? "");
            paper.UseStandardSheet();
            await ApplyAsync(paper, request, ct);
            await papers.AddAsync(paper, ct);
            return paper.Id;
        }, ct);

    public Task UpdateAsync(Guid id, LabelPaperRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await papers.GetRequiredAsync(id, ct), request, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            papers.Remove(await papers.GetRequiredAsync(id, ct));
            return true;
        }, ct);

    private async Task ApplyAsync(LabelPaper paper, LabelPaperRequest r, CancellationToken ct)
    {
        paper.Update(name: r.Name, latinName: r.LatinName, size: r.Size, paperWidth: r.PaperWidth, paperHeight: r.PaperHeight, topMargin: r.TopMargin,
            sideMargin: r.SideMargin, verticalStep: r.VerticalStep, horizontalStep: r.HorizontalStep, labelWidth: r.LabelWidth, labelHeight: r.LabelHeight,
            columns: r.Columns, rows: r.Rows);
        paper.EnsureValid();
        if (await papers.Query().AnyAsync(p => p.Id != paper.Id && p.Name == paper.Name, ct))
            throw new DomainException("NameUsed", Messages.PrintNameUsed, paper.Name);
    }

    private static LabelPaperResponse ToResponse(LabelPaper p) => new()
    {
        Id = p.Id, Name = p.Name, LatinName = p.LatinName, Size = p.Size, PaperWidth = p.PaperWidth, PaperHeight = p.PaperHeight, TopMargin = p.TopMargin,
        SideMargin = p.SideMargin, VerticalStep = p.VerticalStep, HorizontalStep = p.HorizontalStep, LabelWidth = p.LabelWidth, LabelHeight = p.LabelHeight,
        Columns = p.Columns, Rows = p.Rows,
        LabelsPerSheet = p.LabelsPerSheet, MaxColumns = p.MaxColumns, MaxRows = p.MaxRows, Fits = p.Columns <= p.MaxColumns && p.Rows <= p.MaxRows
    };
}
