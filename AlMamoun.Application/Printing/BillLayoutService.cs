using AlMamoun.Contracts.DTOs.Printing;
using AlMamoun.Domain.Printing;
using AlMamoun.Domain.Billing.BillTypes;

namespace AlMamoun.Application.Printing;

/// <summary>تنسيقات طباعة الفواتير، وما يستعمله كل مستخدم منها لكل نمط. المصدر: prcGetBillLayoutHeaders و prcGetBillLayoutItems و prcGetBillPrintOptions و trg_BLMain000_delete.</summary>
public sealed class BillLayoutService(
    IRepository<BillLayout> layouts, IRepository<BillPrintOption> options, IRepository<BillType> billTypes, ICurrentUser currentUser, IUnitOfWork unitOfWork) : IBillLayoutService
{
    public async Task<IReadOnlyList<BillLayoutSummary>> GetListAsync(CancellationToken ct = default) =>
        await layouts.Query().IgnoreAutoIncludes().OrderBy(l => l.Number).ThenBy(l => l.Name)
            .Select(l => new BillLayoutSummary(l.Id, l.Number, l.Name, l.LatinName, l.UserId)).ToListAsync(ct);

    public async Task<BillLayoutDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var l = await layouts.GetRequiredAsync(id, ct);
        return new BillLayoutDetails
        {
            Id = l.Id, Number = l.Number, Name = l.Name, LatinName = l.LatinName, UserId = l.UserId, HorizontalLine = l.HorizontalLine, VerticalLine = l.VerticalLine,
            EndBillDistance = l.EndBillDistance, PricePrecision = l.PricePrecision, ShowGridLines = l.ShowGridLines, DataOnly = l.DataOnly,
            HideStockMaterials = l.HideStockMaterials, HideServices = l.HideServices, ExcludeStockFromTotal = l.ExcludeStockFromTotal,
            ExcludeServicesFromTotal = l.ExcludeServicesFromTotal, HideStockPrices = l.HideStockPrices, HideServicePrices = l.HideServicePrices,
            DiscardTopMarginAfterFirstPage = l.DiscardTopMarginAfterFirstPage, GroupItems = l.GroupItems, GroupField = l.GroupField,
            QuantityPrecision = l.QuantityPrecision, ShowDebtAgesForCreditBills = l.ShowDebtAgesForCreditBills, SortBy = l.SortBy,
            ShowPosPaymentDetails = l.ShowPosPaymentDetails, DetailItemsByStore = l.DetailItemsByStore,
            Fields = [.. l.Fields.OrderBy(f => f.Type).ThenBy(f => f.Line).ThenBy(f => f.Column).Select(f => new BillLayoutFieldDto
            {
                FieldId = f.FieldId, Type = f.Type, Kind = f.Kind, Caption = f.Caption, Line = f.Line, Column = f.Column, Width = f.Width, Alignment = f.Alignment,
                ShowInPrinter = f.ShowInPrinter, ShowInScreen = f.ShowInScreen
            })],
            Columns = [.. l.Columns.OrderBy(c => c.Position).Select(c => new BillLayoutColumnDto
            {
                Caption = c.Caption, Position = c.Position, Width = c.Width, Fields = [.. c.Fields.OrderBy(f => f.Line).Select(f => new BillLayoutColumnFieldDto(f.Field, f.Line))]
            })]
        };
    }

    public Task<Guid> CreateAsync(BillLayoutRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var layout = new BillLayout(currentUser.UserId, request.Name ?? "");
            layout.Update(number: await layouts.Query().NextNumberAsync(l => l.Number, ct));
            await ApplyAsync(layout, request, ct);
            await layouts.AddAsync(layout, ct);
            return layout.Id;
        }, ct);

    public Task UpdateAsync(Guid id, BillLayoutRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await layouts.GetRequiredAsync(id, ct), request, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            layouts.Remove(await layouts.GetRequiredAsync(id, ct));
            // من يستعمله يعود بلا تنسيق، ومن يطبعه نسخةً إضافية تسقط نسخته
            foreach (var option in await options.Query().Where(o => o.LayoutId == id || o.Copies.Any(c => c.LayoutId == id)).ToListAsync(ct))
                if (option.LayoutId == id)
                    options.Remove(option);
                else
                    option.SetCopies([.. option.Copies.Where(c => c.LayoutId != id).Select(c => new BillPrintOptionCopy(c.LayoutId))]);
            return true;
        }, ct);

    // ── ما يستعمله المستخدم ──────────────────────────────────────────────────

    public async Task<BillPrintOptionResponse> GetOptionAsync(Guid billTypeId, CancellationToken ct = default) =>
        await Mine(billTypeId).AsNoTracking().FirstOrDefaultAsync(ct) is { } option
            ? new BillPrintOptionResponse(option.LayoutId, [.. option.Copies.Select(c => c.LayoutId)])
            : new BillPrintOptionResponse(null, []);

    public Task SetOptionAsync(Guid billTypeId, BillPrintOptionRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await billTypes.GetRequiredAsync(billTypeId, ct);
            await layouts.LoadRequiredAsync(request.CopyLayoutIds.Append(request.LayoutId), ct);
            options.RemoveRange(await Mine(billTypeId).ToListAsync(ct));
            var option = new BillPrintOption(billTypeId, currentUser.UserId, request.LayoutId);
            option.SetCopies([.. request.CopyLayoutIds.Select(l => new BillPrintOptionCopy(l))]);
            await options.AddAsync(option, ct);
            return true;
        }, ct);

    public Task ClearOptionAsync(Guid billTypeId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            options.RemoveRange(await Mine(billTypeId).ToListAsync(ct));
            return true;
        }, ct);

    private IQueryable<BillPrintOption> Mine(Guid billTypeId)
    {
        var userId = currentUser.UserId;
        return options.Query().Where(o => o.BillTypeId == billTypeId && o.UserId == userId);
    }

    private async Task ApplyAsync(BillLayout layout, BillLayoutRequest r, CancellationToken ct)
    {
        layout.Update(name: r.Name, latinName: r.LatinName, horizontalLine: r.HorizontalLine, verticalLine: r.VerticalLine, endBillDistance: r.EndBillDistance,
            pricePrecision: r.PricePrecision, showGridLines: r.ShowGridLines, dataOnly: r.DataOnly, hideStockMaterials: r.HideStockMaterials,
            hideServices: r.HideServices, excludeStockFromTotal: r.ExcludeStockFromTotal, excludeServicesFromTotal: r.ExcludeServicesFromTotal,
            hideStockPrices: r.HideStockPrices, hideServicePrices: r.HideServicePrices, discardTopMarginAfterFirstPage: r.DiscardTopMarginAfterFirstPage,
            groupItems: r.GroupItems, groupField: r.GroupField, quantityPrecision: r.QuantityPrecision, showDebtAgesForCreditBills: r.ShowDebtAgesForCreditBills,
            sortBy: r.SortBy, showPosPaymentDetails: r.ShowPosPaymentDetails, detailItemsByStore: r.DetailItemsByStore);
        if (await layouts.Query().AnyAsync(l => l.Id != layout.Id && l.UserId == layout.UserId && l.Name == layout.Name, ct))
            throw new DomainException("NameUsed", Messages.PrintNameUsed, layout.Name);
        if (r.Fields is not null)
            layout.SetFields([.. r.Fields.Select(f =>
            {
                var field = new BillLayoutField();
                field.Update(fieldId: f.FieldId, type: f.Type, kind: f.Kind, caption: f.Caption, line: f.Line, column: f.Column, width: f.Width, alignment: f.Alignment,
                    showInPrinter: f.ShowInPrinter, showInScreen: f.ShowInScreen);
                return field;
            })]);
        if (r.Columns is not null)
            layout.SetColumns([.. r.Columns.Select(c =>
            {
                var column = new BillLayoutColumn();
                column.Update(caption: c.Caption, position: c.Position, width: c.Width);
                column.SetFields([.. c.Fields.Select(f =>
                {
                    var field = new BillLayoutColumnField();
                    field.Update(line: f.Line, field: f.Field);
                    return field;
                })]);
                return column;
            })]);
    }
}
