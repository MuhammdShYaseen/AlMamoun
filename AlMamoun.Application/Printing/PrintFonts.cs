using AlMamoun.Contracts.DTOs.Printing;
using AlMamoun.Domain.Printing;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Printing;

/// <summary>خطوط التصاميم. كل حقل أو قسم له خطه في جدول مستقل، ويُحذف معه. المصدر: trg_df000_Delete و prcDeletePrintStyle.</summary>
public sealed class PrintFonts(IRepository<Font> fonts)
{
    internal async Task<Func<Guid, PrintFont>> LoadAsync(IEnumerable<Guid> ids, CancellationToken ct)
    {
        var wanted = ids.ToList();
        var found = await fonts.Query().AsNoTracking().Where(f => wanted.Contains(f.Id)).ToDictionaryAsync(f => f.Id, ct);
        return id => found.TryGetValue(id, out var f)
            ? new PrintFont
            {
                Name = f.Name, Height = f.Height, Width = f.Width, Weight = f.Weight, Italic = f.Italic, Underline = f.Underline, StrikeOut = f.StrikeOut, CharSet = f.CharSet,
                Color = f.Color, Escapement = f.Escapement, Orientation = f.Orientation, OutPrecision = f.OutPrecision, ClipPrecision = f.ClipPrecision, Quality = f.Quality,
                PitchAndFamily = f.PitchAndFamily
            }
            : new PrintFont();
    }

    internal async Task<Guid> AddAsync(PrintFont f, CancellationToken ct)
    {
        var font = new Font(f.Name);
        font.Update(height: f.Height, width: f.Width, escapement: f.Escapement, orientation: f.Orientation, weight: f.Weight, italic: f.Italic, underline: f.Underline,
            strikeOut: f.StrikeOut, charSet: f.CharSet, outPrecision: f.OutPrecision, clipPrecision: f.ClipPrecision, quality: f.Quality, pitchAndFamily: f.PitchAndFamily, color: f.Color);
        await fonts.AddAsync(font, ct);
        return font.Id;
    }

    internal async Task RemoveAsync(IEnumerable<Guid> ids, CancellationToken ct)
    {
        var wanted = ids.ToList();
        fonts.RemoveRange(await fonts.Query().Where(f => wanted.Contains(f.Id)).ToListAsync(ct));
    }
}
