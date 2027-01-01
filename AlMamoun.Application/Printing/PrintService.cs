using AlMamoun.Contracts.DTOs.Printing;
using AlMamoun.Application.Security;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.Currencies;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Cheques;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Printing;

/// <summary>
/// بيانات المستند كما تُطبع: الأسماء بدل المعرّفات، والمبالغ بعملته، والمجموع كتابةً. الرسم والطابعة من عمل الواجهة.
/// المصدر: bill_print و bill_print_dis و repentryprint و RepPyEntryPrint و repGetBillPrint و prcSetBillPrinted و SetEntryPrinted و SetPyEntryPrinted.
/// </summary>
public sealed class PrintService(
    IBillService billService, IVoucherService voucherService, IChequeService chequeService, LabelBuilder labels,
    IRepository<Bill> bills, IRepository<BillType> billTypes, IRepository<PaymentVoucher> vouchers, IRepository<JournalEntryType> voucherTypes, IRepository<Cheque> cheques,
    IRepository<JournalEntry> entries, IRepository<JournalEntrySource> sources, IRepository<Material> materials, IRepository<Customer> customers, IRepository<Account> accounts,
    IRepository<Store> stores, IRepository<StoreBalance> balances, IRepository<CostCenter> costCenters, IRepository<Currency> currencies,
    DocumentAccess access, CardAccess cards, IUnitOfWork unitOfWork) : IPrintService
{
    private static readonly DateTime Always = new(9000, 1, 1);

    public Task<LabelsResponse> GetLabelsAsync(LabelRequest request, CancellationToken ct = default) => labels.BuildAsync(request, ct);

    // ── المستندات المطلوب طباعتها ────────────────────────────────────────────

    public async Task<IReadOnlyList<PrintDocument>> GetDocumentsAsync(PrintDocumentFilter f, CancellationToken ct = default)
    {
        if (f.Kind != PrintDocumentKind.JournalEntry && f.TypeId is null)
            throw new DomainException("Required", Messages.ValueRequired, nameof(f.TypeId));
        var (first, last, from, to) = (f.FromNumber ?? int.MinValue, f.ToNumber ?? int.MaxValue, f.From?.Date ?? Entity.NoDate, f.To?.Date.AddDays(1) ?? Always);
        switch (f.Kind)
        {
            case PrintDocumentKind.Bill:
                return (await (await access.VisibleAsync(bills.Query().IgnoreAutoIncludes(), ct)).Where(b => b.BillTypeId == f.TypeId && b.Number >= first && b.Number <= last
                        && b.Date >= from && b.Date < to).OrderBy(b => b.Date).ThenBy(b => b.Number)
                    .Select(b => new { b.Id, b.Number, b.Date, b.CustomerName, b.IsPrinted }).ToListAsync(ct)).ConvertAll(b => new PrintDocument(b.Id, b.Number, b.Date, b.CustomerName, b.IsPrinted));
            case PrintDocumentKind.Cheque:
                return (await (await access.VisibleAsync(cheques.Query(), ct)).Where(c => c.ChequeTypeId == f.TypeId && c.Number >= first && c.Number <= last
                        && c.Date >= from && c.Date < to).OrderBy(c => c.Date).ThenBy(c => c.Number)
                    .Select(c => new { c.Id, c.Number, c.Date, c.ChequeNumber, c.IsPrinted }).ToListAsync(ct)).ConvertAll(c => new PrintDocument(c.Id, c.Number, c.Date, c.ChequeNumber, c.IsPrinted));
            case PrintDocumentKind.Voucher:
                var found = await (await access.VisibleAsync(vouchers.Query(), ct)).Where(v => v.TypeId == f.TypeId && v.Number >= first && v.Number <= last && v.Date >= from && v.Date < to)
                    .OrderBy(v => v.Date).ThenBy(v => v.Number).Select(v => new { v.Id, v.Number, v.Date, v.Notes }).ToListAsync(ct);
                var typeId = f.TypeId;
                var printed = (await (
                    from v in vouchers.Query() where v.TypeId == typeId
                    join s in sources.Query() on v.Id equals s.SourceId
                    join e in entries.Query().IgnoreAutoIncludes() on s.JournalEntryId equals e.Id
                    where e.IsPrinted select v.Id).ToListAsync(ct)).ToHashSet();
                return found.ConvertAll(v => new PrintDocument(v.Id, v.Number, v.Date, v.Notes, printed.Contains(v.Id)));
            default:
                return (await (await access.VisibleAsync(entries.Query().IgnoreAutoIncludes(), ct)).Where(e => e.Number >= first && e.Number <= last && e.Date >= from && e.Date < to)
                    .OrderBy(e => e.Date).ThenBy(e => e.Number).Select(e => new { e.Id, e.Number, e.Date, e.Notes, e.IsPrinted }).ToListAsync(ct))
                    .ConvertAll(e => new PrintDocument(e.Id, e.Number, e.Date, e.Notes, e.IsPrinted));
        }
    }

    public Task<int> MarkPrintedAsync(MarkPrintedRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var ids = request.Ids.Distinct().ToList();
            switch (request.Kind)
            {
                case PrintDocumentKind.Bill:
                    var foundBills = await (await access.VisibleAsync(bills.Query().IgnoreAutoIncludes(), ct)).Where(b => ids.Contains(b.Id)).ToListAsync(ct);
                    foundBills.ForEach(b => b.MarkPrinted());
                    return foundBills.Count;
                case PrintDocumentKind.Cheque:
                    var foundCheques = await (await access.VisibleAsync(cheques.Query(), ct)).Where(c => ids.Contains(c.Id)).ToListAsync(ct);
                    foundCheques.ForEach(c => c.MarkPrinted());
                    return foundCheques.Count;
                case PrintDocumentKind.Voucher: // علامة السند في قيده
                    var visible = await (await access.VisibleAsync(vouchers.Query(), ct)).Where(v => ids.Contains(v.Id)).Select(v => v.Id).ToListAsync(ct);
                    var entryIds = await sources.Query().Where(s => visible.Contains(s.SourceId)).Select(s => s.JournalEntryId).ToListAsync(ct);
                    (await entries.Query().IgnoreAutoIncludes().Where(e => entryIds.Contains(e.Id)).ToListAsync(ct)).ForEach(e => e.MarkPrinted());
                    return visible.Count;
                default:
                    var foundEntries = await (await access.VisibleAsync(entries.Query().IgnoreAutoIncludes(), ct)).Where(e => ids.Contains(e.Id)).ToListAsync(ct);
                    foundEntries.ForEach(e => e.MarkPrinted());
                    return foundEntries.Count;
            }
        }, ct);

    public async Task<AmountInWordsResponse> GetAmountInWordsAsync(decimal amount, Guid? currencyId = null, CancellationToken ct = default) =>
        new(WordsOf(amount, currencyId is { } id ? await currencies.GetRequiredAsync(id, ct)
            : await currencies.Query().AsNoTracking().OrderBy(c => c.Number).FirstOrDefaultAsync(c => c.Rate == 1, ct)));

    // ── الفاتورة ─────────────────────────────────────────────────────────────

    public async Task<BillPrintData> GetBillAsync(Guid id, CancellationToken ct = default)
    {
        var response = await billService.GetAsync(id, ct);
        var b = await bills.Query().AsNoTracking().FirstAsync(x => x.Id == id, ct);
        var type = await billTypes.GetRequiredAsync(b.BillTypeId, ct);
        // الأقلام في الرد صُفّرت أسعارها لمن لا يراها، فلا تؤخذ من غيره
        var rate = b.CurrencyRate == 0 ? 1 : b.CurrencyRate;
        var seesPrices = await access.CanAsync(type, PermissionOperation.ReadPrice, b.Security, ct);
        decimal Money(decimal value) => seesPrices ? value / rate : 0;

        var materialIds = b.Items.Select(i => i.MaterialId).Distinct().ToList();
        var cardOf = await materials.Query().AsNoTracking().Where(m => materialIds.Contains(m.Id)).ToDictionaryAsync(m => m.Id, ct);
        var storeIds = b.Items.Select(b.StoreOf).Append(b.StoreId).Distinct().ToList();
        var storeOf = await stores.Query().AsNoTracking().Where(s => storeIds.Contains(s.Id)).ToDictionaryAsync(s => s.Id, ct);
        var centerIds = b.Items.Select(i => i.CostCenterId).Concat(b.Adjustments.Select(a => a.CostCenterId)).Append(b.CostCenterId).Distinct().ToList();
        var centerOf = (await costCenters.Query().AsNoTracking().Where(c => centerIds.Contains(c.Id)).ToListAsync(ct)).ToDictionary(c => c.Id, c => LocalName.Of(c.Name, c.LatinName));
        var inStore = (await balances.Query().AsNoTracking().Where(s => s.StoreId == b.StoreId && materialIds.Contains(s.MaterialId)).Select(s => new { s.MaterialId, s.Quantity }).ToListAsync(ct))
            .ToLookup(s => s.MaterialId, s => s.Quantity);
        var currencyIds = b.Adjustments.Select(a => a.CurrencyId).Append(b.CurrencyId).Distinct().ToList();
        var currencyOf = await currencies.Query().AsNoTracking().Where(c => currencyIds.Contains(c.Id)).ToDictionaryAsync(c => c.Id, ct);
        var currency = currencyOf.GetValueOrDefault(b.CurrencyId);
        var accountOf = await AccountNamesAsync(b.Adjustments.SelectMany(a => new[] { a.AccountId, a.ContraAccountId }), ct);
        var rows = response.Items.ToDictionary(i => i.Number);
        var store = storeOf.GetValueOrDefault(b.StoreId);

        return new BillPrintData(response, LocalName.Of(type.Abbreviation, type.LatinAbbreviation), NameOf(currency),
            new BillPrintTotals(Money(b.Total), Money(b.TotalDiscount), Money(b.TotalExtra), Money(b.Vat), Money(b.NetTotal), Money(b.TotalSalesTax), Money(b.FirstPayment)),
            WordsOf(Money(b.NetTotal), currency),
            store is null ? new BillPrintStore("", "", "", "", "", "") : new BillPrintStore(store.Code, store.Name, store.LatinName, store.Address, store.Keeper, store.Notes),
            centerOf.GetValueOrDefault(b.CostCenterId, ""), await CustomerOfAsync(b, ct),
            [.. b.Items.OrderBy(i => i.Number).Select(i =>
            {
                var (card, row) = (cardOf[i.MaterialId], rows[i.Number]);
                var quantity = i.QuantityInUnit(card);
                var price = Money(i.Price) * (type.VatSystem == VatSystem.Included ? 1 + i.VatRatio / 100 : 1);
                return new BillPrintLine
                {
                    Number = i.Number, MaterialId = card.Id, MaterialCode = card.Code, MaterialName = card.Name, MaterialLatinName = card.LatinName, Specification = card.Specification,
                    Barcode = i.Unit switch { MaterialUnit.Second => card.Barcode2, MaterialUnit.Third => card.Barcode3, _ => card.Barcode }, UnitName = card.UnitName(i.Unit),
                    Quantity = quantity, BonusQuantity = i.BonusInUnit(card), Price = price, LineTotal = quantity * price, Discount = Money(i.Discount), Extra = Money(i.Extra),
                    BonusDiscount = Money(i.BonusDiscount), VatRatio = i.VatRatio, Vat = Money(i.Vat),
                    StoreName = storeOf.TryGetValue(b.StoreOf(i), out var s) ? LocalName.Of(s.Name, s.LatinName) : "", CostCenterName = centerOf.GetValueOrDefault(i.CostCenterId, ""),
                    Class = i.ClassName, Notes = i.Notes, ExpireDate = row.ExpireDate, ProductionDate = i.ProductionDate == Entity.NoDate ? null : i.ProductionDate,
                    Length = i.Length, Width = i.Width, Height = i.Height, Count = i.Count, SerialNumbers = row.SerialNumbers, QuantityInStore = inStore[card.Id].Sum(), TotalQuantity = card.Quantity
                };
            })],
            [.. b.Adjustments.OrderBy(a => a.Number).Select(a =>
            {
                var adjustmentRate = a.CurrencyRate == 0 ? 1 : a.CurrencyRate;
                var ((code, name), (_, contra)) = (accountOf.GetValueOrDefault(a.AccountId, ("", "")), accountOf.GetValueOrDefault(a.ContraAccountId, ("", "")));
                return new BillPrintAdjustment(code, name, seesPrices ? a.Discount / adjustmentRate : 0, seesPrices ? a.Extra / adjustmentRate : 0,
                    NameOf(currencyOf.GetValueOrDefault(a.CurrencyId)), a.CurrencyRate, centerOf.GetValueOrDefault(a.CostCenterId, ""), contra, a.Notes);
            })]);
    }

    private async Task<BillPrintCustomer?> CustomerOfAsync(Bill b, CancellationToken ct)
    {
        if (await customers.Query().AsNoTracking().FirstOrDefaultAsync(c => c.Id == b.CustomerId, ct) is not { } c)
            return null;
        var balance = await (await cards.AccountsAsync(accounts.Query(), ct)).Where(a => a.Id == c.AccountId).Select(a => (decimal?)(a.Debit - a.Credit)).FirstOrDefaultAsync(ct);
        var normal = billTypes.Query().Where(t => t.Group == BillTypeGroup.Standard).Select(t => t.Id);
        var last = await bills.Query().IgnoreAutoIncludes().Where(x => x.CustomerId == c.Id && normal.Contains(x.BillTypeId)).OrderByDescending(x => x.Date).Select(x => (DateTime?)x.Date)
            .FirstOrDefaultAsync(ct);
        return new BillPrintCustomer(c.Id, c.CustomerName, c.LatinName, c.Address, c.Country, c.City, c.Area, c.Street, c.Phone1, c.Phone2, c.Mobile, c.Fax, c.Email, c.PostBox, c.ZipCode,
            c.Notes, c.Barcode, balance, last);
    }

    // ── القيد والسند والورقة ─────────────────────────────────────────────────

    public async Task<EntryPrintData> GetEntryAsync(Guid id, CancellationToken ct = default)
    {
        var entry = await entries.Query().AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, ct) ?? throw RepositoryExtensions.NotFound<JournalEntry>();
        await access.EnsureAsync(entry, PermissionOperation.Browse, ct);
        return await ToPrintAsync(entry, entry.Lines, ct);
    }

    public async Task<VoucherPrintData> GetVoucherAsync(Guid id, CancellationToken ct = default)
    {
        var voucher = await voucherService.GetAsync(id, ct);
        var type = await voucherTypes.GetRequiredAsync(voucher.TypeId, ct);
        var entry = await entries.Query().AsNoTracking().FirstAsync(e => e.Id == voucher.EntryId, ct);
        // ما يظهر في السند هو ما له عمود في نمطه. ونمط لا عمود فيه يُطبع كله
        var shown = entry.Lines.Where(l => (type.FieldDebit != 0 && l.Debit != 0) || (type.FieldCredit != 0 && l.Credit != 0)).ToList();
        var (code, name) = (await AccountNamesAsync([voucher.AccountId], ct)).GetValueOrDefault(voucher.AccountId, ("", ""));
        var data = await ToPrintAsync(entry, shown.Count > 0 ? shown : entry.Lines, ct);
        return new VoucherPrintData(voucher, code, name, data with { Number = voucher.Number, Notes = voucher.Notes });
    }

    public async Task<ChequePrintData> GetChequeAsync(Guid id, CancellationToken ct = default)
    {
        var cheque = await chequeService.GetAsync(id, ct);
        var currency = await currencies.Query().AsNoTracking().FirstOrDefaultAsync(c => c.Id == cheque.CurrencyId, ct);
        var value = cheque.Value / (cheque.CurrencyRate == 0 ? 1 : cheque.CurrencyRate);
        var (code, name) = (await AccountNamesAsync([cheque.AccountId], ct)).GetValueOrDefault(cheque.AccountId, ("", ""));
        return new ChequePrintData(cheque, NameOf(currency), value, WordsOf(value, currency), code, name);
    }

    private async Task<EntryPrintData> ToPrintAsync(JournalEntry entry, IReadOnlyList<JournalEntryLine> lines, CancellationToken ct)
    {
        var accountOf = await AccountNamesAsync(lines.SelectMany(l => new[] { l.AccountId, l.ContraAccountId }), ct);
        var centerIds = lines.Select(l => l.CostCenterId).Distinct().ToList();
        var centerOf = (await costCenters.Query().AsNoTracking().Where(c => centerIds.Contains(c.Id)).ToListAsync(ct)).ToDictionary(c => c.Id, c => LocalName.Of(c.Name, c.LatinName));
        var currencyOf = await currencies.Query().AsNoTracking().ToDictionaryAsync(c => c.Id, ct);
        var currency = currencyOf.GetValueOrDefault(entry.CurrencyId);
        var rate = entry.CurrencyRate == 0 ? 1 : entry.CurrencyRate;
        // المدين، فإن لم يكن فالدائن
        var total = (lines.Sum(l => l.Debit) is var debit && debit != 0 ? debit : lines.Sum(l => l.Credit)) / rate;
        return new EntryPrintData(entry.Id, entry.Number, entry.Date, entry.Notes, NameOf(currency), entry.CurrencyRate, total, WordsOf(total, currency),
            [.. lines.OrderBy(l => l.Number).Select(l =>
            {
                var lineRate = l.CurrencyRate == 0 ? 1 : l.CurrencyRate;
                var ((code, name), (contraCode, contraName)) = (accountOf.GetValueOrDefault(l.AccountId, ("", "")), accountOf.GetValueOrDefault(l.ContraAccountId, ("", "")));
                return new EntryPrintLine(l.Number, code, name, Math.Round(l.Debit / lineRate, 3), Math.Round(l.Credit / lineRate, 3), centerOf.GetValueOrDefault(l.CostCenterId, ""),
                    NameOf(currencyOf.GetValueOrDefault(l.CurrencyId)), l.CurrencyRate, l.Notes, l.Class, l.Date, contraCode, contraName);
            })]);
    }

    private async Task<Dictionary<Guid, (string Code, string Name)>> AccountNamesAsync(IEnumerable<Guid> ids, CancellationToken ct)
    {
        var wanted = ids.Distinct().ToList();
        return (await accounts.Query().AsNoTracking().Where(a => wanted.Contains(a.Id)).Select(a => new { a.Id, a.Code, a.Name, a.LatinName }).ToListAsync(ct))
            .ToDictionary(a => a.Id, a => (a.Code, LocalName.Of(a.Name, a.LatinName)));
    }

    private static string NameOf(Currency? c) => c is null ? "" : LocalName.Of(c.Name, c.LatinName);

    private static string WordsOf(decimal amount, Currency? c) =>
        AmountInWords.Of(amount, NameOf(c), c is null ? "" : LocalName.Of(c.PartName, c.LatinPartName), c?.PartPrecision ?? 0);
}
