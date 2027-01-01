using AlMamoun.Application.Bills;
using AlMamoun.Application.Closing;
using AlMamoun.Application.Currencies;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.DTOs.Import;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.Currencies;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Branches;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Import;

/// <summary>
/// استيراد الفواتير. الفاتورة التي فيها خطأ تُتجاهل مع سببه، والباقي يُحفظ في عملية واحدة ويُرحّل ويُولَّد قيده حسب النمط.
/// المصدر: prcGetBillHeaderInfo و prcGetBillItemInfo والوثائق الرسمية.
/// </summary>
public sealed class BillImporter(
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<Account> accounts,
    IRepository<Customer> customers,
    IRepository<Store> stores,
    IRepository<CostCenter> costCenters,
    IRepository<Branch> branches,
    IRepository<Currency> currencies,
    IRepository<Material> materials,
    IRepository<Option> options,
    CurrencyService currencyService,
    BillService billService,
    DocumentLock documentLock,
    ImportRunner runner)
{
    private const int MaxLines = 10000;

    internal async Task<ImportReport> ImportAsync(Stream file, BillImportRequest r, CancellationToken ct)
    {
        var table = await ImportTable.ReadAsync(file, r, ImportKind.Bills, null, ct);
        if (table.Lines.Count > MaxLines)
            throw new DomainException("ImportTooLong", Messages.ImportTooLong, MaxLines);
        var type = await types.GetRequiredAsync(r.BillTypeId, ct);
        BillService.EnsureOrdinary(type);
        var hasBranches = await branches.Query().CountAsync(ct) > 1;
        if (hasBranches && !table.Has(ImportColumn.BranchCode) && !table.Has(ImportColumn.BranchName))
            throw new DomainException("ImportColumn", Messages.ImportColumnRequired, $"{ImportColumn.BranchCode.ToText()} / {ImportColumn.BranchName.ToText()}");
        if (type.ForceCost && !table.Has(ImportColumn.CostCenterCode) && !table.Has(ImportColumn.CostCenterName))
            throw new DomainException("ImportColumn", Messages.ImportColumnRequired, $"{ImportColumn.CostCenterCode.ToText()} / {ImportColumn.CostCenterName.ToText()}");
        var groups = GroupLines(table);
        return await runner.RunAsync(_ => StudyAsync(table, groups, type, hasBranches, ct), r.Preview, skipFailed: false, ct);
    }

    private sealed record Group(int Number, DateTime Date, string Branch, List<ImportLine> Lines);

    /// <summary>السطور المتتالية برقم وتاريخ وفرع واحد. القيمة التي لا تُقرأ توقف الاستيراد كله.</summary>
    private static List<Group> GroupLines(ImportTable table)
    {
        var groups = new List<Group>();
        foreach (var line in table.Lines)
            try
            {
                var number = table.Number(line, ImportColumn.BillNumber)!.Value;
                if (number < 1 || number > int.MaxValue || number != decimal.Truncate(number))
                    throw ImportTable.Invalid(ImportColumn.BillNumber, table.Text(line, ImportColumn.BillNumber)!);
                var date = table.Date(line, ImportColumn.Date) ?? throw ImportTable.Invalid(ImportColumn.Date, "");
                if (table.Text(line, ImportColumn.PaymentType) is { Length: > 0 } && table.Number(line, ImportColumn.PaymentType) is not (0 or 1))
                    throw ImportTable.Invalid(ImportColumn.PaymentType, table.Text(line, ImportColumn.PaymentType)!);
                var branch = table.Text(line, ImportColumn.BranchCode) ?? table.Text(line, ImportColumn.BranchName) ?? "";
                if (groups.LastOrDefault() is { } last && last.Number == number && last.Date == date && last.Branch.Equals(branch, StringComparison.OrdinalIgnoreCase))
                    last.Lines.Add(line);
                else
                    groups.Add(new Group((int)number, date, branch, [line]));
            }
            catch (DomainException e)
            {
                throw new DomainException(e.Code, Messages.ImportLineFailed, line.Number, e.Message);
            }
        return groups;
    }

    /// <summary>بطاقات تُعرف بالرمز أو الاسم أو الاسم اللاتيني.</summary>
    private sealed class Finder<T>(IEnumerable<T> cards, params Func<T, string>[] keys) where T : class
    {
        private readonly Dictionary<string, T>[] _maps = [.. keys.Select(key => cards.Where(c => key(c).Length > 0).DistinctBy(key, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(key, StringComparer.OrdinalIgnoreCase))];

        public T? Find(string? text) => string.IsNullOrEmpty(text) ? null : _maps.Select(m => m.GetValueOrDefault(text)).FirstOrDefault(c => c is not null);
    }

    private async Task<List<ImportStep>> StudyAsync(ImportTable table, List<Group> groups, BillType type, bool hasBranches, CancellationToken ct)
    {
        var typeId = type.Id;
        var accountOf = new Finder<Account>(await accounts.Query().AsNoTracking().ToListAsync(ct), a => a.Code, a => a.Name, a => a.LatinName);
        var customerOf = new Finder<Customer>(await customers.Query().AsNoTracking().ToListAsync(ct), c => c.CustomerName, c => c.LatinName);
        var storeOf = new Finder<Store>(await stores.Query().AsNoTracking().ToListAsync(ct), s => s.Code, s => s.Name, s => s.LatinName);
        var centerOf = new Finder<CostCenter>(await costCenters.Query().AsNoTracking().ToListAsync(ct), c => c.Code, c => c.Name, c => c.LatinName);
        var branchOf = new Finder<Branch>(await branches.Query().AsNoTracking().ToListAsync(ct), b => b.Code, b => b.Name, b => b.LatinName);
        var currencyOf = new Finder<Currency>(await currencies.Query().AsNoTracking().ToListAsync(ct), c => c.Code, c => c.Name, c => c.LatinName);
        var materialOf = new Finder<Material>(await materials.Query().AsNoTracking().ToListAsync(ct), m => m.Code, m => m.Name, m => m.LatinName);
        var numbers = (await bills.Query().Where(b => b.BillTypeId == typeId).Select(b => new { b.Number, b.BranchId }).ToListAsync(ct))
            .Select(b => (b.Number, hasBranches ? b.BranchId : Guid.Empty)).ToHashSet();
        var (start, end) = (await options.GetDateAsync(OptionNames.PeriodStart, ct), await options.GetDateAsync(OptionNames.PeriodEnd, ct));

        var steps = new List<(DateTime Date, int Number, ImportStep Step)>();
        foreach (var group in groups)
        {
            var (first, customer) = (group.Lines[0], table.Text(group.Lines[0], ImportColumn.CustomerName) ?? "");
            ImportStep step;
            try
            {
                var (request, reason) = await RequestAsync(group, first, customer);
                step = request is null ? ImportStep.Ignore(first.Number, group.Number.ToString(), customer, reason!)
                    : new ImportStep(first.Number, group.Number.ToString(), customer, ImportAction.Add, "", async () =>
                    {
                        var billType = await types.GetRequiredAsync(typeId, ct);
                        var bill = await billService.AddAsync(billType, request, group.Number, ct);
                        await billService.CompleteAsync(bill, billType, ct);
                        return bill.Id;
                    });
            }
            catch (DomainException e)
            {
                step = ImportStep.Ignore(first.Number, group.Number.ToString(), customer, e.Message);
            }
            steps.Add((group.Date, group.Number, step));
        }
        // الترحيل بترتيب التاريخ، كالأصل، لأن السعر الوسطي يتبعه
        return [.. steps.OrderBy(s => s.Date).ThenBy(s => s.Number).Select(s => s.Step)];

        async Task<(BillRequest? Request, string? Reason)> RequestAsync(Group group, ImportLine first, string customerName)
        {
            string? Of(ImportColumn column) => table.Text(first, column);
            var branch = hasBranches ? branchOf.Find(group.Branch) : null;
            if (!numbers.Add((group.Number, branch?.Id ?? Guid.Empty)))
                return (null, Messages.ImportBillNumberUsed);
            if ((start is { } s && group.Date < s.Date) || (end is { } e && group.Date > e.Date))
                return (null, Messages.ImportBillDateOutside);
            await documentLock.EnsureOpenAsync(group.Date, type, ct);
            var isCredit = table.Number(first, ImportColumn.PaymentType) == 1;
            var customer = customerOf.Find(customerName);
            if (isCredit && customer is null)
                return (null, customerName.Length > 0 ? Messages.ImportCustomerUnknown : Messages.ImportCustomerMissing);
            CostCenter? center = null;
            if ((Of(ImportColumn.CostCenterCode) ?? Of(ImportColumn.CostCenterName)) is { } centerText && (center = centerOf.Find(centerText)) is null)
                return (null, Messages.ImportCostCenterUnknown);
            if (accountOf.Find(Of(ImportColumn.AccountCode) ?? Of(ImportColumn.AccountName)) is not { } account)
                return (null, Messages.ImportAccountUnknown);
            if (storeOf.Find(Of(ImportColumn.StoreCode) ?? Of(ImportColumn.StoreName)) is not { } store)
                return (null, Messages.ImportStoreUnknown);
            if (hasBranches && branch is null)
                return (null, Messages.ImportBranchUnknown);
            Currency? currency = null;
            if (Of(ImportColumn.CurrencyCode) is { } currencyText && (currency = currencyOf.Find(currencyText)) is null)
                return (null, Messages.ImportCurrencyUnknown);
            var dueDate = table.Date(first, ImportColumn.DueDate);
            if (dueDate < group.Date)
                return (null, Messages.ImportDueDateEarly);

            // سعر البرنامج يغلب إذا كان سعر الملف ناقصاً أو 1 لعملة غير أساسية
            var (currencyId, rate) = await currencyService.ResolveAsync(currency?.Id, null, group.Date, ct);
            if (rate != 1 && table.Number(first, ImportColumn.CurrencyRate) is { } given and > 0 && given != 1)
                rate = given;

            var items = new List<BillItemRequest>();
            foreach (var line in group.Lines)
            {
                var materialText = table.Text(line, ImportColumn.MaterialCode) ?? table.Text(line, ImportColumn.MaterialName) ?? "";
                if (materialOf.Find(materialText) is not { } material)
                    return (null, string.Format(Messages.ImportMaterialUnknown, materialText));
                var (quantity, bonus, price) = (table.Number(line, ImportColumn.Quantity)!.Value, table.Number(line, ImportColumn.BonusQuantity) ?? 0, table.Number(line, ImportColumn.Price) ?? 0);
                if (quantity <= 0)
                    return (null, Messages.ImportQuantityInvalid);
                if (bonus < 0)
                    return (null, Messages.ImportBonusInvalid);
                if (price < 0)
                    return (null, Messages.ImportPriceInvalid);
                var unit = material.MainUnit;
                if (table.Text(line, ImportColumn.Unit) is { } unitText)
                {
                    bool Is(string name) => unitText.Length > 0 && name.Equals(unitText, StringComparison.OrdinalIgnoreCase);
                    if (!Is(material.Unit1) && !Is(material.Unit2) && !Is(material.Unit3))
                        return (null, string.Format(Messages.ImportUnitUnknown, unitText));
                    unit = Is(material.Unit1) ? MaterialUnit.First : Is(material.Unit2) ? MaterialUnit.Second : MaterialUnit.Third;
                }
                var total = quantity * price;
                items.Add(new BillItemRequest
                {
                    MaterialId = material.Id, Quantity = quantity, Unit = unit, Price = price, BonusQuantity = bonus,
                    Quantity2 = Positive(ImportColumn.Quantity2, MaterialUnit.Second), Quantity3 = Positive(ImportColumn.Quantity3, MaterialUnit.Third),
                    Discount = table.Number(line, ImportColumn.Discount) ?? total * (table.Number(line, ImportColumn.DiscountPercent) ?? 0) / 100,
                    Extra = table.Number(line, ImportColumn.Extra) ?? total * (table.Number(line, ImportColumn.ExtraPercent) ?? 0) / 100,
                    ExpireDate = material.HasExpireDate ? table.Date(line, ImportColumn.ExpireDate) : null, Class = table.Text(line, ImportColumn.Class),
                    Notes = table.Text(line, ImportColumn.ItemNotes)
                });

                // الكمية بوحدة أخرى تُقبل فقط إذا كان معاملها متغيراً
                decimal? Positive(ImportColumn column, MaterialUnit other) =>
                    other != unit && material.HasVariableFactor(other) && table.Number(line, column) is { } value and > 0 ? value : null;
            }
            return (new BillRequest
            {
                BillTypeId = typeId, Date = group.Date, Items = items, CustomerId = customer?.Id, AccountId = account.Id,
                PaymentMethod = isCredit ? PaymentMethod.Credit : PaymentMethod.Cash, DueDate = isCredit ? dueDate : null, StoreId = store.Id, CostCenterId = center?.Id,
                BranchId = branch?.Id, CurrencyId = currencyId, CurrencyRate = rate, Notes = Of(ImportColumn.Notes)
            }, null);
        }
    }
}
