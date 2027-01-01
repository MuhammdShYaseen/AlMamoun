using AlMamoun.Contracts.DTOs.Printing;
using AlMamoun.Domain.Printing;

namespace AlMamoun.Application.Printing;

/// <summary>تصاميم اللصاقات. المصدر: repGetDesign و repGetDesignFlds.</summary>
public sealed class LabelDesignService(IRepository<LabelDesign> designs, PrintFonts fonts, IUnitOfWork unitOfWork) : ILabelDesignService
{
    public async Task<IReadOnlyList<LabelDesignSummary>> GetListAsync(int? type = null, CancellationToken ct = default) =>
        await designs.Query().IgnoreAutoIncludes().Where(d => type == null || d.Type == type).OrderBy(d => d.Type).ThenBy(d => d.Number).ThenBy(d => d.Name)
            .Select(d => new LabelDesignSummary(d.Id, d.Number, d.Type, d.Name, d.LatinName, d.Width, d.Height)).ToListAsync(ct);

    public async Task<LabelDesignDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var d = await designs.GetRequiredAsync(id, ct);
        var fontOf = await fonts.LoadAsync(d.Fields.Select(f => f.FontId), ct);
        return new LabelDesignDetails(new LabelDesignSummary(d.Id, d.Number, d.Type, d.Name, d.LatinName, d.Width, d.Height),
            [.. d.Fields.OrderBy(f => f.Number).Select(f => new LabelFieldDto
            {
                Type = f.Type, X = f.X, Y = f.Y, Width = f.Width, Height = f.Height, Text = f.Text, Select = f.Select, FontColor = f.FontColor,
                Alignment = f.Alignment, Direction = f.Direction, RightToLeft = f.RightToLeft, WrapText = f.WrapText, BackColor = f.BackColor,
                BorderColor = f.BorderColor, LeftBorder = f.LeftBorder, RightBorder = f.RightBorder, TopBorder = f.TopBorder, BottomBorder = f.BottomBorder,
                AsBarcode = f.AsBarcode,
                Font = fontOf(f.FontId),
                Attributes = [.. f.Attributes.OrderBy(a => a.Type).ThenBy(a => a.Text).Select(a => new LabelFieldAttributeDto { Type = a.Type, Value = a.Value, Text = a.Text })]
            })]);
    }

    public Task<Guid> CreateAsync(LabelDesignRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = request.Type ?? 0;
            var design = new LabelDesign(type, request.Name ?? "");
            design.Update(number: await designs.Query().Where(d => d.Type == type).NextNumberAsync(d => d.Number, ct));
            await ApplyAsync(design, request, ct);
            await designs.AddAsync(design, ct);
            return design.Id;
        }, ct);

    public Task UpdateAsync(Guid id, LabelDesignRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await designs.GetRequiredAsync(id, ct), request, ct);
            return true;
        }, ct);

    public async Task<Guid> CopyAsync(Guid id, string name, CancellationToken ct = default)
    {
        var (design, fields) = await GetAsync(id, ct);
        return await CreateAsync(new LabelDesignRequest { Type = design.Type, Name = name, LatinName = name, Width = design.Width, Height = design.Height, Fields = fields }, ct);
    }

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var design = await designs.GetRequiredAsync(id, ct);
            await fonts.RemoveAsync(design.Fields.Select(f => f.FontId), ct);
            designs.Remove(design);
            return true;
        }, ct);

    private async Task ApplyAsync(LabelDesign design, LabelDesignRequest r, CancellationToken ct)
    {
        design.Update(name: r.Name, latinName: r.LatinName, width: r.Width, height: r.Height);
        if (await designs.Query().AnyAsync(d => d.Id != design.Id && d.Type == design.Type && d.Name == design.Name, ct))
            throw new DomainException("NameUsed", Messages.PrintNameUsed, design.Name);
        if (r.Fields is null)
            return;
        await fonts.RemoveAsync(design.Fields.Select(f => f.FontId), ct);
        var fields = new List<LabelField>();
        foreach (var f in r.Fields)
        {
            var field = new LabelField();
            field.Update(number: fields.Count + 1, fontId: await fonts.AddAsync(f.Font, ct),
                type: f.Type, x: f.X, y: f.Y, width: f.Width, height: f.Height, text: f.Text, select: f.Select, fontColor: f.FontColor, alignment: f.Alignment,
                direction: f.Direction, rightToLeft: f.RightToLeft, wrapText: f.WrapText, backColor: f.BackColor, borderColor: f.BorderColor,
                leftBorder: f.LeftBorder, rightBorder: f.RightBorder, topBorder: f.TopBorder, bottomBorder: f.BottomBorder, asBarcode: f.AsBarcode);
            field.SetAttributes([.. f.Attributes.Select(a =>
            {
                var attribute = new LabelFieldAttribute();
                attribute.Update(type: a.Type, value: a.Value, text: a.Text);
                return attribute;
            })]);
            fields.Add(field);
        }
        design.SetFields(fields);
    }
}
