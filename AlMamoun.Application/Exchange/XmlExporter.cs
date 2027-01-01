using System.Xml.Linq;
using AlMamoun.Application.Bills;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Exchange;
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
using AlMamoun.Domain.Inventory.SerialNumbers;
using AlMamoun.Domain.Inventory.Stores;
using static AlMamoun.Application.Exchange.XmlText;

namespace AlMamoun.Application.Exchange;

/// <summary>
/// يكتب المستندات وكل ما تحتاجه من بطاقات مع آبائها. أسماء العناصر وترتيبها من ملف كتبه البرنامج الأصلي (الإصدار 3.1).
/// المصدر: prcGetExportedBills و prcImpExpGetLists و prcImpExpGetAccList و prcImpExpGetChecksOfBills.
/// </summary>
public sealed class XmlExporter(
    IRepository<Bill> bills,
    IRepository<PaymentVoucher> vouchers,
    IRepository<Cheque> cheques,
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<BillType> billTypes,
    IRepository<JournalEntryType> voucherTypes,
    IRepository<ChequeType> chequeTypes,
    IRepository<Account> accounts,
    IRepository<Customer> customers,
    IRepository<MaterialGroup> groups,
    IRepository<Store> stores,
    IRepository<CostCenter> costCenters,
    IRepository<Material> materials,
    IRepository<MaterialAccounts> materialAccounts,
    IRepository<Currency> currencies,
    IRepository<SerialNumber> serials,
    DocumentAccess documents,
    CardAccess access)
{
    private const int Chunk = 1000;

    internal async Task<XmlExportFile> ExportAsync(XmlExportRequest r, CancellationToken ct)
    {
        var (from, to) = (r.From?.Date ?? new DateTime(1753, 1, 1), (r.To?.Date ?? new DateTime(9999, 12, 30)).AddDays(1));
        if (from >= to)
            throw new DomainException("Period", Messages.PeriodEndBeforeStart);
        var wanted = r.Types.DistinctBy(t => t.TypeId).ToDictionary(t => t.TypeId);
        var typeIds = wanted.Keys.ToList();
        var billTypeOf = await billTypes.Query().AsNoTracking().Where(t => typeIds.Contains(t.Id)).ToDictionaryAsync(t => t.Id, ct);
        var voucherTypeOf = await voucherTypes.Query().AsNoTracking().Where(t => typeIds.Contains(t.Id)).ToDictionaryAsync(t => t.Id, ct);
        var chequeTypeOf = await chequeTypes.Query().AsNoTracking().Where(t => typeIds.Contains(t.Id)).ToDictionaryAsync(t => t.Id, ct);
        if (typeIds.Find(id => !billTypeOf.ContainsKey(id) && !voucherTypeOf.ContainsKey(id) && !chequeTypeOf.ContainsKey(id)) is var unknown && unknown != Guid.Empty)
            throw RepositoryExtensions.NotFound<BillType>();
        foreach (var type in billTypeOf.Values)
            BillService.EnsureOrdinary(type);
        bool InRange(Guid typeId, int number) => wanted[typeId] is var t && number >= (t.FromNumber ?? int.MinValue) && number <= (t.ToNumber ?? int.MaxValue);

        // ── المستندات
        var billTypeIds = billTypeOf.Keys.ToList();
        var foundBills = (await (await documents.VisibleAsync(bills.Query(), ct)).AsNoTracking()
            .Where(b => billTypeIds.Contains(b.BillTypeId) && b.Date >= from && b.Date < to && (r.StoreId == null || b.StoreId == r.StoreId))
            .OrderBy(b => b.Date).ThenBy(b => b.Number).ToListAsync(ct)).FindAll(b => InRange(b.BillTypeId, b.Number));
        // ما لا يرى أسعاره لا يُصدَّر بأصفار
        var hidden = await documents.WithoutPricesAsync(foundBills.Select(b => b.Id), ct);
        foundBills.RemoveAll(b => hidden.Contains(b.Id));
        var billIds = foundBills.Select(b => b.Id).ToHashSet();

        var chequeTypeIds = chequeTypeOf.Keys.ToList();
        var foundCheques = (await (await documents.VisibleAsync(cheques.Query(), ct)).AsNoTracking()
            .Where(c => chequeTypeIds.Contains(c.ChequeTypeId) && c.Date >= from && c.Date < to).OrderBy(c => c.Date).ThenBy(c => c.Number).ToListAsync(ct))
            .FindAll(c => InRange(c.ChequeTypeId, c.Number));
        var ofBills = new List<Cheque>();
        foreach (var part in billIds.Chunk(Chunk))
            ofBills.AddRange(await (await documents.VisibleAsync(cheques.Query(), ct)).AsNoTracking().Where(c => part.Contains(c.ParentId)).OrderBy(c => c.Number).ToListAsync(ct));
        foundCheques.RemoveAll(c => billIds.Contains(c.ParentId));
        var neededTypes = ofBills.Select(c => c.ChequeTypeId).Where(id => !chequeTypeOf.ContainsKey(id)).Distinct().ToList();
        foreach (var type in await chequeTypes.Query().AsNoTracking().Where(t => neededTypes.Contains(t.Id)).ToListAsync(ct))
            chequeTypeOf[type.Id] = type;

        var voucherTypeIds = voucherTypeOf.Keys.ToList();
        var foundVouchers = (await (await documents.VisibleAsync(vouchers.Query(), ct)).AsNoTracking()
            .Where(v => voucherTypeIds.Contains(v.TypeId) && v.Date >= from && v.Date < to).OrderBy(v => v.Date).ThenBy(v => v.Number).ToListAsync(ct))
            .FindAll(v => InRange(v.TypeId, v.Number));
        var entryOf = new Dictionary<Guid, JournalEntry>();
        foreach (var part in foundVouchers.Select(v => v.Id).Chunk(Chunk))
            foreach (var x in await (
                from s in sources.Query() join e in entries.Query() on s.JournalEntryId equals e.Id
                where part.Contains(s.SourceId) && s.SourceType == JournalEntrySourceType.PaymentVoucher select new { s.SourceId, Entry = e }).AsNoTracking().ToListAsync(ct))
                entryOf.TryAdd(x.SourceId, x.Entry);
        var manual = !r.ManualEntries ? [] : await (await documents.VisibleAsync(entries.Query(), ct)).AsNoTracking()
            .Where(e => e.Date >= from && e.Date < to && (r.EntryFrom == null || e.Number >= r.EntryFrom) && (r.EntryTo == null || e.Number <= r.EntryTo)
                && !sources.Query().Any(s => s.JournalEntryId == e.Id)).OrderBy(e => e.Date).ThenBy(e => e.Number).ToListAsync(ct);
        var serialsOf = await SerialsAsync(foundBills, ct);

        // ── البطاقات التي تحتاجها، مع آبائها
        var lines = entryOf.Values.Concat(manual).SelectMany(e => e.Lines).ToList();
        var items = foundBills.SelectMany(b => b.Items).ToList();
        var allCheques = ofBills.Concat(foundCheques).ToList();
        var chosenMaterials = await ByCodeAsync(await access.MaterialsAsync(materials.Query(), PermissionOperation.Browse, ct), r.Materials, ct);
        var materialCards = await LoadAsync(materials, items.Select(i => i.MaterialId), chosenMaterials, ct);
        var groupCards = WithParents(await groups.Query().AsNoTracking().ToListAsync(ct), g => g.ParentId,
            [.. materialCards.Select(m => m.GroupId), .. (await ByCodeAsync(groups.Query(), r.Groups, ct)).Select(g => g.Id)]);
        var groupIsVisible = await access.TreeAsync(PermissionSubject.MaterialGroup, PermissionOperation.Browse, ct);
        groupCards.RemoveAll(g => !groupIsVisible(g.Id));
        var storeCards = WithParents(await stores.Query().AsNoTracking().ToListAsync(ct), s => s.ParentId,
            [.. foundBills.Select(b => b.StoreId), .. items.Select(i => i.StoreId), .. (await ByCodeAsync(stores.Query(), r.Stores, ct)).Select(s => s.Id)]);
        var centerCards = WithParents(await costCenters.Query().AsNoTracking().ToListAsync(ct), c => c.ParentId,
            [.. foundBills.Select(b => b.CostCenterId), .. items.Select(i => i.CostCenterId), .. foundBills.SelectMany(b => b.Adjustments).Select(a => a.CostCenterId),
             .. lines.Select(l => l.CostCenterId), .. allCheques.SelectMany(c => new[] { c.CostCenter1Id, c.CostCenter2Id }), .. (await ByCodeAsync(costCenters.Query(), r.CostCenters, ct)).Select(c => c.Id)]);
        var customerCards = await LoadAsync(customers, foundBills.Select(b => b.CustomerId),
            r.AllCustomers ? await (await access.CustomersAsync(customers.Query(), ct)).AsNoTracking().ToListAsync(ct) : [], ct);
        var cardAccounts = !r.WithMaterialAccounts ? [] : await materialAccounts.Query().AsNoTracking()
            .Where(a => a.Type == MaterialAccountsOwner.Material || a.Type == MaterialAccountsOwner.MaterialGroup).ToListAsync(ct);
        var owners = materialCards.Select(m => m.Id).Concat(groupCards.Select(g => g.Id)).ToHashSet();
        cardAccounts.RemoveAll(a => !owners.Contains(a.ObjectId) || !billTypeOf.ContainsKey(a.BillTypeId));
        var accountCards = await accounts.Query().AsNoTracking().ToListAsync(ct);
        var finals = accountCards.ToDictionary(a => a.Id, a => a.FinalAccountId);
        HashSet<Guid> accountIds =
            [.. lines.Select(l => l.AccountId), .. lines.Select(l => l.ContraAccountId), .. foundVouchers.Select(v => v.AccountId), .. customerCards.Select(c => c.AccountId),
             .. foundBills.SelectMany(b => AccountsOf(b)), .. allCheques.SelectMany(c => new[] { c.AccountId, c.Account2Id }), .. storeCards.Select(s => s.AccountId),
             .. cardAccounts.SelectMany(a => AccountsOf(a)), .. chequeTypeOf.Values.SelectMany(t => new[] { t.DefaultPayAccountId, t.DefaultReceiveAccountId }),
             .. (await ByCodeAsync(await access.AccountsAsync(accounts.Query(), ct), r.Accounts, ct)).Select(a => a.Id)];
        accountIds.UnionWith(WithParents(accountCards, a => a.ParentId, accountIds).Select(a => finals[a.Id]).ToList());
        accountCards = WithParents(accountCards, a => a.ParentId, accountIds);
        var used = new HashSet<Guid>([.. accountCards.Select(a => a.CurrencyId), .. materialCards.Select(m => m.CurrencyId), .. foundBills.Select(b => b.CurrencyId),
            .. foundBills.SelectMany(b => b.Adjustments).Select(a => a.CurrencyId), .. lines.Select(l => l.CurrencyId), .. entryOf.Values.Concat(manual).Select(e => e.CurrencyId),
            .. foundVouchers.Select(v => v.CurrencyId), .. allCheques.Select(c => c.CurrencyId)]);
        var currencyCards = (await currencies.Query().AsNoTracking().OrderBy(c => c.Number).ToListAsync(ct)).FindAll(c => used.Contains(c.Id) || c.Rate == 1);

        // ── الملف
        static List<TypeNumbers> Numbers(IEnumerable<Guid> types, IEnumerable<(Guid TypeId, int Number)> found)
        {
            var numbers = found.ToLookup(f => f.TypeId, f => f.Number);
            return [.. types.Select(id => new TypeNumbers(id, numbers[id].DefaultIfEmpty().Min(), numbers[id].DefaultIfEmpty().Max()))];
        }
        var billNumbers = Numbers(billTypeOf.Values.OrderBy(t => t.SortNumber).Select(t => t.Id), foundBills.Select(b => (b.BillTypeId, b.Number)));
        var chequeNumbers = Numbers(chequeTypeOf.Values.OrderBy(t => t.SortNumber).Select(t => t.Id), allCheques.Select(c => (c.ChequeTypeId, c.Number)));
        var voucherNumbers = Numbers(voucherTypeOf.Values.OrderBy(t => t.SortNumber).Select(t => t.Id), foundVouchers.Select(v => (v.TypeId, v.Number)));
        static XElement[] Range(Guid typeId, List<TypeNumbers> numbers) => numbers.Find(n => n.TypeId == typeId) is { } n ? [Of("From", n.From), Of("To", n.To)] : [];
        var fileId = Guid.NewGuid();
        // اسم النمط بلغة المستخدم كما في الأصل، ولا يبقى الاسم اللاتيني فارغاً لأن شاشة اختيار الأنماط تعرضه وحده
        var unitOf = materialCards.ToDictionary(m => m.Id);
        var checksOf = ofBills.ToLookup(c => c.ParentId);
        var export = new XElement("Export",
            new XElement("ExportVersion", Of("V", XmlText.Version), Of("Id", fileId)),
            Settings(r, billNumbers, voucherNumbers, chequeNumbers),
            new XElement("ExportType", Of("T", 1)),
            billTypeOf.Count == 0 ? null : new XElement("BillsTypes", billTypeOf.Values.OrderBy(t => t.SortNumber).Select(t => new XElement("D",
                Of("Type", t.Id), Of("Name", LocalName.Of(t.Name, t.LatinName)), Of("LatinName", t.LatinName.Length > 0 ? t.LatinName : t.Name), Of("iType", t.Kind), Range(t.Id, billNumbers)))),
            chequeTypeOf.Count == 0 ? null : new XElement("ChkDesc", chequeTypeOf.Values.OrderBy(t => t.SortNumber).Select(t => new XElement("K",
                Of("Type", t.Id), Of("Name", LocalName.Of(t.Name, t.LatinName)), Of("LatinName", t.LatinName.Length > 0 ? t.LatinName : t.Name), Of("DefPayAccGuid", t.DefaultPayAccountId), Of("DefRecAccGuid", t.DefaultReceiveAccountId),
                Range(t.Id, chequeNumbers)))),
            voucherTypeOf.Count == 0 ? null : new XElement("PayDesc", voucherTypeOf.Values.OrderBy(t => t.SortNumber).Select(t => new XElement("Y",
                Of("Type", t.Id), Of("Name", LocalName.Of(t.Name, t.LatinName)), Of("LatinName", t.LatinName.Length > 0 ? t.LatinName : t.Name), Range(t.Id, voucherNumbers), Of("TaxType", 0)))),
            new XElement("Currency", Of("CurrencyCount", currencyCards.Count), currencyCards.Select(CurrencyOf)),
            new XElement("GCCTaxSystemOption", Of("GCCTaxSystemOptionFlag", 0)), new XElement("GCCTaxSystemCountry", Of("xmlGCCTaxSystemCountryNumber", 0)),
            new XElement("Accounts", Of("AccountsCount", accountCards.Count), accountCards.Select(AccountOf)),
            new XElement("Customers", Of("CustomersCount", customerCards.Count), customerCards.OrderBy(c => c.Number).Select(CustomerOf)),
            new XElement("Groups", Of("GroupsCount", groupCards.Count), groupCards.Select(GroupOf)),
            new XElement("Stores", Of("StoresCount", storeCards.Count), storeCards.Select(StoreOf)),
            centerCards.Count == 0 ? null : new XElement("Cost1", Of("CostCount", centerCards.Count), centerCards.Select(CenterOf)),
            new XElement("Materials", Of("MaterialsCount", materialCards.Count), materialCards.OrderBy(m => m.Number).Select(MaterialOf)),
            cardAccounts.Count == 0 ? null : new XElement("MatAcc", cardAccounts.Select(MaterialAccountsOf)),
            new XElement("Pay", Of("PayCount", foundVouchers.Count), foundVouchers.Where(v => entryOf.ContainsKey(v.Id)).Select(v => VoucherOf(v, entryOf[v.Id]))),
            new XElement("CEntry", manual.Select(EntryOf), Of("EntryCount", manual.Count)),
            new XElement("BillGuids", foundBills.Select(b => Of("BillGuid", b.Id))), Of("BillTotCount", foundBills.Count),
            foundBills.Select(b => BillOf(b, r.CreditBillsAsCash, unitOf, checksOf[b.Id], serialsOf)),
            new XElement("Checks", foundCheques.Select(ChequeOf)));
        var name = $"AlMamoun-{DateTime.Now:yyyyMMdd-HHmmss}";
        return new XmlExportFile($"{name}.{(r.Zip ? "zip" : "xml")}", await SaveAsync(export, $"{name}.xml", r.Zip, ct));
    }

    private async Task<Dictionary<Guid, List<string>>> SerialsAsync(List<Bill> found, CancellationToken ct)
    {
        var result = new Dictionary<Guid, List<string>>();
        foreach (var part in found.SelectMany(b => b.Items).Select(i => i.Id).Chunk(Chunk))
            foreach (var s in await serials.Query().SelectMany(s => s.Movements, (s, m) => new { s.Value, m.BillItemId, m.Item }).Where(x => part.Contains(x.BillItemId))
                .OrderBy(x => x.Item).ToListAsync(ct))
                (result.TryGetValue(s.BillItemId, out var list) ? list : result[s.BillItemId] = []).Add(s.Value);
        return result;
    }

    private static async Task<List<T>> ByCodeAsync<T>(IQueryable<T> query, CodeRange? range, CancellationToken ct) where T : CardEntity
    {
        if (range is null)
            return [];
        var (from, to) = (range.From ?? "", range.To ?? "");
        return await query.AsNoTracking().Where(c => (from == "" || string.Compare(c.Code, from) >= 0) && (to == "" || string.Compare(c.Code, to) <= 0)).ToListAsync(ct);
    }

    private static async Task<List<T>> LoadAsync<T>(IRepository<T> repository, IEnumerable<Guid> ids, List<T> chosen, CancellationToken ct) where T : AggregateRoot
    {
        var known = chosen.Select(c => c.Id).ToHashSet();
        foreach (var part in ids.Where(id => id != Guid.Empty && known.Add(id)).ToList().Chunk(Chunk))
            chosen.AddRange(await repository.Query().AsNoTracking().Where(c => part.Contains(c.Id)).ToListAsync(ct));
        return chosen;
    }

    /// <summary>البطاقات المطلوبة وآباؤها، والأب قبل ابنه.</summary>
    private static List<T> WithParents<T>(List<T> all, Func<T, Guid> parentOf, IEnumerable<Guid> ids) where T : Entity
    {
        var byId = all.ToDictionary(c => c.Id);
        var (done, result) = (new HashSet<Guid>(), new List<T>());
        foreach (var id in ids)
        {
            var path = new Stack<T>();
            for (var card = byId.GetValueOrDefault(id); card is not null && done.Add(card.Id); card = byId.GetValueOrDefault(parentOf(card)))
                path.Push(card);
            result.AddRange(path);
        }
        return result;
    }

    private static Guid[] AccountsOf(Bill b) =>
        [b.CustomerAccountId, b.MaterialAccountId, b.ItemsDiscountAccountId, b.BonusDiscountAccountId, b.FirstPaymentAccountId, b.ItemsExtraAccountId, b.CostAccountId,
         b.StockAccountId, b.VatAccountId, b.BonusAccountId, b.BonusContraAccountId, .. b.Adjustments.SelectMany(a => new[] { a.AccountId, a.ContraAccountId })];

    private static Guid[] AccountsOf(MaterialAccounts a) =>
        [a.MaterialAccountId, a.DiscountAccountId, a.ExtraAccountId, a.VatAccountId, a.CostAccountId, a.StoreAccountId];

    private sealed record TypeNumbers(Guid TypeId, int From, int To);

    // ── عناصر الملف ──────────────────────────────────────────────────────────

    /// <summary>خيارات التصدير كما يكتبها الأصل بترتيبها. الأرقام فيه «إلى» ثم «من».</summary>
    private static XElement Settings(XmlExportRequest r, List<TypeNumbers> bills, List<TypeNumbers> vouchers, List<TypeNumbers> cheques)
    {
        static XElement? Ranges(string list, string item, List<TypeNumbers> types) =>
            types.Count == 0 ? null : new XElement(list, types.Select(t => new XElement(item, Of("Range", $"{t.TypeId} {t.To},{t.From}"))));
        static XElement[] Cards(CodeRange? range, string flag, string all, string from, string to) =>
            [Of(flag, range is null ? 0 : 1), Of(all, range is { From: null or "", To: null or "" } ? 1 : 0), Of(from, range?.From ?? ""), Of(to, range?.To ?? "")];
        return new("ExpSetting",
            Of("Counter", bills.Count), Of("StdCount", bills.Count), Of("OtherCnt", 0), Ranges("Bills", "Bill", bills), Of("PayCnt", vouchers.Count), Ranges("Pays", "Pay", vouchers),
            Of("ChkCnt", cheques.Count), Ranges("Notes", "Note", cheques), Of("Ignore", 0), Of("CrdtAsCash", r.CreditBillsAsCash ? 1 : 0), Of("ExportType", 1),
            Cards(r.Materials, "ExportMat", "ExportAllMats", "MatFrom", "MatTo"), Cards(r.Stores, "ExportStore", "ExportAllStores", "StoreFrom", "StoreTo"),
            Cards(r.Groups, "ExportGroup", "ExportAllGroup", "GroupFrom", "GroupTo"), Cards(r.Accounts, "ExportAcc", "ExportAllAcc", "AccpFrom", "AccTo"),
            Cards(r.CostCenters, "ExportCost", "ExportAllCosts", "CostFrom", "CostTo"),
            Of("StoreGuid", r.StoreId ?? Guid.Empty), Of("ExpEntry", r.ManualEntries ? 1 : 0), Of("ExpBll", bills.Count > 0 ? 1 : 0), Of("ExpPay", vouchers.Count > 0 ? 1 : 0),
            Of("ExpChk", cheques.Count > 0 ? 1 : 0), Of("ExpMBonus", 0), Of("ExpMatAcc", r.WithMaterialAccounts ? 1 : 0), Of("ExpCashBill", 0),
            Of("IsExpBillDate", r.From is null ? 0 : 1), Of("ExpStartBillDate", r.From ?? DateTime.Today), Of("ExpBillDate", r.To ?? DateTime.Today), Of("FilterStoreGuid", r.StoreId ?? Guid.Empty),
            Of("EntryFrom", r.EntryFrom ?? 0), Of("EntryTo", r.EntryTo ?? 0));
    }

    private static XElement CurrencyOf(Currency c) => new("cr", Of("CurGuid", c.Id), Of("CurCode", c.Code), Of("CurName", c.Name), Of("CurVal", c.Rate), Of("CurPartName", c.PartName),
        Of("CurPartPrecision", c.PartPrecision), Of("CurSecurity", c.Security), Of("CurDate", c.Date), Of("CurLatinName", c.LatinName), Of("CurLatinPartName", c.LatinPartName),
        Of("CurNumber", c.Number), Of("CurBranchMask", 0));

    private static XElement AccountOf(Account a) => new("A", Of("AccPtr", a.Id), Of("AccName", a.Name), Of("AccLatinName", a.LatinName), Of("AccCode", a.Code), Of("AccCDate", a.CreatedDate),
        Of("AccCheckDate", a.CheckDate), Of("AccParentGuid", a.ParentId), Of("AccFinalGuid", a.FinalAccountId), Of("AccAccNSons", a.ChildrenCount), Of("AccInitDebit", 0), Of("AccInitCredit", 0),
        Of("MaxDebit", a.BalanceLimit), Of("AccWarn", a.BalanceLimitSide), Of("Note", a.Notes), Of("AccCurVal", a.CurrencyRate), Of("AccCurGuid", a.CurrencyId), Of("AccSecurity", a.Security),
        Of("AccDebitOrCredit", a.DebitOrCredit), Of("AccType", a.Type), Of("AccState", a.State), Of("AccIsChangableRatio", a.IsChangeableRatio ? 1 : 0), Of("AccBranchGuid", a.BranchId),
        Of("AccNumber", a.Number), Of("AccBranchMask", 0));

    private static XElement CustomerOf(Customer c) => new("Cu", Of("cptr", c.Id), Of("CustName", c.CustomerName), Of("CustLatinName", c.LatinName), Of("CustPrefix", c.Prefix), Of("CustNation", c.Nationality),
        Of("phone1", c.Phone1), Of("phone2", c.Phone2), Of("Fax", c.Fax), Of("Telex", c.Telex), Of("Note", c.Notes), Of("AcGuid", c.AccountId), Of("CustCheckDate", c.CheckDate), Of("Security", c.Security),
        Of("CustType", c.Type), Of("DiscountRatio", c.DiscountRatio), Of("DefaultPrice", c.DefaultPrice), Of("CustState", c.State), Of("CustEmail", c.Email), Of("CustHomePage", c.HomePage),
        Of("CustSuffix", c.Suffix), Of("CustMobile", c.Mobile), Of("CustPager", c.Pager), Of("CustHoppies", c.Hobbies), Of("CustGender", c.Gender), Of("CustCertificate", c.Certificate),
        Of("CustDefaultAddressGuid", Guid.Empty), Of("TaxNumber", ""), Of("ExemptFromTax", 0), Of("NSMobile1", ""), Of("NSMobile2", ""), Of("NSEMail1", ""), Of("NSEMail2", ""),
        Of("CustPictureGuid", Guid.Empty),
        new XElement("CustAddresses", new XElement("CustAddress", Of("CountryGuid", Guid.Empty), Of("GlobalCountryGuid", Guid.Empty), Of("AreaGuid", Guid.Empty), Of("CityGuid", Guid.Empty),
            Of("SubdivisionGuid", Guid.Empty), Of("CountryName", c.Country), Of("CityName", c.City), Of("AreaName", c.Area), Of("SubdivisionName", ""), Of("AddressName", c.Address),
            Of("IsGlobalCountry", 0), Of("IsDefaultAddress", 0))));

    private static XElement GroupOf(MaterialGroup g) => new("G", Of("gPtr", g.Id), Of("GroupCode", g.Code), Of("GroupName", g.Name), Of("GroupLatinName", g.LatinName), Of("ParentGuid", g.ParentId),
        Of("GroupNotes", g.Notes), Of("GroupSecurity", g.Security), Of("GroupType", g.Type), Of("GroupVat", g.Vat), Of("GroupNumber", g.Number), Of("GroupBranchMask", 0));

    private static XElement StoreOf(Store s) => new("S", Of("sptr", s.Id), Of("StoreCode", s.Code), Of("StoreName", s.Name), Of("StoreLatinName", s.LatinName), Of("StoreParentGuid", s.ParentId),
        Of("StoreAcc", s.AccountId), Of("StoreAddress", s.Address), Of("StoreKeeper", s.Keeper), Of("StoreBranchMask", 0), Of("StoreSecurity", s.Security));

    private static XElement CenterOf(CostCenter c) => new("Q", Of("CostGuid", c.Id), Of("CostCode", c.Code), Of("CostName", c.Name), Of("CostLatinName", c.LatinName), Of("CostParentGuid", c.ParentId),
        Of("CostNote", c.Notes), Of("CostDebit", 0), Of("CostCredit", 0), Of("CostType", c.Type), Of("CostSecurity", c.Security), Of("CostRes1", 0), Of("CostRes2", 0), Of("CostBranchMask", 0),
        Of("CostIsChangeableRatio", c.IsChangeableRatio ? 1 : 0));

    /// <summary>الأصل لا يكتب الحقل الفارغ أو الصفر في بطاقة المادة.</summary>
    private static XElement? Set(string name, object value) => value is "" or 0m or 0 or 0d ? null : Of(name, value);

    private static XElement MaterialOf(Material m) => new("M", Of("mptr", m.Id), Of("MatCode", m.Code), Of("MatName", m.Name), Of("MatLatinName", m.LatinName), Set("MatBarCode", m.Barcode),
        Of("MatGroupGuid", m.GroupId), Set("MatSpec", m.Specification), Of("MatUnity", m.Unit1), Set("MatUnit2", m.Unit2), Set("MatUnit2Factor", m.Unit2Factor), Set("MatUnit3", m.Unit3),
        Set("MatUnit3Factor", m.Unit3Factor), Set("MatHigh", m.HighLimit), Set("MatLow", m.LowLimit), Set("MatOrder", m.OrderLimit),
        Set("Whole2", m.Whole), Set("half2", m.Half), Set("retail2", m.Retail), Set("Export2", m.Export), Set("Vendor2", m.Vendor), Set("EndUser2", m.EndUser),
        Set("Whole2Unit2", m.Whole2), Set("half2Unit2", m.Half2), Set("Retail2Unit2", m.Retail2), Set("Export2Unit2", m.Export2), Set("Vendor2Unit2", m.Vendor2), Set("EndUser2Unit2", m.EndUser2),
        Set("Whole2Unit3", m.Whole3), Set("half2Unit3", m.Half3), Set("Retail2Unit3", m.Retail3), Set("Export2Unit3", m.Export3), Set("Vendor2Unit3", m.Vendor3), Set("EndUser2Unit3", m.EndUser3),
        Of("MatPriceType", m.PriceBasis), Of("MatBonus", m.Bonus), Of("MatBonusOne", m.BonusOne), Of("MatCurrencyGuid", m.CurrencyId), Of("MatCurrencyVal", m.CurrencyRate), Of("MatType", m.Type),
        Of("MatSecurity", m.Security), Set("MatOrigin", m.Origin), Set("MatCompany", m.Company), Set("MatPos", m.Position), Set("MatDim", m.Dimensions), Of("MatFlag", 0),
        Of("MatExpireFlag", m.HasExpireDate), Of("MatProdFlag", m.HasProductionDate), Of("MatUnit2FactFlag", m.IsUnit2FactorVariable ? 1 : 0), Of("MatUnit3FactFlag", m.IsUnit3FactorVariable ? 1 : 0),
        Set("MatBarCode2", m.Barcode2), Set("MatBarCode3", m.Barcode3), Of("MatSNFlag", m.HasSerialNumbers), Of("MatForceInSN", m.ForceSerialOnInput), Of("MatForceOutSN", m.ForceSerialOnOutput),
        Set("MatVAT", m.Vat), Set("MatColor", m.Color), Set("MatProvenance", m.Provenance), Set("MatQuality", m.Quality), Set("MatModel", m.Model), Of("MatDefUnit", m.DefaultUnit),
        Of("MatBranchMask", 0), Of("MatAss", 0), Of("MatOldGUID", Guid.Empty), Of("MatNewGUID", Guid.Empty), Of("MatCalPriceFromDetail", m.CalculatePriceFromComponents ? 1 : 0),
        Of("MatForceInExpire", m.ForceExpireOnInput ? 1 : 0), Of("MatForceOutExpire", m.ForceExpireOnOutput ? 1 : 0), Of("MatCreateDate", m.CreateDate.ToString("yyyy-MM-dd")),
        Of("MatIsIntegerQuantity", m.IsIntegerQuantity ? 1 : 0), Of("MatClassFlag", 0), Of("MatForceInClass", 0), Of("MatForceOutClass", 0), Of("MatDisableLastPrice", m.DisableLastPrice ? 1 : 0),
        Of("MatLastPriceCurVal", 0), Of("MatPrevQty", 0), Of("MatFirstCostDate", "1980-01-01"), Of("MatHasSegments", 0), Of("MatParent", Guid.Empty), Of("MatIsCompositionUpdated", 0),
        Of("MatInheritsParentSpecs", 0), Of("MatCompositionName", ""), Of("MatCompositionLatinName", ""), Of("MovedComposite", 0));

    private static XElement MaterialAccountsOf(MaterialAccounts a) => new("Z", Of("MAMatAccType", a.Type), Of("MAObjGuid", a.ObjectId), Of("MABillTypeGuid", a.BillTypeId), Of("MAMatAccGuid", a.MaterialAccountId),
        Of("MADiscAccGuid", a.DiscountAccountId), Of("MAExtraAccGuid", a.ExtraAccountId), Of("MAVATAccGuid", a.VatAccountId), Of("MACostAccGuid", a.CostAccountId), Of("MAStoreAccGuid", a.StoreAccountId));

    private static XElement VoucherOf(PaymentVoucher v, JournalEntry entry) => new("P", Of("PayTypeGuid", v.TypeId), Of("PayNumber", v.Number), Of("PayGuid", v.Id), Of("PayBranchGuid", v.BranchId),
        Of("PayDate", v.Date), Of("EntryPostDate", entry.PostedDate), Of("PayNote", v.Notes), Of("PayCurrencyGuid", v.CurrencyId), Of("PayCurVal", v.CurrencyRate), Of("PayAccountGuid", v.AccountId),
        Of("PaySecurity", v.Security), Of("PaySkip", v.Skip), Of("ErParentType", JournalEntrySourceType.PaymentVoucher), LinesOf(entry), Of("E", $"E={entry.Number}"));

    private static XElement EntryOf(JournalEntry e) => new("W", Of("CEntryType", e.Type), Of("CEntryTypeGuid", e.JournalEntryTypeId), Of("CEntryGuid", e.Id), Of("CEntryDate", e.Date),
        Of("CEntryPostDate", e.PostedDate), Of("CEntryDebit", e.Debit), Of("CEntryCredit", e.Credit), Of("CEntryNote", e.Notes), Of("CEntryCurrencyGuid", e.CurrencyId), Of("CEntryCurrencyVal", e.CurrencyRate),
        Of("CEntryIsPosted", e.IsPosted ? 1 : 0), Of("CEntryState", e.State), Of("CEntrySecurity", e.Security), Of("CEntryBranch", e.BranchId), Of("CEntryNumber", e.Number), LinesOf(e));

    private static XElement LinesOf(JournalEntry e) => new("PayItems", e.Lines.OrderBy(l => l.Number).Select(l => new XElement("N", Of("EntryAccountGuid", l.AccountId), Of("EntryDate", l.Date),
        Of("EntryDebit", l.Debit), Of("EntryCredit", l.Credit), Of("EntryNote", l.Notes), Of("EntryCurrencyGuid", l.CurrencyId), Of("EntryCurrencyVal", l.CurrencyRate), Of("EntryCostGuid", l.CostCenterId),
        Of("EntryClass", l.Class), Of("EntryNumber", l.Number), Of("EntryCustomerGuid", Guid.Empty), Of("EntryType", 0))));

    private static XElement BillOf(Bill b, bool asCash, Dictionary<Guid, Material> cards, IEnumerable<Cheque> checks, Dictionary<Guid, List<string>> serialsOf)
    {
        static XElement IfAny(string name, Guid id) => Of(name, id == Guid.Empty ? null : id);
        var checkList = checks.ToList();
        return new XElement("Bill",
            new XElement("B", Of("BillTypeGuid", b.BillTypeId), Of("BillGuid", b.Id), IfAny("BillBranch", b.BranchId),
                Of("BillPayType", asCash && b.PaymentMethod == PaymentMethod.Credit ? PaymentMethod.Cash : b.PaymentMethod), IfAny("BillCheckTypeGuid", b.ChequeTypeId), Of("BillNumber", b.Number),
                Of("BillCustPtr", b.CustomerId), Of("BillCustName", b.CustomerName), Of("BillCurrencyGuid", b.CurrencyId), Of("BillCurrencyVal", b.CurrencyRate), Of("BillDate", b.Date),
                Of("BillStoreGuid", b.StoreId), Of("Note", b.Notes), Of("BillCustAcc", b.CustomerAccountId), IfAny("BillMatAccGuid", b.MaterialAccountId), Of("BillVendor", Guid.Empty),
                Of("BillSalesMan", Guid.Empty), Of("BillCostGuid", b.CostCenterId), Of("BillFirstPay", b.FirstPayment), Of("BillFPayAccGuid", b.FirstPaymentAccountId), Of("BillSecurity", b.Security),
                Of("BillTransferGuid", Guid.Empty), Of("BillFld1", b.TextField1), Of("BillFld2", b.TextField2), Of("BillFld3", b.TextField3), Of("BillFld4", b.TextField4),
                IfAny("ItemsDiscAcc", b.ItemsDiscountAccountId), IfAny("ItemsExtraAccGUID", b.ItemsExtraAccountId), IfAny("CostAccGUID", b.CostAccountId), IfAny("StockAccGUID", b.StockAccountId),
                IfAny("BonusAccGUID", b.BonusAccountId), IfAny("BonusContraAccGUID", b.BonusContraAccountId), IfAny("VATAccGUID", b.VatAccountId), Of("DIscCard", ""), Of("BillAddressGUID", Guid.Empty)),
            b.Adjustments.Count == 0 ? new XElement("Disc") : new XElement("Disc", b.Adjustments.OrderBy(a => a.Number).Select(a => new XElement("L", Of("DiscAcc", a.AccountId), Of("DiscExtra", a.Extra),
                Of("BDiscDisc", a.Discount), Of("DiscCurVal", a.CurrencyRate), Of("BDiscCurrencyGuid", a.CurrencyId), Of("Note", a.Notes), Of("DiscClassPtr", a.ClassName), Of("BDiscCostGuid", a.CostCenterId),
                Of("BDiscContraAccGuid", a.ContraAccountId)))),
            checkList.Count == 0 ? null : new XElement("Checks", checkList.Select(c => new XElement("BillCheck", ChequeOf(c)))),
            new XElement("Items", b.Items.OrderBy(i => i.Number).Select(i =>
            {
                var gross = GrossOf(i, cards[i.MaterialId]);
                return new XElement("I", Of("MatPtr", i.MaterialId), Of("QtyBonus", i.Quantity, i.BonusQuantity), Of("Unit", i.Unit),
                    // الحسم والإضافة نسبتان من إجمالي القلم
                    Of("PriceDescExtra", i.Price, gross == 0 ? 0 : i.Discount / gross * 100, gross == 0 ? 0 : i.Extra / gross * 100), Of("StorePtr", b.StoreOf(i)), Of("Note", i.Notes),
                    Of("BonusDisc", i.BonusDiscount), Of("UlQty", i.Quantity2, i.Quantity3), IfAny("CostPtr", i.CostCenterId), Of("ClassPtr", i.ClassName), Of("ClassPrice", 0),
                    Of("ExpireProdDate", FormattableString.Invariant($"{i.ExpireDate:d-M-yyyy},{i.ProductionDate:d-M-yyyy}")), Of("LengthWidthHeight", i.Length, i.Width, i.Height, i.Count), Of("Guid", i.Id),
                    Of("VatRatio", i.VatRatio), Of("SoGuid", ""), Of("SoType", 0),
                    serialsOf.TryGetValue(i.Id, out var numbers) ? new XElement("SerialNumbers", numbers.Select(n => new XElement("R", Of("Sn", n)))) : null);
            })));
    }

    /// <summary>إجمالي القلم بالعملة الأساسية: السعر لوحدته، والكمية بالوحدة الأولى.</summary>
    internal static decimal GrossOf(BillItem item, Material card) => item.QuantityInUnit(card) * item.Price;

    private static XElement ChequeOf(Cheque c) => new("H", Of("CheckTypeGuid", c.ChequeTypeId), Of("CheckNumber", c.Number), Of("CheckNum", c.ChequeNumber), Of("CheckParentGuid", c.ParentId), Of("CheckGuid", c.Id),
        Of("CheckBrGuid", c.BranchId), Of("CheckDir", c.Direction), Of("AccPtr", c.AccountId), Of("CheckDate", c.Date), Of("CheckDueDate", c.DueDate), Of("CheckColDate", c.CollectionDate),
        // الرقم مكرر في الأصل، وهو يقرأ هذه العناصر بترتيبها: حذف الثاني يجعل التاريخ رقماً
        Of("CheckNum", c.ChequeNumber), Of("CheckBankGuid", Guid.Empty), Of("CheckNote", c.Notes), Of("CheckVal", c.Value), Of("CheckCurGuid", c.CurrencyId), Of("CheckCurVal", c.CurrencyRate), Of("CheckSec", c.Security),
        Of("CheckPrevNum", 0), Of("CheckOrgName", c.IssuerName), Of("CheckIntNum", c.InternalNumber), Of("CheckIntFile", c.InternalFile), Of("CheckExtFile", c.ExternalFile), Of("CheckFileDate", c.FileDate),
        Of("CheckCost1Guid", c.CostCenter1Id), Of("CheckCost2Guid", c.CostCenter2Id), Of("CheckAccount2Guid", c.Account2Id), Of("CheckState", c.State), Of("CheckCustomerGuid", Guid.Empty));
}
