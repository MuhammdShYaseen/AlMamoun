using AlMamoun.Contracts.DTOs.Printing;
using AlMamoun.Domain.Printing;
using AlMamoun.Application.Security;
using AlMamoun.Domain.Security;

namespace AlMamoun.Application.Printing;

/// <summary>
/// إعدادات الصفحة. لكل مستخدم إعداداته، وإعدادات Guid.Empty مشتركة. ما عند غيره يلزمه صلاحية إدارة إعدادات الصفحة.
/// المصدر: prcCopyPrsToPrs و prcCopyPrsToUser و prcGetUsersByPrsName و prcDeletePrintStyle و prcDeleteAllPrintStyles.
/// </summary>
public sealed class PrintStyleService(
    IRepository<PrintStyle> styles, IRepository<User> users, PrintFonts fonts, DocumentAccess access, ICurrentUser currentUser, IUnitOfWork unitOfWork) : IPrintStyleService
{
    /// <summary>أقسام الصفحة كما تكتبها كل إعدادات الأصل: من 0 إلى 11.</summary>
    private const int SectionCount = 12;

    private readonly Guid _userId = currentUser.UserId;

    public async Task<IReadOnlyList<PrintStyleSummary>> GetListAsync(Guid? userId = null, CancellationToken ct = default)
    {
        var owner = userId ?? _userId;
        await EnsureCanAsync(PermissionOperation.Browse, owner, ct);
        return await styles.Query().IgnoreAutoIncludes().Where(s => s.UserId == owner || (userId == null && s.UserId == Guid.Empty)).OrderBy(s => s.Name)
            .Select(s => new PrintStyleSummary(s.Id, s.Name, s.LatinName, s.UserId)).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<PrintStyleOwner>> GetOwnersAsync(string name, CancellationToken ct = default)
    {
        await access.EnsureAsync(PermissionSubject.PrintStyles, PermissionOperation.Browse, 1, ct);
        return await (
            from s in styles.Query().IgnoreAutoIncludes() where s.Name == name || s.LatinName == name
            join u in users.Query() on s.UserId equals u.Id into owners
            from u in owners.DefaultIfEmpty()
            orderby u == null ? "" : u.LoginName
            select new PrintStyleOwner(s.UserId, u == null ? "" : u.LoginName, s.Id)).ToListAsync(ct);
    }

    public async Task<PrintStyleDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var s = await GetStyleAsync(id, PermissionOperation.Browse, ct);
        return new PrintStyleDetails
        {
            Id = s.Id, UserId = s.UserId, Name = s.Name, LatinName = s.LatinName, StartPage = s.StartPage, EndPage = s.EndPage, LineCount = s.LineCount, LineSpace = s.LineSpace,
            PageWidth = s.PageWidth, PageHeight = s.PageHeight, LeftMargin = s.LeftMargin, TopMargin = s.TopMargin, BottomMargin = s.BottomMargin,
            RightMargin = s.RightMargin, VerticalSpacing = s.VerticalSpacing, HeaderSpacing = s.HeaderSpacing, FirstLineWidth = s.FirstLineWidth,
            SecondLineWidth = s.SecondLineWidth, PrinterName = s.PrinterName, PrinterFields = s.PrinterFields, Orientation = s.Orientation,
            PaperSize = s.PaperSize, PaperLength = s.PaperLength, PaperWidth = s.PaperWidth, Scale = s.Scale, PaperSource = s.PaperSource,
            PrintQuality = s.PrintQuality, ColorMode = s.ColorMode, VerticalResolution = s.VerticalResolution, TrueTypeOption = s.TrueTypeOption,
            Copies = s.Copies,
            Sections = await SectionsAsync(s, ct)
        };
    }

    public Task<Guid> CreateAsync(PrintStyleRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var source = request.CopyFromId is { } from ? await GetStyleAsync(from, PermissionOperation.Browse, ct) : null;
            var style = new PrintStyle(_userId, request.Name ?? "");
            if (source is not null)
                CopySettings(source, style);
            else // قيم الأصل لإعدادات جديدة: A4 عمودي بهامش سنتيمتر
                style.Update(lineCount: 5, lineSpace: 10, pageWidth: 1000, pageHeight: 2000, leftMargin: 1, topMargin: 1, bottomMargin: 1, rightMargin: 1, secondLineWidth: 1,
                    orientation: 1, paperSize: 9, scale: 100, paperSource: 7, printQuality: -4, colorMode: 1, trueTypeOption: 1, copies: 1);
            await ApplyAsync(style, request with { Sections = request.Sections ?? (source is not null ? await SectionsAsync(source, ct)
                : [.. Enumerable.Range(0, SectionCount).Select(i => new PrintStyleSectionDto { Section = i, LeftBorder = -1, TopBorder = -1, RightBorder = -1, BottomBorder = -1 })]) }, ct);
            await styles.AddAsync(style, ct);
            return style.Id;
        }, ct);

    public Task UpdateAsync(Guid id, PrintStyleRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await GetStyleAsync(id, PermissionOperation.Modify, ct), request, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await RemoveAsync([await GetStyleAsync(id, PermissionOperation.Delete, ct)], ct);
            return true;
        }, ct);

    public Task<int> DeleteAllAsync(CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await access.EnsureAsync(PermissionSubject.PrintStyles, PermissionOperation.Delete, 1, ct);
            var all = await styles.Query().ToListAsync(ct);
            await RemoveAsync(all, ct);
            return all.Count;
        }, ct);

    public Task<int> CopyToStylesAsync(Guid id, Guid? targetId = null, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var source = await GetStyleAsync(id, PermissionOperation.Browse, ct);
            await EnsureCanAsync(PermissionOperation.Modify, source.UserId, ct);
            var targets = await styles.Query().Where(s => s.UserId == source.UserId && s.Id != id && (targetId == null || s.Id == targetId)).ToListAsync(ct);
            if (targetId is not null && targets.Count == 0)
                throw RepositoryExtensions.NotFound<PrintStyle>();
            foreach (var target in targets)
                await CopyAsync(source, target, ct);
            return targets.Count;
        }, ct);

    public Task<int> CopyToUsersAsync(Guid id, PrintStyleCopyRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await access.EnsureAsync(PermissionSubject.PrintStyles, PermissionOperation.Modify, 1, ct);
            var source = await GetStyleAsync(id, PermissionOperation.Browse, ct);
            List<Guid> targets = [Guid.Empty];
            if (request.AllUsers || request.UserId is not null)
            {
                targets = await users.Query().Where(u => u.Type == User.UserType && u.Id != source.UserId && (request.AllUsers || u.Id == request.UserId)).Select(u => u.Id).ToListAsync(ct);
                if (!request.AllUsers && targets.Count == 0)
                    throw RepositoryExtensions.NotFound<User>();
            }
            targets.Remove(source.UserId);
            // ما عندهم بالاسم نفسه يُستبدل
            await RemoveAsync(await styles.Query().Where(s => targets.Contains(s.UserId) && s.Name == source.Name).ToListAsync(ct), ct);
            foreach (var userId in targets)
            {
                var copy = new PrintStyle(userId, source.Name);
                copy.Update(latinName: source.LatinName);
                await CopyAsync(source, copy, ct);
                await styles.AddAsync(copy, ct);
            }
            return targets.Count;
        }, ct);

    private async Task RemoveAsync(List<PrintStyle> removed, CancellationToken ct)
    {
        await fonts.RemoveAsync(removed.SelectMany(s => s.Sections).Select(s => s.FontId), ct);
        styles.RemoveRange(removed);
    }

    /// <summary>كل شيء إلا الاسم وصاحب الإعدادات.</summary>
    private async Task CopyAsync(PrintStyle source, PrintStyle target, CancellationToken ct)
    {
        CopySettings(source, target);
        await SetSectionsAsync(target, await SectionsAsync(source, ct), ct);
    }

    private static void CopySettings(PrintStyle s, PrintStyle target) =>
        target.Update(lineHeight: s.LineHeight, headerHeight: s.HeaderHeight, bodyTop: s.BodyTop, bodyBottom: s.BodyBottom, footerHeight: s.FooterHeight,
            bodyHeaderHeight: s.BodyHeaderHeight, bodyFooterHeight: s.BodyFooterHeight, currentY: s.CurrentY, isPrinter: s.IsPrinter, pageNumber: s.PageNumber,
            startPage: s.StartPage, endPage: s.EndPage, bodyFieldCount: s.BodyFieldCount, lineCount: s.LineCount, lineSpace: s.LineSpace,
            currentLine: s.CurrentLine, extra: s.Extra, pageWidth: s.PageWidth, pageHeight: s.PageHeight, leftMargin: s.LeftMargin, topMargin: s.TopMargin,
            bottomMargin: s.BottomMargin, rightMargin: s.RightMargin, verticalSpacing: s.VerticalSpacing, headerSpacing: s.HeaderSpacing,
            firstLineWidth: s.FirstLineWidth, secondLineWidth: s.SecondLineWidth, printerName: s.PrinterName, printerFields: s.PrinterFields,
            orientation: s.Orientation, paperSize: s.PaperSize, paperLength: s.PaperLength, paperWidth: s.PaperWidth, scale: s.Scale, paperSource: s.PaperSource,
            printQuality: s.PrintQuality, colorMode: s.ColorMode, verticalResolution: s.VerticalResolution, trueTypeOption: s.TrueTypeOption, copies: s.Copies);

    private async Task ApplyAsync(PrintStyle style, PrintStyleRequest r, CancellationToken ct)
    {
        style.Update(name: r.Name, latinName: r.LatinName, startPage: r.StartPage, endPage: r.EndPage, lineCount: r.LineCount, lineSpace: r.LineSpace,
            pageWidth: r.PageWidth, pageHeight: r.PageHeight, leftMargin: r.LeftMargin, topMargin: r.TopMargin, bottomMargin: r.BottomMargin,
            rightMargin: r.RightMargin, verticalSpacing: r.VerticalSpacing, headerSpacing: r.HeaderSpacing, firstLineWidth: r.FirstLineWidth,
            secondLineWidth: r.SecondLineWidth, printerName: r.PrinterName, printerFields: r.PrinterFields, orientation: r.Orientation, paperSize: r.PaperSize,
            paperLength: r.PaperLength, paperWidth: r.PaperWidth, scale: r.Scale, paperSource: r.PaperSource, printQuality: r.PrintQuality,
            colorMode: r.ColorMode, verticalResolution: r.VerticalResolution, trueTypeOption: r.TrueTypeOption, copies: r.Copies);
        if (await styles.Query().AnyAsync(s => s.Id != style.Id && s.UserId == style.UserId && s.Name == style.Name, ct))
            throw new DomainException("NameUsed", Messages.PrintNameUsed, style.Name);
        if (r.Sections is not null)
            await SetSectionsAsync(style, r.Sections, ct);
    }

    private async Task SetSectionsAsync(PrintStyle style, IReadOnlyList<PrintStyleSectionDto> sections, CancellationToken ct)
    {
        await fonts.RemoveAsync(style.Sections.Select(s => s.FontId), ct);
        var list = new List<PrintStyleSection>();
        foreach (var s in sections)
        {
            var section = new PrintStyleSection();
            section.Update(fontId: await fonts.AddAsync(s.Font, ct),
                section: s.Section, color: s.Color, alignment: s.Alignment, pattern: s.Pattern, leftBorder: s.LeftBorder, topBorder: s.TopBorder,
                rightBorder: s.RightBorder, bottomBorder: s.BottomBorder, flags: s.Flags, extendedFlags: s.ExtendedFlags, backColor: s.BackColor,
                foreColor: s.ForeColor, contentType: s.ContentType, height: s.Height, contents: s.Contents);
            list.Add(section);
        }
        style.SetSections(list);
    }

    private async Task<List<PrintStyleSectionDto>> SectionsAsync(PrintStyle style, CancellationToken ct)
    {
        var fontOf = await fonts.LoadAsync(style.Sections.Select(s => s.FontId), ct);
        return [.. style.Sections.OrderBy(s => s.Section).Select(s => new PrintStyleSectionDto
        {
            Section = s.Section, Color = s.Color, Alignment = s.Alignment, Pattern = s.Pattern, LeftBorder = s.LeftBorder, TopBorder = s.TopBorder,
            RightBorder = s.RightBorder, BottomBorder = s.BottomBorder, Flags = s.Flags, ExtendedFlags = s.ExtendedFlags, BackColor = s.BackColor,
            ForeColor = s.ForeColor, ContentType = s.ContentType, Height = s.Height, Contents = s.Contents, Font = fontOf(s.FontId)
        })];
    }

    private async Task<PrintStyle> GetStyleAsync(Guid id, PermissionOperation operation, CancellationToken ct)
    {
        var style = await styles.GetRequiredAsync(id, ct);
        await EnsureCanAsync(operation, style.UserId, ct);
        return style;
    }

    /// <summary>إعداداته هو له، والمشتركة يقرؤها الجميع.</summary>
    private async Task EnsureCanAsync(PermissionOperation operation, Guid ownerId, CancellationToken ct)
    {
        if (ownerId != _userId && !(ownerId == Guid.Empty && operation == PermissionOperation.Browse))
            await access.EnsureAsync(PermissionSubject.PrintStyles, operation, 1, ct);
    }
}
