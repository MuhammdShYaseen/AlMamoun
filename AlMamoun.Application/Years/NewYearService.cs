using AlMamoun.Application.Files;
using AlMamoun.Application.Maintenance;
using AlMamoun.Contracts.DTOs.Years;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;

namespace AlMamoun.Application.Years;

/// <summary>تدوير السنة: يقرأ ما يُنقل من الملف الحالي، ثم يكتبه في نسخة منه أُفرغت من الحركات، أو في ملف سنة جديدة سبق إنشاؤه.</summary>
public sealed class NewYearService(
    IRepository<Account> accounts,
    IRepository<Material> materials,
    IRepository<Store> stores,
    IRepository<JournalEntryType> voucherTypes,
    YearCarryover carryover,
    IYearFiles files,
    IFileDatabases databases,
    IClosingService closing) : INewYearService
{
    public async Task<NewYearPreview> PreviewAsync(NewYearRequest request, CancellationToken ct = default)
    {
        var year = await carryover.LoadAsync(request, ct);
        var cards = await accounts.Query().Select(a => new { a.Id, a.Code, a.Name, a.LatinName }).ToDictionaryAsync(a => a.Id, ct);
        return new NewYearPreview(year.PeriodEnd, year.Start, year.NewPeriodEnd, await closing.CheckAsync(year.Start, ct), year.LaterDocuments,
            [.. year.Balances.Select(b => new OpeningBalanceRow(b.AccountId, cards[b.AccountId].Code, LocalName.Of(cards[b.AccountId].Name, cards[b.AccountId].LatinName),
                b.CostCenterId, b.BranchId, b.CurrencyId, b.Balance, b.CurrencyBalance))],
            year.Result, year.Goods.Count, year.Goods.Sum(g => g.Quantity * g.Price), year.GoodsEntry, await NegativeAsync(year, ct),
            year.Dues.Count, year.Dues.Sum(d => d.IsReceivable ? d.BaseValue : -d.BaseValue), year.Cheques.Count, year.ChequesLeft, year.Orders.Count);
    }

    public async Task<NewYearResult> CreateAsync(NewYearRequest request, CancellationToken ct = default)
    {
        var year = await CheckAsync(request, ct);
        var written = await files.CreateAsync(request.DatabaseName, new YearKeep(year.PeriodEnd, year.Orders, year.Cheques), opening => opening.FillAsync(year, ct), ct);
        return new NewYearResult(request.DatabaseName, year.Start, year.NewPeriodEnd, written.Entries.Count, written.Bills.Count, written.Dues.Count,
            year.Cheques.Count, year.Orders.Count, written.Warnings);
    }

    public async Task<YearUpdateResult> UpdateAsync(NewYearRequest request, CancellationToken ct = default)
    {
        var year = await CheckAsync(request, ct);
        var database = await databases.FindAsync(request.DatabaseName, ct)
            ?? throw new DomainException("DatabaseNotFound", Messages.FileDatabaseNotFound, request.DatabaseName);
        if (database.State == LinkedFileState.Incompatible)
            throw new DomainException("DatabaseIncompatible", Messages.FileDatabaseIncompatible, database.Name);
        if (database.State == LinkedFileState.NotPrepared)
            throw new DomainException("DatabaseNotPrepared", Messages.DatabaseNotPrepared);
        if (database.MergedFrom.Length > 0 || database.Name.Equals(databases.Current, StringComparison.OrdinalIgnoreCase) || OptionReader.ToDate(database.PeriodStart) != year.Start)
            throw new DomainException("YearNotNext", Messages.YearNotNext, database.Name);

        var updated = await files.UpdateAsync(database.Name, new YearKeep(year.PeriodEnd, year.Orders, year.Cheques), (replacement, target) => replacement.RunAsync(year, target, ct), ct);
        var warnings = RegenerationService.Distinct(updated.Documents.Warnings);
        if (updated.ChangedCheques > 0)
            warnings.Add(new DomainWarning("YearCheques", Guid.Empty, Messages.YearChequesChanged, updated.ChangedCheques));
        if (updated.MissingOrders > 0)
            warnings.Add(new DomainWarning("YearOrders", Guid.Empty, Messages.YearOrdersMissing, updated.MissingOrders));
        return new YearUpdateResult(database.Name, year.Start, updated.Documents.Entries.Count, updated.Documents.Bills.Count, updated.Documents.Dues.Count,
            updated.Cards, updated.Cheques, updated.BackupFile, warnings);
    }

    /// <summary>ما يُنقل، بعد التأكد من أن الملف الحالي جاهز لنقله.</summary>
    private async Task<YearSnapshot> CheckAsync(NewYearRequest request, CancellationToken ct)
    {
        DatabaseNames.EnsureValid(request.DatabaseName);
        if (await files.FindUnsupportedAsync(ct) is { Count: > 0 } unsupported)
            throw new DomainException("YearUnsupported", Messages.YearUnsupported, string.Join(", ", unsupported));
        var year = await carryover.LoadAsync(request, ct);
        if (year.VoucherTypeId != Guid.Empty)
            await voucherTypes.GetRequiredAsync(year.VoucherTypeId, ct);
        if (!request.AllowUnfinished && (year.LaterDocuments > 0 || !(await closing.CheckAsync(year.Start, ct)).IsReady))
            throw new DomainException("YearUnfinished", Messages.YearUnfinished);
        if (!request.SkipNegativeStock && await NegativeAsync(year, ct) is [var first, ..])
            throw new DomainException("YearNegativeStock", Messages.YearNegativeStock, $"{first.Code} - {first.Name}", first.StoreName);
        return year;
    }

    private async Task<IReadOnlyList<NegativeStockRow>> NegativeAsync(YearSnapshot year, CancellationToken ct)
    {
        if (year.Negative.Count == 0)
            return [];
        var ids = year.Negative.Select(g => g.MaterialId).Distinct().ToList();
        var cards = await materials.Query().Where(m => ids.Contains(m.Id)).Select(m => new { m.Id, m.Code, m.Name, m.LatinName }).ToDictionaryAsync(m => m.Id, ct);
        var names = await stores.Query().Select(s => new { s.Id, s.Name, s.LatinName }).ToDictionaryAsync(s => s.Id, s => LocalName.Of(s.Name, s.LatinName), ct);
        return [.. year.Negative.Select(g => new NegativeStockRow(g.MaterialId, cards[g.MaterialId].Code, LocalName.Of(cards[g.MaterialId].Name, cards[g.MaterialId].LatinName),
            g.StoreId, names.GetValueOrDefault(g.StoreId, ""), g.ExpireDate == Entity.NoDate ? null : g.ExpireDate, g.Quantity))];
    }
}
