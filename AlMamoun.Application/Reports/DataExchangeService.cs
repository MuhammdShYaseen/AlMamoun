using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.Currencies;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Domain.Security;

namespace AlMamoun.Application.Reports;

/// <summary>
/// قيم منفردة لخلايا Excel، من قارئات التقارير نفسها وبصلاحياتها.
/// المصدر: prcDDE_GetData و prcDDEGetMat* و prcDDEGetGroup* و prcDDGetAccountsCount، وجدول الدوال في الوثائق الرسمية.
/// </summary>
public sealed class DataExchangeService(
    IRepository<Account> accounts,
    IRepository<Customer> customers,
    IRepository<CostCenter> costCenters,
    IRepository<Currency> currencies,
    IRepository<Material> materials,
    IRepository<MaterialGroup> groups,
    IRepository<Store> stores,
    IRepository<BillType> billTypes,
    IRepository<User> users,
    EntryLines entryLines,
    StockLines stockLines,
    StockAccess stock,
    CardAccess access,
    CardScope scope,
    ICurrentUser currentUser) : IDataExchangeService
{
    /// <summary>الفئة والحقول. علامة الاستفهام لما يجوز تركه.</summary>
    private static readonly Dictionary<DataFunction, (DataCategory Category, string Fields)> All = new()
    {
        [DataFunction.AcnGetCode] = (DataCategory.Accounts, "Account"),
        [DataFunction.AccGetName] = (DataCategory.Accounts, "Account"),
        [DataFunction.AcnBal] = (DataCategory.Accounts, "Account From To ShowUnposted"),
        [DataFunction.AcnDebit] = (DataCategory.Accounts, "Account From To"),
        [DataFunction.AcnCredit] = (DataCategory.Accounts, "Account From To"),
        [DataFunction.AcnGetSons] = (DataCategory.Accounts, "Account"),
        [DataFunction.AcnGetFinalName] = (DataCategory.Accounts, "Account"),
        [DataFunction.AcnGetFinalCode] = (DataCategory.Accounts, "Account"),
        [DataFunction.CustDebt] = (DataCategory.Customers, "Customer From To"),
        [DataFunction.CustAccName] = (DataCategory.Customers, "Customer"),
        [DataFunction.CustAccCode] = (DataCategory.Customers, "Customer"),
        [DataFunction.CustPhone1] = (DataCategory.Customers, "Customer"),
        [DataFunction.CustPhone2] = (DataCategory.Customers, "Customer"),
        [DataFunction.CustTelex] = (DataCategory.Customers, "Customer"),
        [DataFunction.CustFax] = (DataCategory.Customers, "Customer"),
        [DataFunction.CustNotes] = (DataCategory.Customers, "Customer"),
        [DataFunction.MatQnt] = (DataCategory.Materials, "Material From To Store?"),
        [DataFunction.MatQntRepSrcs] = (DataCategory.Materials, "Material From To Store? BillTypes"),
        [DataFunction.MatAvgPrice] = (DataCategory.Materials, "Material"),
        [DataFunction.MatLastPrice] = (DataCategory.Materials, "Material"),
        [DataFunction.MatMaxPrice] = (DataCategory.Materials, "Material"),
        [DataFunction.MatPolicy] = (DataCategory.Materials, "Material"),
        [DataFunction.MatSpec] = (DataCategory.Materials, "Material"),
        [DataFunction.MatUnity] = (DataCategory.Materials, "Material"),
        [DataFunction.MatGroup] = (DataCategory.Materials, "Material"),
        [DataFunction.MatNWhole] = (DataCategory.Materials, "Material"),
        [DataFunction.MatNHalf] = (DataCategory.Materials, "Material"),
        [DataFunction.MatNRetail] = (DataCategory.Materials, "Material"),
        [DataFunction.MatNEndUser] = (DataCategory.Materials, "Material"),
        [DataFunction.MatNExport] = (DataCategory.Materials, "Material"),
        [DataFunction.MatNVendor] = (DataCategory.Materials, "Material"),
        [DataFunction.MatOutBouns] = (DataCategory.Materials, "Material Store? From To"),
        [DataFunction.GrpNGrpCnt] = (DataCategory.Groups, "Group"),
        [DataFunction.GrpNMatCnt] = (DataCategory.Groups, "Group"),
        [DataFunction.AcnBalCont] = (DataCategory.Accounts, "Account From To ContraAccount ShowUnposted"),
        [DataFunction.AcnDebitCont] = (DataCategory.Accounts, "Account From To ContraAccount"),
        [DataFunction.AcnCreditCont] = (DataCategory.Accounts, "Account From To ContraAccount"),
        [DataFunction.AcnBalContCost] = (DataCategory.Accounts, "Account From To ContraAccount CostCenter ShowUnposted"),
        [DataFunction.AcnDebitContCost] = (DataCategory.Accounts, "Account From To ContraAccount CostCenter"),
        [DataFunction.AcnCreditContCost] = (DataCategory.Accounts, "Account From To ContraAccount CostCenter"),
        [DataFunction.AcnBalCost] = (DataCategory.Accounts, "Account From To CostCenter"),
        [DataFunction.AcnDebitCost] = (DataCategory.Accounts, "Account From To CostCenter"),
        [DataFunction.AcnCreditCost] = (DataCategory.Accounts, "Account From To CostCenter"),
        [DataFunction.CostBal] = (DataCategory.None, "CostCenter From To"),
        [DataFunction.MatQtyCost] = (DataCategory.Materials, "Material From To CostCenter"),
        [DataFunction.CurGL] = (DataCategory.Accounts, "Account From To Currency"),
        [DataFunction.MatValue] = (DataCategory.Materials, "Material From To Currency? BillTypes CustomerAccount?"),
        [DataFunction.MatQntBill] = (DataCategory.Materials, "Material From To Unit? BillTypes CustomerAccount?"),
        [DataFunction.MatQntBillBonus] = (DataCategory.Materials, "Material From To Unit? BillTypes CustomerAccount?"),
        [DataFunction.MatUnitName] = (DataCategory.Materials, "Material Unit?"),
        [DataFunction.BillCount] = (DataCategory.None, "From To BillTypes CustomerAccount?"),
        [DataFunction.GroupValue] = (DataCategory.Groups, "Group From To Currency? BillTypes CustomerAccount?"),
        [DataFunction.GroupQntBill] = (DataCategory.Groups, "Group From To Unit? BillTypes CustomerAccount?"),
        [DataFunction.BillCountMt] = (DataCategory.Materials, "Material From To BillTypes CustomerAccount?"),
        [DataFunction.BillCountGr] = (DataCategory.Groups, "Group From To BillTypes CustomerAccount?"),
        [DataFunction.AccoutAllCount] = (DataCategory.Accounts, "Account"),
        [DataFunction.CustCountBillDtrRng] = (DataCategory.None, "From To BillTypes"),
        [DataFunction.CustCountBillDtrRngProduct] = (DataCategory.Materials, "Material From To BillTypes"),
        [DataFunction.CustCountBillDtrRngGroup] = (DataCategory.Groups, "Group From To BillTypes"),
        [DataFunction.GetCurLoginName] = (DataCategory.None, "")
    };

    public Task<IReadOnlyList<DataFunctionInfo>> GetFunctionsAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<DataFunctionInfo>>([.. All.Select(f => new DataFunctionInfo(f.Key, f.Key.ToText(), f.Value.Category, FieldsOf(f.Key)))]);

    private static List<DataFunctionField> FieldsOf(DataFunction function) =>
        [.. All[function].Fields.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(f => new DataFunctionField(Enum.Parse<DataField>(f.TrimEnd('?')), !f.EndsWith('?') && f != nameof(DataField.ShowUnposted)))];

    public async Task<DataValue> GetValueAsync(DataFunction function, DataValueRequest r, CancellationToken ct = default)
    {
        foreach (var field in FieldsOf(function).Where(f => f.IsRequired && !IsSent(r, f.Field)))
            throw new DomainException("DataField", Messages.DataFieldRequired, field.Field.ToText());
        r = OnlyFieldsOf(function, r);
        if (r.From > r.To)
            throw new DomainException("Period", Messages.PeriodEndBeforeStart);
        return All[function].Category switch
        {
            DataCategory.Accounts => await OfAccountAsync(function, r, ct),
            DataCategory.Customers => await OfCustomerAsync(function, r, ct),
            DataCategory.Materials => await OfMaterialAsync(function, r, ct),
            DataCategory.Groups => await OfGroupAsync(function, r, ct),
            _ => function switch
            {
                DataFunction.CostBal => Of((await SumAsync(r, null, ct)).Sum(l => l.Debit - l.Credit)),
                DataFunction.GetCurLoginName => Of(await users.Query().Where(u => u.Id == currentUser.UserId).Select(u => u.LoginName).FirstOrDefaultAsync(ct)),
                _ => await OfBillsAsync(function, r, null, null, ct)
            }
        };
    }

    /// <summary>ما لا تأخذه الدالة لا يقيّدها.</summary>
    private static DataValueRequest OnlyFieldsOf(DataFunction function, DataValueRequest r)
    {
        var fields = FieldsOf(function).Select(f => f.Field).ToHashSet();
        T? If<T>(DataField field, T? value) => fields.Contains(field) ? value : default;
        return new DataValueRequest
        {
            Account = If(DataField.Account, r.Account), ContraAccount = If(DataField.ContraAccount, r.ContraAccount), CostCenter = If(DataField.CostCenter, r.CostCenter),
            Currency = If(DataField.Currency, r.Currency), From = If(DataField.From, r.From), To = If(DataField.To, r.To), Customer = If(DataField.Customer, r.Customer),
            Material = If(DataField.Material, r.Material), Store = If(DataField.Store, r.Store), Group = If(DataField.Group, r.Group),
            BillTypes = If(DataField.BillTypes, r.BillTypes), Unit = fields.Contains(DataField.Unit) ? r.Unit : ReportUnit.Default,
            CustomerAccount = If(DataField.CustomerAccount, r.CustomerAccount), ShowUnposted = If(DataField.ShowUnposted, r.ShowUnposted)
        };
    }

    private static bool IsSent(DataValueRequest r, DataField field) => field switch
    {
        DataField.Account => r.Account is { Length: > 0 },
        DataField.ContraAccount => r.ContraAccount is { Length: > 0 },
        DataField.CostCenter => r.CostCenter is { Length: > 0 },
        DataField.Currency => r.Currency is { Length: > 0 },
        DataField.From => r.From is not null,
        DataField.To => r.To is not null,
        DataField.Customer => r.Customer is { Length: > 0 },
        DataField.Material => r.Material is { Length: > 0 },
        DataField.Group => r.Group is { Length: > 0 },
        DataField.BillTypes => r.BillTypes is { Count: > 0 },
        _ => true
    };

    private static DataValue Of(decimal number) => new(number, null);
    private static DataValue Of(string? text) => new(null, text ?? "");

    // ── الحسابات والزبائن ────────────────────────────────────────────────────

    private async Task<DataValue> OfAccountAsync(DataFunction function, DataValueRequest r, CancellationToken ct)
    {
        var account = await AccountAsync(r.Account!, ct);
        switch (function)
        {
            case DataFunction.AcnGetCode:
                return Of(account.Code);
            case DataFunction.AccGetName:
                return Of(account.Name);
            case DataFunction.AcnGetSons:
                return Of(await accounts.Query().CountAsync(a => a.ParentId == account.Id, ct));
            case DataFunction.AccoutAllCount:
                return Of((await scope.OfAccountAsync(account.Id, ct)).Count - 1);
            case DataFunction.AcnGetFinalName or DataFunction.AcnGetFinalCode:
                var final = account.FinalAccountId == Guid.Empty ? null : await accounts.GetByIdAsync(account.FinalAccountId, ct);
                return Of(function == DataFunction.AcnGetFinalName ? final?.Name : final?.Code);
        }
        var lines = await SumAsync(r, account.Id, ct);
        if (function == DataFunction.CurGL)
        {
            var currency = await currencies.Query().AsNoTracking().Where(c => c.Code == r.Currency || c.Name == r.Currency || c.LatinName == r.Currency)
                .FirstOrDefaultAsync(ct) ?? throw RepositoryExtensions.NotFound<Currency>();
            // حركات الحساب المسجّلة بهذه العملة، بقيمتها فيها
            return Of(lines.Where(l => l.CurrencyId == currency.Id && l.Rate != 0).Sum(l => (l.Debit - l.Credit) / l.Rate));
        }
        return function.ToString() switch
        {
            var name when name.StartsWith("AcnDebit", StringComparison.Ordinal) => Of(lines.Sum(l => l.Debit)),
            var name when name.StartsWith("AcnCredit", StringComparison.Ordinal) => Of(lines.Sum(l => l.Credit)),
            _ => Of(lines.Sum(l => l.Debit - l.Credit))
        };
    }

    private async Task<DataValue> OfCustomerAsync(DataFunction function, DataValueRequest r, CancellationToken ct)
    {
        var customer = await (await access.CustomersAsync(customers.Query(), ct)).AsNoTracking()
            .Where(c => c.CustomerName == r.Customer || c.LatinName == r.Customer).OrderByDescending(c => c.CustomerName == r.Customer).FirstOrDefaultAsync(ct)
            ?? throw RepositoryExtensions.NotFound<Customer>();
        if (function == DataFunction.CustDebt)
            return Of((await SumAsync(r, customer.AccountId, ct)).Sum(l => l.Debit - l.Credit));
        if (function is DataFunction.CustAccName or DataFunction.CustAccCode)
        {
            var account = await accounts.GetByIdAsync(customer.AccountId, ct);
            return Of(function == DataFunction.CustAccName ? account?.Name : account?.Code);
        }
        return Of(function switch
        {
            DataFunction.CustPhone1 => customer.Phone1,
            DataFunction.CustPhone2 => customer.Phone2,
            DataFunction.CustTelex => customer.Telex,
            DataFunction.CustFax => customer.Fax,
            _ => customer.Notes
        });
    }

    private async Task<Account> AccountAsync(string text, CancellationToken ct) =>
        await (await access.AccountsAsync(accounts.Query(), ct)).AsNoTracking().Where(a => a.Code == text || a.Name == text || a.LatinName == text)
            .OrderByDescending(a => a.Code == text).ThenByDescending(a => a.Name == text).FirstOrDefaultAsync(ct) ?? throw RepositoryExtensions.NotFound<Account>();

    /// <summary>حركات حساب وما تحته، أو مركز كلفة وما تحته، في المدة. غير المرحّل يدخل إذا طُلب.</summary>
    private async Task<List<LineSum>> SumAsync(DataValueRequest r, Guid? accountId, CancellationToken ct)
    {
        var filter = new EntryReportFilter
        {
            From = r.From, To = r.To, Posting = r.ShowUnposted ? EntryPosting.All : EntryPosting.Posted,
            CostCenterId = r.CostCenter is { Length: > 0 } center ? await CostCenterAsync(center, ct) : null,
            ContraAccountId = r.ContraAccount is { Length: > 0 } contra ? (await AccountAsync(contra, ct)).Id : null
        };
        var rows = EntryLines.Within(await entryLines.SelectAsync(filter, ct, reading: EntryReading.Balances), filter);
        if (accountId is { } id)
        {
            var ids = (await scope.OfAccountAsync(id, ct)).ConvertAll(a => a.Id);
            rows = rows.Where(l => ids.Contains(l.Line.AccountId));
        }
        return await EntryLines.SumAsync(rows, ct);
    }

    private async Task<Guid> CostCenterAsync(string text, CancellationToken ct)
    {
        var id = await costCenters.Query().Where(c => c.Code == text || c.Name == text || c.LatinName == text).OrderByDescending(c => c.Code == text)
            .Select(c => (Guid?)c.Id).FirstOrDefaultAsync(ct);
        return id is { } found && (await access.TreeAsync(PermissionSubject.CostCenter, PermissionOperation.Browse, ct))(found) ? found : throw RepositoryExtensions.NotFound<CostCenter>();
    }

    // ── المواد والمجموعات والفواتير ──────────────────────────────────────────

    private async Task<DataValue> OfMaterialAsync(DataFunction function, DataValueRequest r, CancellationToken ct)
    {
        var card = await (await access.MaterialsAsync(materials.Query(), PermissionOperation.Browse, ct)).AsNoTracking()
            .Where(m => m.Code == r.Material || m.Name == r.Material || m.LatinName == r.Material)
            .OrderByDescending(m => m.Code == r.Material).ThenByDescending(m => m.Name == r.Material).FirstOrDefaultAsync(ct) ?? throw RepositoryExtensions.NotFound<Material>();
        switch (function)
        {
            case DataFunction.MatAvgPrice:
                return Of((await stock.LoadAsync(ct)).AverageOf(card, card.AveragePrice));
            case DataFunction.MatLastPrice:
                return Of((await stock.LoadAsync(ct)).LastPriceOf(card, card.LastPrice));
            case DataFunction.MatMaxPrice:
                return Of((await stock.LoadAsync(ct)).LastPriceOf(card, card.MaxPrice));
            case DataFunction.MatPolicy:
                return Of(card.PriceBasis.ToText());
            case DataFunction.MatSpec:
                return Of(card.Specification);
            case DataFunction.MatUnity:
                return Of(card.Unit1);
            case DataFunction.MatUnitName:
                return Of(card.UnitName(StockLines.UnitOf(r.Unit, card)));
            case DataFunction.MatGroup:
                return Of(await groups.Query().Where(g => g.Id == card.GroupId).Select(g => g.Name).FirstOrDefaultAsync(ct));
            case DataFunction.MatNWhole:
                return Of(card.SellingPrice(MaterialPriceType.Whole, MaterialUnit.First));
            case DataFunction.MatNHalf:
                return Of(card.SellingPrice(MaterialPriceType.Half, MaterialUnit.First));
            case DataFunction.MatNRetail:
                return Of(card.SellingPrice(MaterialPriceType.Retail, MaterialUnit.First));
            case DataFunction.MatNEndUser:
                return Of(card.SellingPrice(MaterialPriceType.EndUser, MaterialUnit.First));
            case DataFunction.MatNExport:
                return Of(card.SellingPrice(MaterialPriceType.Export, MaterialUnit.First));
            case DataFunction.MatNVendor:
                return Of(card.SellingPrice(MaterialPriceType.Vendor, MaterialUnit.First));
            default:
                return await OfBillsAsync(function, r, card.Id, null, ct);
        }
    }

    private async Task<DataValue> OfGroupAsync(DataFunction function, DataValueRequest r, CancellationToken ct)
    {
        var id = await groups.Query().Where(g => g.Code == r.Group || g.Name == r.Group || g.LatinName == r.Group).OrderByDescending(g => g.Code == r.Group)
            .Select(g => (Guid?)g.Id).FirstOrDefaultAsync(ct);
        if (id is not { } groupId || !(await access.TreeAsync(PermissionSubject.MaterialGroup, PermissionOperation.Browse, ct))(groupId))
            throw RepositoryExtensions.NotFound<MaterialGroup>();
        return function switch
        {
            DataFunction.GrpNGrpCnt => Of(await groups.Query().CountAsync(g => g.ParentId == groupId, ct)),
            DataFunction.GrpNMatCnt => Of(await materials.Query().CountAsync(m => m.GroupId == groupId, ct)),
            _ => await OfBillsAsync(function, r, null, groupId, ct)
        };
    }

    /// <summary>ما يُحسب من أقلام الفواتير. الإدخال موجب والإخراج سالب. القيم وكميات الأنماط من المرحّل وحده، والأعداد وكميات المستودعات من الكل، كالأصل.</summary>
    private async Task<DataValue> OfBillsAsync(DataFunction function, DataValueRequest r, Guid? materialId, Guid? groupId, CancellationToken ct)
    {
        var onlyPosted = function is DataFunction.MatValue or DataFunction.GroupValue or DataFunction.MatQntBill or DataFunction.MatQntBillBonus or DataFunction.GroupQntBill;
        var isBalance = function is DataFunction.MatQnt or DataFunction.MatQntRepSrcs or DataFunction.MatQtyCost;
        var filter = new StockReportFilter
        {
            From = r.From, To = r.To, Posting = onlyPosted ? EntryPosting.Posted : EntryPosting.All, Unit = r.Unit, MaterialId = materialId, GroupId = groupId,
            StoreId = r.Store is { Length: > 0 } store ? await StoreAsync(store, ct) : null,
            CostCenterId = r.CostCenter is { Length: > 0 } center ? await CostCenterAsync(center, ct) : null,
            CurrencyId = r.Currency is { Length: > 0 } currency ? await currencies.Query().Where(c => c.Code == currency || c.Name == currency || c.LatinName == currency)
                .Select(c => (Guid?)c.Id).FirstOrDefaultAsync(ct) ?? throw RepositoryExtensions.NotFound<Currency>() : null,
            BillTypeIds = r.BillTypes is { Count: > 0 } names ? await TypesAsync(names, ct) : null,
            AccountId = r.CustomerAccount is { Length: > 0 } account ? (await AccountAsync(account, ct)).Id : null
        };
        var (from, to) = StockLines.PeriodOf(filter);
        var data = await stockLines.LoadAsync(filter, from, to, ct, reading: isBalance ? StockReading.Balance : StockReading.Visible);
        var lines = data.Lines;
        return Of(function switch
        {
            DataFunction.MatQnt or DataFunction.MatQntRepSrcs or DataFunction.MatQtyCost => lines.Sum(l => l.Signed),
            DataFunction.MatOutBouns => lines.Where(l => !l.IsInput).Sum(l => l.Bonus),
            DataFunction.MatQntBillBonus => lines.Sum(l => l.Signed / StockLines.FactorOf(r.Unit, l)),
            DataFunction.MatQntBill or DataFunction.GroupQntBill => lines.Sum(l => (l.IsInput ? l.Quantity : -l.Quantity) / StockLines.FactorOf(r.Unit, l)),
            DataFunction.MatValue or DataFunction.GroupValue => lines.Sum(l => l.IsInput ? l.Value : -l.Value),
            DataFunction.BillCount or DataFunction.BillCountMt or DataFunction.BillCountGr => lines.Select(l => l.BillId).Distinct().Count(),
            _ => lines.Select(l => l.CustomerId).Where(id => id != Guid.Empty).Distinct().Count()
        });
    }

    private async Task<Guid> StoreAsync(string text, CancellationToken ct)
    {
        var id = await stores.Query().Where(s => s.Code == text || s.Name == text || s.LatinName == text).OrderByDescending(s => s.Code == text)
            .Select(s => (Guid?)s.Id).FirstOrDefaultAsync(ct);
        return id is { } found && (await access.TreeAsync(PermissionSubject.Store, PermissionOperation.Browse, ct))(found) ? found : throw RepositoryExtensions.NotFound<Store>();
    }

    private async Task<List<Guid>> TypesAsync(IReadOnlyList<string> names, CancellationToken ct)
    {
        var all = await billTypes.Query().AsNoTracking().OrderBy(t => t.SortNumber).ToListAsync(ct);
        return [.. names.Select(n => (all.Find(t => t.Abbreviation == n || t.LatinAbbreviation == n) ?? all.Find(t => t.Name == n || t.LatinName == n)
            ?? throw RepositoryExtensions.NotFound<BillType>()).Id)];
    }
}
