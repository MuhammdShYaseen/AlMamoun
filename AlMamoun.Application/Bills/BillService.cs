using AlMamoun.Application.Cheques;
using AlMamoun.Application.Closing;
using AlMamoun.Application.Currencies;
using AlMamoun.Application.Customers;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Application.Materials;
using AlMamoun.Application.Payments;
using AlMamoun.Application.Offers;
using AlMamoun.Application.Orders;
using AlMamoun.Application.Security;
using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Billing.Discounts;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.FixedAssets.Assets;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.PackingLists;
using AlMamoun.Domain.Inventory.Stores;
using System.Linq.Expressions;
using AlMamoun.Domain.Accounting.Accounts;

namespace AlMamoun.Application.Bills;

/// <summary>
/// الفواتير. الحفظ عملية واحدة حسب خيارات النمط: حفظ الفاتورة، وترحيلها إلى المستودعات، وتوليد قيدها، وترحيله.
/// إذا فشلت أي خطوة لا يُحفظ شيء.
/// </summary>
public sealed class BillService(
    IRepository<Account> accounts,
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<BillTypeSalesTax> salesTaxes,
    IRepository<BillRelation> relations,
    IRepository<StoreTransfer> transfers,
    IRepository<BillSource> origins,
    IRepository<MaterialRecost> recosts,
    IRepository<AssemblyBill> assemblies,
    IRepository<BillCopy> copies,
    IRepository<BillCollection> collections,
    IRepository<PackingList> packingLists,
    IRepository<Customer> customers,
    IRepository<MaterialAccounts> materialAccounts,
    IRepository<Asset> assets,
    IRepository<Store> stores,
    IRepository<JournalEntrySource> sources,
    BillStock stock,
    MaterialParts parts,
    BillOffers offers,
    BillLoyalty loyalty,
    BillLetterCosts letterCosts,
    DebtLinks debtLinks,
    BillTerms billTerms,
    ChequeService cheques,
    OrderBills orderBills,
    Ledger ledger,
    DocumentDistributions distributions,
    CustomFieldEditor customFields,
    ConditionFilter conditions,
    CurrencyService currencies,
    MainCards mainCards,
    BranchAccess branches,
    DocumentLock documentLock,
    DocumentAccess access,
    SellerAccess seller,
    OperationLog log,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IBillService
{
    private static readonly DistributionField[] DistributionFields =
        [DistributionField.BillMaterialAccount, DistributionField.BillCostCenter, DistributionField.BillAdjustmentAccount];

    // ── القراءة ──────────────────────────────────────────────────────────────

    public async Task<BillResponse> GetAsync(Guid id, CancellationToken ct = default)
    {
        var b = await bills.GetRequiredAsync(id, ct);
        var type = await types.GetRequiredAsync(b.BillTypeId, ct);
        await access.EnsureAsync(type, DocumentAccess.BrowseOf(b), b, ct);
        var materials = await stock.LoadMaterialsAsync(b, ct);
        var serials = await stock.GetSerialsAsync(id, ct);
        var contracts = await offers.GetContractsAsync(b.Items.Select(i => i.Id), ct);
        var costs = BillLetterCosts.SharesOf(await letterCosts.LoadAsync(id, ct), b, m => materials[m], strict: false);
        var hasEntry = await sources.Query().AnyAsync(s => s.SourceId == id, ct);

        var response = new BillResponse(b.Id, b.Number, b.Date, type.Id, LocalName.Of(type.Name, type.LatinName), b.CustomerId, b.CustomerName,
            b.CustomerAccountId, b.PaymentMethod, b.StoreId, b.CurrencyId, b.CurrencyRate, b.Total, b.TotalDiscount, b.TotalExtra,
            b.Vat, b.NetTotal, b.FirstPayment, b.Profits, b.IsPosted, hasEntry, b.Notes,
            [.. b.Items.OrderBy(i => i.Number).Select(i =>
            {
                var m = materials[i.MaterialId];
                var contract = contracts.GetValueOrDefault(i.Id);
                return new BillItemResponse(i.Number, m.Id, m.Code, LocalName.Of(m.Name, m.LatinName), i.Unit, i.QuantityInUnit(m),
                    i.BonusInUnit(m), i.Price, i.Discount, Bill.ExtraWithoutCosts(i, costs.GetValueOrDefault(i.Id)), i.VatRatio, i.Vat, i.Profits, b.StoreOf(i),
                    i.ExpireDate == Entity.NoDate ? null : i.ExpireDate,
                    [.. serials.Where(s => s.Movements.Any(x => x.BillItemId == i.Id)).Select(s => s.Value)], i.Notes, i.ClassName,
                    i.SpecialOfferId == Guid.Empty ? null : i.SpecialOfferId, i.SpecialOfferGroup, contract?.ContractItemId, contract?.Discount ?? 0,
                    costs.GetValueOrDefault(i.Id));
            })],
            [.. b.Adjustments.OrderBy(a => a.Number).Select(a =>
                new BillAdjustmentResponse(a.AccountId, a.Discount, a.Extra, a.ContraAccountId, a.Notes))],
            await distributions.GetAsync(id, DistributionFields, ct), b.BranchId,
            await customFields.GetAsync(CustomFieldTarget.Bill, id, ct, type.Id),
            (await billTerms.FindAsync(PaymentTermOwner.Bill, id, ct))?.DueDate, b.VendorNumber, b.SalesmanNumber, b.Security);
        return await access.CanAsync(type, PermissionOperation.ReadPrice, b.Security, ct) ? response : WithoutPrices(response);
    }

    /// <summary>كما تظهر لمن لا يرى أسعار هذا النمط. المصدر: prcCheckSecurity_readPriceSec.</summary>
    private static BillResponse WithoutPrices(BillResponse b) => b with
    {
        Total = 0, TotalDiscount = 0, TotalExtra = 0, Vat = 0, NetTotal = 0, FirstPayment = 0, Profits = 0,
        Items = [.. b.Items.Select(i => i with
        {
            Price = 0, Discount = 0, Extra = 0, Vat = 0, Profits = 0, ContractDiscount = 0, LetterOfCreditCosts = 0
        })],
        Adjustments = [.. b.Adjustments.Select(a => a with { Discount = 0, Extra = 0 })]
    };

    /// <summary>يصفّر مبالغ ما لا يرى المستخدم أسعاره.</summary>
    internal async Task<List<BillSummary>> HidePricesAsync(IReadOnlyList<BillSummary> rows, CancellationToken ct)
    {
        var hidden = await access.WithoutPricesAsync(rows.Select(r => r.Id), ct);
        return [.. rows.Select(r => hidden.Contains(r.Id) ? r with { Total = 0, TotalDiscount = 0, TotalExtra = 0, Vat = 0 } : r)];
    }

    // المصدر: GetBillList و prcFindBills و repRelatedBills
    public async Task<PagedResult<BillSummary>> GetListAsync(
        Guid? billTypeId = null, Guid? customerId = null, DateTime? from = null, DateTime? to = null, bool? isPosted = null,
        Guid? branchId = null, int? number = null, string? notes = null, Guid? conditionId = null, bool? isRelated = null, int page = 1,
        int pageSize = 100, CancellationToken ct = default)
    {
        var links = relations.Query();
        var orderTypes = types.Query().Where(t => t.Group == BillTypeGroup.SalesOrder || t.Group == BillTypeGroup.PurchaseOrder);
        var query = bills.Query().AsNoTracking().IgnoreAutoIncludes()
            .Where(b => billTypeId == null ? !orderTypes.Any(t => t.Id == b.BillTypeId) : b.BillTypeId == billTypeId)
            .Where(b => customerId == null || b.CustomerId == customerId)
            .Where(b => (from == null || b.Date >= from) && (to == null || b.Date <= to))
            .Where(b => isPosted == null || b.IsPosted == isPosted)
            .Where(b => branchId == null || b.BranchId == branchId)
            .Where(b => number == null || b.Number == number)
            .Where(b => notes == null || b.Notes.Contains(notes))
            .Where(b => isRelated == null || links.Any(l => l.BillId == b.Id || l.RelatedBillId == b.Id) == isRelated);
        query = await access.VisibleAsync(await conditions.ApplyAsync(query, conditionId, ct), ct);
        var found = await query.OrderByDescending(b => b.Date).ThenByDescending(b => b.Number).Select(ToSummary).ToPagedAsync(page, pageSize, ct);
        return found with { Items = await HidePricesAsync(found.Items, ct) };
    }

    internal static readonly Expression<Func<Bill, BillSummary>> ToSummary = b => new BillSummary(b.Id, b.Number, b.Date, b.BillTypeId,
        b.CustomerId, b.CustomerName, b.PaymentMethod, b.Total, b.TotalDiscount, b.TotalExtra, b.Vat, b.IsPosted, b.BranchId);

    // ── الفواتير المرتبطة ────────────────────────────────────────────────────

    // المصدر: prcGetRelatedBills و fnGetRelatedBills
    public async Task<IReadOnlyList<BillSummary>> GetRelatedAsync(Guid id, CancellationToken ct = default)
    {
        await EnsureAsync(await bills.GetRequiredAsync(id, ct), DocumentAccess.BrowseOf, ct);
        var ids = LinksOf(id).Select(r => r.BillId == id ? r.RelatedBillId : r.BillId);
        var related = await access.VisibleAsync(bills.Query().AsNoTracking().IgnoreAutoIncludes().Where(b => ids.Contains(b.Id)), ct);
        return await HidePricesAsync(await related.OrderBy(b => b.Date).ThenBy(b => b.Number).Select(ToSummary).ToListAsync(ct), ct);
    }

    public Task RelateAsync(Guid id, Guid relatedId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await EnsureAsync((await bills.LoadRequiredAsync([id, relatedId], ct))[id], DocumentAccess.ModifyOf, ct);
            var exists = await LinksOf(id).AnyAsync(r => r.BillId == relatedId || r.RelatedBillId == relatedId, ct);
            await relations.AddAsync(new BillRelation(id, relatedId, (_, _) => exists), ct);
            return true;
        }, ct);

    public Task UnrelateAsync(Guid id, Guid relatedId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await EnsureAsync(await bills.GetRequiredAsync(id, ct), DocumentAccess.ModifyOf, ct);
            var link = await LinksOf(id).FirstOrDefaultAsync(r => r.BillId == relatedId || r.RelatedBillId == relatedId, ct);
            relations.Remove(link ?? throw RepositoryExtensions.NotFound<BillRelation>());
            return true;
        }, ct);

    private IQueryable<BillRelation> LinksOf(Guid id) => relations.Query().Where(r => r.BillId == id || r.RelatedBillId == id);

    // ── الحفظ والحذف ─────────────────────────────────────────────────────────

    public Task<SaveResult> CreateAsync(BillRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await types.GetRequiredAsync(request.BillTypeId, ct);
            EnsureOrdinary(type);
            var bill = await AddAsync(type, request, null, ct, prices: (await RulesForNewAsync(type, request.Security, ct)).Prices);
            return new SaveResult(bill.Id, bill.Number, await CompleteAsync(bill, type, ct));
        }, ct);

    public Task<SaveResult> UpdateAsync(Guid id, BillRequest request, CancellationToken ct = default) =>
        ChangeAsync(id, async (bill, type) =>
        {
            EnsureOrdinary(type);
            var rules = await RulesForChangeAsync(bill, type, request.Security, ct);
            var branchId = await branches.ResolveAsync(request.BranchId, bill.BranchId, ct);
            // لكل فرع أرقامه
            int? newNumber = branchId == bill.BranchId ? null : await NextNumberAsync(type.Id, branchId, ct);
            var state = await ClearAsync(bill, type, ct);
            await RefillAsync(bill, type, rules.Keep(request), branchId, newNumber, ct, rules.Prices);
            return await RestoreAsync(bill, type, newNumber is null ? state : state with { EntryNumber = null }, ct);
        }, ct);

    // المصدر: prcBill_delete و trg_bu000_delete
    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        ChangeAsync(id, async (bill, type) =>
        {
            await RemoveAsync(bill, type, isGeneratedFromAssembly: false, ct);
            return [];
        }, ct);

    // ── الترحيل والقيد ───────────────────────────────────────────────────────

    public Task<SaveResult> PostAsync(Guid id, CancellationToken ct = default) =>
        ChangeAsync(id, (bill, type) => PostAsync(bill, type, ct), ct);

    public Task<SaveResult> UnpostAsync(Guid id, CancellationToken ct = default) =>
        ChangeAsync(id, (bill, type) => UnpostAsync(bill, type, ct), ct);

    public Task<SaveResult> GenerateEntryAsync(Guid id, CancellationToken ct = default) =>
        ChangeAsync(id, (bill, type) => ReplaceEntryAsync(bill, type, ct), ct);

    public Task DeleteEntryAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await EnsureStandaloneAsync(id, ct);
            var bill = await bills.GetRequiredAsync(id, ct);
            await EnsureAsync(bill, _ => PermissionOperation.GenerateEntry, ct);
            await log.RecordAsync(bill, UserLogEvent.Modify, ct);
            await documentLock.EnsureOpenAsync(bill.Date, await types.GetRequiredAsync(bill.BillTypeId, ct), ct);
            return await ledger.DeleteByDocumentAsync(id, ct) is not null;
        }, ct);

    /// <summary>يعمل على فاتورة مرحّلة، وعلى فاتورة من مناقلة أو تجميع أيضاً، لأن الكميات والمبالغ لا تتغير.</summary>
    public Task UpdateNotesAsync(Guid id, BillNotesRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var bill = await bills.GetRequiredAsync(id, ct);
            await EnsureAsync(bill, DocumentAccess.ModifyOf, ct);
            await log.RecordAsync(bill, UserLogEvent.Modify, ct);
            bill.ChangeNotes(request.Notes, request.Items.DistinctBy(i => i.Number).ToDictionary(i => i.Number, i => i.Notes));
            return true;
        }, ct);

    // المصدر: prcBillsSetSecurity
    public Task<int> SetSecurityAsync(DocumentSecurityRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await types.GetRequiredAsync(request.TypeId, ct);
            var (first, next, typeId, security) = (request.From.Date, request.To.Date.AddDays(1), request.TypeId, request.Security);
            await access.EnsureAsync(type, PermissionOperation.Modify, security, ct);
            // ما سريته أعلى من درجته لا يراه، فلا يغيّره
            var visible = await access.VisibleAsync(bills.Query().Where(b => b.BillTypeId == typeId && b.Date >= first && b.Date < next), ct);
            var changed = await visible.Where(b => b.Security != security).ToListAsync(ct);
            changed.ForEach(b => b.ChangeSecurity(security));
            foreach (var bill in changed)
                await log.RecordAsync(bill, UserLogEvent.Modify, ct);
            await unitOfWork.SaveChangesAsync(ct);
            if (request.IncludesEntries)
                await ledger.SetSecurityAsync(visible.Where(b => b.Security == security).Select(b => b.Id), security, ct);
            return changed.Count;
        }, ct);

    private async Task EnsureAsync(Bill bill, Func<Bill, PermissionOperation> operation, CancellationToken ct) =>
        await access.EnsureAsync(await types.GetRequiredAsync(bill.BillTypeId, ct), operation(bill), bill, ct);

    private Task<SaveResult> ChangeAsync(
        Guid id, Func<Bill, BillType, Task<IReadOnlyList<DomainWarning>>> change, CancellationToken ct) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await EnsureStandaloneAsync(id, ct);
            var bill = await bills.GetRequiredAsync(id, ct);
            var type = await types.GetRequiredAsync(bill.BillTypeId, ct);
            if (type.IsOrder)
                EnsureOrdinary(type);
            var warnings = await change(bill, type);
            return new SaveResult(bill.Id, bill.Number, warnings);
        }, ct);

    /// <summary>نمط تُحفظ فواتيره وحدها: ليس نمط طلبيات ولا مناقلة ولا تجميع.</summary>
    internal static void EnsureOrdinary(BillType type)
    {
        if (type.IsPaired || type.IsOrder)
            throw new DomainException("BillGroup", Messages.BillGroupNotSupported, type.Name);
    }

    /// <summary>فواتير المناقلة أو بطاقة التكليف أو فاتورة التجميع تتغير معاً، ومنها فقط.</summary>
    internal async Task EnsureStandaloneAsync(Guid billId, CancellationToken ct)
    {
        if (await transfers.Query().AnyAsync(t => t.OutBillId == billId || t.InBillId == billId, ct))
            throw new DomainException("TransferBill", Messages.BillBelongsToTransfer);
        await EnsureNotGeneratedAsync(billId, ct);
    }

    /// <summary>فواتير بطاقة التكليف والتجميع كلفتها محسوبة من بطاقتها، فلا تتغير وحدها.</summary>
    internal async Task EnsureNotGeneratedAsync(Guid billId, CancellationToken ct)
    {
        if (await recosts.Query().AnyAsync(r => r.OutBillId == billId || r.InBillId == billId, ct))
            throw new DomainException("RecostBill", Messages.BillBelongsToRecost);
        if (await assemblies.Query().AnyAsync(a => a.OutBillId == billId || a.InBillId == billId || a.FinalBillId == billId || a.VirtualFinalBillId == billId, ct))
            throw new DomainException("AssemblyBill", Messages.BillBelongsToAssembly);
    }

    // ── خطوات الحفظ ──────────────────────────────────────────────────────────
    // تستعملها كل خدمة تولّد فواتير. لا تفتح transaction بنفسها، بل تعمل داخل IUnitOfWork.ExecuteAsync

    /// <summary>ما كان للفاتورة قبل تعديلها، ليُعاد بعده.</summary>
    internal sealed record BillState(bool IsPosted, bool HadEntry, int? EntryNumber);

    internal Task<int> NextNumberAsync(Guid typeId, Guid branchId, CancellationToken ct) =>
        bills.Query().Where(b => b.BillTypeId == typeId && (branchId == Guid.Empty || b.BranchId == branchId)).NextNumberAsync(b => b.Number, ct);

    /// <summary>يحفظ فاتورة جديدة دون ترحيل ولا قيد.</summary>
    /// <param name="number">null يعطيها الرقم التالي.</param>
    /// <param name="priceSource">مصدر سعر القلم الذي لم يُرسل سعره. إذا مُرّر فالقلم الذي لا سعر له يأخذ الكلفة.</param>
    /// <param name="isOrder">الطلبيات تُضاف من OrderService وحدها.</param>
    /// <param name="prices">لمن لا يحق له تغيير السعر.</param>
    internal async Task<Bill> AddAsync(
        BillType type, BillRequest request, int? number, CancellationToken ct, EntryPriceSource? priceSource = null, bool isOrder = false,
        PriceGuard? prices = null, Guid? id = null)
    {
        if (type.IsOrder != isOrder)
            throw new DomainException("BillGroup", Messages.BillGroupNotSupported, type.Name);
        await access.EnsureAsync(type, PermissionOperation.Enter, request.Security ?? 1, ct);
        await documentLock.EnsureOpenAsync(request.Date, type, ct);
        var branchId = await branches.ResolveAsync(request.BranchId, type.DefaultBranchId, ct);
        var bill = new Bill(type.Id, request.Date);
        bill.KeepImportedId(id);
        bill.Update(security: 1, userId: currentUser.UserId, branchId: branchId, number: number ?? await NextNumberAsync(type.Id, branchId, ct));
        await FillAsync(bill, type, request, ct, priceSource, prices);
        await bills.AddAsync(bill, ct);
        await log.RecordAsync(bill, UserLogEvent.Add, ct);
        await billTerms.FollowAsync(bill, type, request.DueDate, ct);
        await customFields.SaveAsync(CustomFieldTarget.Bill, bill.Id, request.CustomFields, isNew: true, ct, type.Id);
        // حفظ ضمن الـ transaction نفسها، لأن الترحيل يقرأ الأرقام التسلسلية من القاعدة
        await unitOfWork.SaveChangesAsync(ct);
        return bill;
    }

    /// <summary>ترحيل الفاتورة الجديدة وتوليد قيدها حسب خيارات النمط.</summary>
    /// <param name="post">false يتركها دون ترحيل مهما كان النمط. ومثله entry للقيد.</param>
    internal async Task<IReadOnlyList<DomainWarning>> CompleteAsync(Bill bill, BillType type, CancellationToken ct, bool post = true, bool entry = true)
    {
        var warnings = new List<DomainWarning>();
        if (post && type is { AutoPost: true, NoPost: false })
            warnings.AddRange(await stock.PostAsync(bill, type, ct));
        if (entry && type is { AutoEntry: true, NoEntry: false })
            warnings.AddRange(await GenerateEntryAsync(bill, type, null, ct));
        return warnings;
    }

    /// <summary>يفك الترحيل ويحذف القيد والأقلام، تمهيداً لكتابتها من جديد.</summary>
    internal async Task<BillState> ClearAsync(Bill bill, BillType type, CancellationToken ct)
    {
        await access.EnsureAsync(type, DocumentAccess.ModifyOf(bill), bill, ct);
        await documentLock.EnsureOpenAsync(bill.Date, type, ct);
        await log.RecordAsync(bill, UserLogEvent.Modify, ct);
        var wasPosted = bill.IsPosted;
        if (wasPosted)
            await stock.UnpostAsync(bill, type, ct);
        var entryNumber = await ledger.DeleteByDocumentAsync(bill.Id, ct);

        await stock.RemoveSerialsAsync(bill.Id, ct);
        await offers.RemoveContractsAsync(bill.Items.Select(i => i.Id), ct);
        foreach (var item in bill.Items.ToList())
            bill.RemoveItem(item.Id);
        foreach (var adjustment in bill.Adjustments.ToList())
            bill.RemoveAdjustment(adjustment.Id);
        return new BillState(wasPosted, entryNumber is not null, entryNumber);
    }

    internal async Task RefillAsync(
        Bill bill, BillType type, BillRequest request, Guid branchId, int? newNumber, CancellationToken ct, PriceGuard? prices = null)
    {
        await documentLock.EnsureOpenAsync(request.Date, type, ct);
        await customFields.SaveAsync(CustomFieldTarget.Bill, bill.Id, request.CustomFields, isNew: false, ct, type.Id);
        bill.ChangeDate(request.Date);
        bill.Update(branchId: branchId, number: newNumber);
        // الحفظان ضمن الـ transaction نفسها: يجب أن تختفي النسخة القديمة من القاعدة قبل أن يقرأ الترحيل الأرصدة منها
        await unitOfWork.SaveChangesAsync(ct);
        await FillAsync(bill, type, request, ct, prices: prices);
        await orderBills.EnsureQuantitiesAsync(bill, ct);
        await loyalty.FollowAsync(bill, type, ct);
        await billTerms.FollowAsync(bill, type, request.DueDate, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    /// <summary>يعيد الترحيل والقيد إلى ما كانا عليه قبل التعديل.</summary>
    internal async Task<IReadOnlyList<DomainWarning>> RestoreAsync(Bill bill, BillType type, BillState state, CancellationToken ct)
    {
        var warnings = new List<DomainWarning>();
        if (state.IsPosted)
            warnings.AddRange(await stock.PostAsync(bill, type, ct));
        if (state.HadEntry)
            warnings.AddRange(await GenerateEntryAsync(bill, type, state.EntryNumber, ct));
        return warnings;
    }

    internal async Task RemoveAsync(Bill bill, BillType type, bool isGeneratedFromAssembly, CancellationToken ct)
    {
        await access.EnsureAsync(type, DocumentAccess.DeleteOf(bill), bill, ct);
        await log.RecordAsync(bill, UserLogEvent.Delete, ct);
        await documentLock.EnsureOpenAsync(bill.Date, type, ct);
        if (bill.IsPosted)
            await stock.UnpostAsync(bill, type, ct);
        bill.EnsureCanDelete(await letterCosts.IsLinkedAsync(bill.Id, ct), isGeneratedFromAssembly);

        var id = bill.Id;
        await ledger.DeleteByDocumentAsync(id, ct);
        await stock.RemoveSerialsAsync(id, ct);
        await offers.RemoveContractsAsync(bill.Items.Select(i => i.Id), ct);
        await distributions.DeleteAsync(id, ct);
        await loyalty.RemoveByBillAsync(id, ct);
        await letterCosts.RemoveAsync(id, ct);
        await debtLinks.RemoveByBillAsync(id, ct);
        await billTerms.RemoveAsync(PaymentTermOwner.Bill, id, ct);
        await cheques.RemoveByBillAsync(id, bill.Number, ct);
        await orderBills.RemoveByBillAsync(bill, ct);
        origins.RemoveRange(await origins.Query().Where(o => o.BillId == id).ToListAsync(ct));
        relations.RemoveRange(await relations.Query().Where(r => r.BillId == id || r.RelatedBillId == id).ToListAsync(ct));
        copies.RemoveRange(await copies.Query().Where(c => c.SourceBillId == id || c.NewBillId == id).ToListAsync(ct));
        collections.RemoveRange(await collections.Query().Where(c => c.SourceBillId == id || c.NewBillId == id).ToListAsync(ct));
        foreach (var list in await packingLists.Query().Where(l => l.BillId == id).ToListAsync(ct))
            list.Update(billId: Guid.Empty);
        await customFields.DeleteAsync(CustomFieldTarget.Bill, id, ct);
        bills.Remove(bill);
    }

    /// <summary>يحذف بعض أقلام الفاتورة، ويعيد ترحيلها وقيدها كما كانا.</summary>
    internal async Task<IReadOnlyList<DomainWarning>> RemoveItemsAsync(Bill bill, BillType type, IReadOnlySet<Guid> itemIds, CancellationToken ct)
    {
        // الكلف موزّعة على أقلام الفاتورة كلها، فلا يخرج بعضها قبل فك الربط
        if (await letterCosts.IsLinkedAsync(bill.Id, ct))
            throw new DomainException("LetterOfCreditBill", Messages.BillLinkedToLetterOfCredit, bill.Number);
        if (await orderBills.IsLinkedAsync(bill.Id, ct))
            throw new DomainException("OrderBill", Messages.OrderBillPart, bill.Number);
        return await ReworkAsync(bill, type, async _ =>
        {
            await stock.RemoveSerialsAsync(bill.Id, ct, itemIds);
            await offers.RemoveContractsAsync(itemIds, ct);
            foreach (var itemId in itemIds)
                bill.RemoveItem(itemId);
        }, ct);
    }

    /// <summary>يصحح سعر عملة الفاتورة، ويعيد ترحيلها وقيدها كما كانا.</summary>
    internal Task<SaveResult> ChangeRateAsync(Guid id, decimal rate, CancellationToken ct) =>
        ChangeAsync(id, async (bill, type) =>
        {
            // إضافات الأقلام فيها حصص من كلف الاعتماد، ولها أسعارها
            if (await letterCosts.IsLinkedAsync(bill.Id, ct))
                throw new DomainException("LetterOfCreditBill", Messages.BillLinkedToLetterOfCredit, bill.Number);
            return await ReworkAsync(bill, type, _ =>
            {
                bill.ChangeRate(rate);
                return Task.CompletedTask;
            }, ct);
        }, ct);

    /// <summary>يفك ترحيل الفاتورة وقيدها، ويغيّر أقلامها، ثم يعيدهما كما كانا.</summary>
    internal async Task<IReadOnlyList<DomainWarning>> ReworkAsync(
        Bill bill, BillType type, Func<Func<Guid, Material>, Task> change, CancellationToken ct)
    {
        await access.EnsureAsync(type, DocumentAccess.ModifyOf(bill), bill, ct);
        await documentLock.EnsureOpenAsync(bill.Date, type, ct);
        await log.RecordAsync(bill, UserLogEvent.Modify, ct);
        var materials = await stock.LoadMaterialsAsync(bill, ct);
        var wasPosted = bill.IsPosted;
        if (wasPosted)
            await stock.UnpostAsync(bill, type, ct);
        var entryNumber = await ledger.DeleteByDocumentAsync(bill.Id, ct);
        await change(id => materials[id]);
        bill.CalculateVat(type, id => materials[id]);
        await loyalty.FollowAsync(bill, type, ct);
        await billTerms.FollowAsync(bill, type, null, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return await RestoreAsync(bill, type, new BillState(wasPosted, entryNumber is not null, entryNumber), ct);
    }

    /// <summary>يحفظ أثر كل فاتورة قبل التي بعدها. انظر InOrderAsync.</summary>
    internal async Task<IReadOnlyList<DomainWarning>> InOrderAsync(
        IEnumerable<Func<Task<IReadOnlyList<DomainWarning>>>> steps, CancellationToken ct)
    {
        var warnings = new List<DomainWarning>();
        foreach (var step in steps)
        {
            warnings.AddRange(await step());
            await unitOfWork.SaveChangesAsync(ct);
        }
        return warnings;
    }

    /// <summary>يحفظ أثر الفاتورة الأولى قبل الثانية ضمن الـ transaction نفسها، لأن رقم القيد التالي يُقرأ من القاعدة.</summary>
    internal async Task<IReadOnlyList<DomainWarning>> InOrderAsync(
        Func<Task<IReadOnlyList<DomainWarning>>> first, Func<Task<IReadOnlyList<DomainWarning>>> second, CancellationToken ct)
    {
        var warnings = await first();
        await unitOfWork.SaveChangesAsync(ct);
        return [.. warnings, .. await second()];
    }

    internal async Task<IReadOnlyList<DomainWarning>> PostAsync(Bill bill, BillType type, CancellationToken ct)
    {
        if (type.NoPost)
            throw new DomainException("NoPost", Messages.BillTypeNoPost, type.Name);
        await access.EnsureAsync(type, PermissionOperation.Post, bill, ct);
        await log.RecordAsync(bill, UserLogEvent.Modify, ct, OperationLog.PostingNote(true));
        return [.. await stock.PostAsync(bill, type, ct), .. await RegenerateEntryAsync(bill, type, ct)];
    }

    internal async Task<IReadOnlyList<DomainWarning>> UnpostAsync(Bill bill, BillType type, CancellationToken ct)
    {
        await access.EnsureAsync(type, PermissionOperation.Post, bill, ct);
        await log.RecordAsync(bill, UserLogEvent.Modify, ct, OperationLog.PostingNote(false));
        return [.. await stock.UnpostAsync(bill, type, ct), .. await RegenerateEntryAsync(bill, type, ct)];
    }

    /// <summary>يعيد توليد القيد بالرقم نفسه إذا كان للفاتورة قيد.</summary>
    internal async Task<IReadOnlyList<DomainWarning>> RefreshEntryAsync(Bill bill, BillType type, CancellationToken ct)
    {
        await documentLock.EnsureOpenAsync(bill.Date, type, ct);
        return await ledger.DeleteByDocumentAsync(bill.Id, ct) is { } number ? await GenerateEntryAsync(bill, type, number, ct) : [];
    }

    internal async Task<IReadOnlyList<DomainWarning>> ReplaceEntryAsync(Bill bill, BillType type, CancellationToken ct)
    {
        if (type.NoEntry)
            throw new DomainException("NoEntry", Messages.BillTypeNoEntry, type.Name);
        await access.EnsureAsync(type, PermissionOperation.GenerateEntry, bill, ct);
        await log.RecordAsync(bill, UserLogEvent.Modify, ct, PermissionOperation.GenerateEntry.ToText());
        await documentLock.EnsureOpenAsync(bill.Date, type, ct);
        return await GenerateEntryAsync(bill, type, await ledger.DeleteByDocumentAsync(bill.Id, ct), ct);
    }

    // ── ما لا يحق للمستخدم تغييره من الأسعار ─────────────────────────────────

    /// <summary>ما يقيّد أسعار المستخدم وحسومه. من لا يحق له تغيير السعر يُقبل منه السعر المقترح، وسعر القلم قبل التعديل.</summary>
    /// <param name="Known">أسعار الأقلام قبل التعديل. null لمن يحق له تغيير السعر.</param>
    /// <param name="Limits">سقف حسمه وأدنى سعر يبيع به، أو null.</param>
    internal sealed record PriceGuard(IReadOnlyList<(Guid MaterialId, MaterialUnit Unit, decimal Price)>? Known, SellerLimits? Limits);

    private static PriceGuard? GuardOf(IReadOnlyList<(Guid MaterialId, MaterialUnit Unit, decimal Price)>? known, SellerLimits? limits) =>
        known is null && limits is null ? null : new PriceGuard(known, limits);

    /// <param name="Keep">يعيد إلى الطلب المبالغ التي لا يراها المستخدم، وإلا حُفظت أصفاراً كما ظهرت له.</param>
    internal sealed record ChangeRules(Func<BillRequest, BillRequest> Keep, PriceGuard? Prices);

    internal async Task<ChangeRules> RulesForNewAsync(BillType type, int? security, CancellationToken ct) =>
        new(r => r, GuardOf(await access.CanAsync(type, PermissionOperation.ChangePrice, security ?? 1, ct) ? null : [], await seller.LoadAsync(type, ct)));

    /// <summary>يفحص صلاحية التعديل، ويقرأ من الفاتورة ما يلزم قبل تفريغها.</summary>
    /// <param name="newSecurity">السرية المطلوبة: لا يرفعها فوق درجته.</param>
    internal async Task<ChangeRules> RulesForChangeAsync(Bill bill, BillType type, int? newSecurity, CancellationToken ct)
    {
        await access.EnsureAsync(type, DocumentAccess.ModifyOf(bill), bill, ct, newSecurity ?? 0);
        List<(Guid, MaterialUnit, decimal)>? known = await access.CanAsync(type, PermissionOperation.ChangePrice, bill.Security, ct)
            ? null
            : [.. bill.Items.Select(i => (i.MaterialId, i.Unit, i.Price))];
        if (await access.CanAsync(type, PermissionOperation.ReadPrice, bill.Security, ct))
            return new ChangeRules(r => r, GuardOf(known, await seller.LoadAsync(type, ct)));
        // من لا يرى المبالغ تبقى كما كانت، فلا يُحاسب على ما أدخله غيره

        var materials = await stock.LoadMaterialsAsync(bill, ct);
        var costs = BillLetterCosts.SharesOf(await letterCosts.LoadAsync(bill.Id, ct), bill, m => materials[m], strict: false);
        var contracts = await offers.GetContractsAsync(bill.Items.Select(i => i.Id), ct);
        var (rate, currencyId, firstPayment) = (bill.CurrencyRate, bill.CurrencyId, bill.FirstPayment);
        var old = bill.Items.OrderBy(i => i.Number).Select(i => (i.MaterialId, i.Unit, i.VatRatio,
            Price: i.Price * (type.VatSystem == VatSystem.Included ? 1 + i.VatRatio / 100 : 1) / rate, Discount: i.Discount / rate,
            Extra: Bill.ExtraWithoutCosts(i, costs.GetValueOrDefault(i.Id)) / rate, Contract: contracts.GetValueOrDefault(i.Id))).ToList();
        var adjustments = bill.Adjustments.OrderBy(a => a.Number).Select(a => new BillAdjustmentRequest
        {
            AccountId = a.AccountId, Discount = a.Discount / rate, Extra = a.Extra / rate, ContraAccountId = a.ContraAccountId, Notes = a.Notes
        }).ToList();
        return new ChangeRules(request =>
        {
            var left = old.ToList();
            return request with
            {
                CurrencyId = currencyId, CurrencyRate = rate, FirstPayment = firstPayment / rate, Adjustments = adjustments,
                Items = [.. request.Items.Select(line =>
                {
                    var index = left.FindIndex(i => i.MaterialId == line.MaterialId && i.Unit == line.Unit);
                    // قلم جديد: السعر المقترح
                    if (index < 0)
                        return line with { Price = null, Discount = 0, Extra = 0, ContractItemId = null, ContractDiscount = 0 };
                    var same = left[index];
                    left.RemoveAt(index);
                    return line with
                    {
                        Price = same.Price, VatRatio = same.VatRatio, Discount = same.Discount, Extra = same.Extra,
                        ContractItemId = same.Contract?.ContractItemId, ContractDiscount = (same.Contract?.Discount ?? 0) / rate
                    };
                })]
            };
        }, GuardOf(known, null));
    }

    // ── أدوات ────────────────────────────────────────────────────────────────

    /// <summary>ينقل بيانات الطلب إلى الفاتورة. المبالغ تُخزّن بالعملة الأساسية، والسعر دون ضريبة.</summary>
    private async Task FillAsync(
        Bill bill, BillType type, BillRequest request, CancellationToken ct, EntryPriceSource? priceSource = null, PriceGuard? prices = null)
    {
        if (request.Items.Count == 0)
            throw new DomainException("NoItems", Messages.BillHasNoItems);

        var customer = request.CustomerId is { } customerId && customerId != Guid.Empty
            ? await customers.GetRequiredAsync(customerId, ct)
            : null;
        var accountId = request.AccountId
            ?? (request.PaymentMethod == PaymentMethod.Cash ? type.DefaultCashAccountId : customer?.AccountId ?? Guid.Empty);
        if (accountId == Guid.Empty && request.PaymentMethod != PaymentMethod.Cash)
            throw new DomainException("CustomerRequired", Messages.BillCustomerRequired);
        var storeId = request.StoreId ?? type.DefaultStoreId;
        if (storeId == Guid.Empty && request.Items.Any(i => i.StoreId is null))
            throw new DomainException("StoreRequired", Messages.BillStoreRequired, type.Name);
        var storeIds = request.Items.Select(i => i.StoreId ?? storeId).Append(storeId).Where(i => i != Guid.Empty);
        var loadedStores = (await stores.LoadRequiredAsync(storeIds, ct)).Values;
        foreach (var store in loadedStores)
            store.EnsureHoldsMaterials();
        await mainCards.EnsureStoresAllowedAsync(storeIds, ct);
        await accounts.EnsureExistAsync(ct, [request.FirstPaymentAccountId, accountId, .. request.Adjustments.SelectMany(a => new[] { a.AccountId, a.ContraAccountId })]);

        var (currencyId, rate) = await currencies.ResolveAsync(request.CurrencyId ?? type.DefaultCurrencyId, request.CurrencyRate, bill.Date, ct);
        bill.Update(customerId: customer?.Id ?? Guid.Empty, customerName: customer?.CustomerName ?? "", customerAccountId: accountId,
            paymentMethod: request.PaymentMethod, firstPayment: request.FirstPayment * rate,
            firstPaymentAccountId: request.FirstPaymentAccountId ?? Guid.Empty, storeId: storeId,
            costCenterId: request.CostCenterId ?? type.DefaultCostCenterId, currencyId: currencyId, currencyRate: rate,
            notes: request.Notes ?? "", security: request.Security, vendorNumber: request.VendorNumber, salesmanNumber: request.SalesmanNumber);
        await mainCards.EnsureCostCentersAllowedAsync(request.Items.Select(i => i.CostCenterId ?? Guid.Empty).Append(bill.CostCenterId), ct);

        var items = new List<(BillItem Item, BillItemRequest Request)>();
        var materials = await stock.LoadMaterialsAsync(request.Items.Select(i => i.MaterialId), ct);
        var usedOffers = await offers.LoadRequestedAsync(request, ct);
        await branches.EnsureCardsAllowedAsync(bill.BranchId, [type, .. loadedStores, .. materials.Values, .. usedOffers.Values], ct);
        var itemsNet = 0m;
        foreach (var line in request.Items)
        {
            var material = materials[line.MaterialId];
            // قلم الهدايا وحدها مقبول، فتُفحص كمية الهدايا بدل الكمية
            material.EnsureQuantity(line.Quantity == 0 ? line.BonusQuantity : line.Quantity);
            if (line.BonusQuantity != 0)
                material.EnsureQuantity(line.BonusQuantity);
            var factor = line.UnitFactor ?? material.UnitFactor(line.Unit);
            material.EnsureFactorAllowed(line.Unit, line.UnitFactor);
            var vatRatio = type.VatSystem == VatSystem.None ? 0 : line.VatRatio ?? material.Vat;
            var withVat = type.VatSystem == VatSystem.Included ? 1 + vatRatio / 100 : 1;
            var price = await PriceOfAsync(type, customer, material, line, factor, rate, priceSource, ct) / withVat;
            if (prices?.Known is { } known && line.Price is not null
                && !known.Any(k => k.MaterialId == material.Id && k.Unit == line.Unit && Math.Abs(k.Price - price) < PriceTolerance)
                && !(await SuggestPriceAsync(type, customer, material, line, factor, priceSource, ct) / withVat is { } suggested && Math.Abs(suggested - price) < PriceTolerance))
                throw CardAccess.Denied(type.PermissionSubject, PermissionOperation.ChangePrice, LocalName.Of(type.Name, type.LatinName));
            if (prices?.Limits is { } limits && line.SpecialOfferLineId is null)
            {
                // ما يعطيه العرض أو العقد ليس حسماً من المستخدم
                var (value, discount) = (price * withVat * line.Quantity, (line.Discount - line.ContractDiscount) * rate);
                limits.EnsureDiscount(value, discount);
                if (limits.HasPriceFloor)
                    limits.EnsurePrice(material, limits.MinPrice == EntryPriceSource.Cost ? price : price * withVat,
                        await SellingPriceAsync(type, customer, material, line, limits.MinPrice, ct));
            }
            itemsNet += price * withVat * line.Quantity - line.Discount * rate;
            var item = bill.AddItem(new BillItem(material.Id, quantity: line.Quantity * factor, bonusQuantity: line.BonusQuantity * factor,
                unit: line.Unit, quantity2: QuantityIn(MaterialUnit.Second, line.Quantity2), quantity3: QuantityIn(MaterialUnit.Third, line.Quantity3),
                price: price, discount: line.Discount * rate, extra: line.Extra * rate, vatRatio: vatRatio,
                currencyId: currencyId, currencyRate: rate, storeId: line.StoreId ?? storeId, costCenterId: line.CostCenterId,
                expireDate: line.ExpireDate, notes: line.Notes, className: line.Class, specialOfferId: line.SpecialOfferLineId,
                specialOfferType: BillOffers.TypeOf(line.SpecialOfferLineId ?? Guid.Empty, usedOffers), specialOfferGroup: line.SpecialOfferGroup));
            await offers.AddContractAsync(item, line.ContractItemId, line.ContractDiscount * rate, ct);
            items.Add((item, line));

            // الكمية بالوحدة الثانية والثالثة تُخزَّن إذا كان معاملها متغيراً، لأنها لا تُستنتج من البطاقة
            decimal? QuantityIn(MaterialUnit unit, decimal? sent) =>
                !material.HasVariableFactor(unit) ? null : line.Unit == unit ? line.Quantity : sent;
        }
        foreach (var a in request.Adjustments)
            bill.AddAdjustment(new BillAdjustment(a.AccountId, a.Discount * rate, a.Extra * rate, rate, a.Notes,
                currencyId: currencyId, costCenterId: bill.CostCenterId, contraAccountId: a.ContraAccountId));

        prices?.Limits?.EnsureDiscount(itemsNet, request.Adjustments.Sum(a => a.Discount) * rate);

        type.EnsureAccepts(bill);
        await letterCosts.AddToAsync(bill, id => materials[id], ct);
        bill.CalculateVat(type, id => materials[id]);
        await distributions.SetAsync(bill.Id, request.Distributions, DistributionFields, ct);
        foreach (var (item, line) in items)
            await stock.AddSerialsAsync(bill, item, type, line.SerialNumbers, ct);
    }

    /// <summary>سعر القلم بالعملة الأساسية: المرسل، وإلا فالسعر الافتراضي في النمط، وإلا فالكلفة في المناقلة والتجميع.</summary>
    private async Task<decimal> PriceOfAsync(
        BillType type, Customer? customer, Material material, BillItemRequest line, decimal factor, decimal rate,
        EntryPriceSource? source, CancellationToken ct)
    {
        if (line.Price is { } price)
            return price * rate;
        return await SuggestPriceAsync(type, customer, material, line, factor, source, ct)
            ?? throw new DomainException("PriceRequired", Messages.BillPriceRequired, material);
    }

    /// <summary>فرق التقريب بين السعر المعروض والمحفوظ.</summary>
    private const decimal PriceTolerance = 0.01m;

    private async Task<decimal?> SuggestPriceAsync(
        BillType type, Customer? customer, Material material, BillItemRequest line, decimal factor, EntryPriceSource? source, CancellationToken ct)
    {
        return await SellingPriceAsync(type, customer, material, line, source ?? EntryPriceSource.None, ct)
            ?? (type.IsPaired || source is not null ? material.AveragePrice * factor : null);
    }

    /// <returns>null إذا لم يكن لهذا المصدر سعر، مثل سعر بطاقة الزبون في فاتورة بلا زبون.</returns>
    private async Task<decimal?> SellingPriceAsync(
        BillType type, Customer? customer, Material material, BillItemRequest line, EntryPriceSource source, CancellationToken ct)
    {
        var components = material.CalculatePriceFromComponents ? await parts.GetComponentsAsync(material.Id, ct) : [];
        return type.SuggestPrice(customer, t => MaterialParts.SellingPrice(material, components, t, line.Unit), source);
    }

    private async Task<IReadOnlyList<DomainWarning>> RegenerateEntryAsync(Bill bill, BillType type, CancellationToken ct)
    {
        if (!type.ContinuousInventory || await ledger.DeleteByDocumentAsync(bill.Id, ct) is not { } number)
            return [];
        return await GenerateEntryAsync(bill, type, number, ct);
    }

    private async Task<IReadOnlyList<DomainWarning>> GenerateEntryAsync(Bill bill, BillType type, int? number, CancellationToken ct)
    {
        var customer = bill.CustomerId == Guid.Empty ? null : await customers.GetByIdAsync(bill.CustomerId, ct);
        var taxes = await salesTaxes.Query().Where(t => t.BillTypeId == type.Id).ToListAsync(ct);
        var materials = await stock.LoadMaterialsAsync(bill, ct);

        var objectIds = materials.Values.SelectMany(m => new[] { m.Id, m.GroupId }).Append(bill.UserId).Distinct().ToList();
        var special = (await materialAccounts.Query()
                .Where(a => a.Type != MaterialAccountsOwner.Computed && a.BillTypeId == type.Id && objectIds.Contains(a.ObjectId)).ToListAsync(ct))
            .DistinctBy(a => a.ObjectId).ToDictionary(a => a.ObjectId);

        var assetMaterials = materials.Values.Where(m => m.Type == MaterialType.Asset).Select(m => m.Id).ToList();
        var assetAccounts = assetMaterials.Count == 0
            ? []
            : (await assets.Query().Where(a => assetMaterials.Contains(a.ParentId)).ToListAsync(ct))
                .DistinctBy(a => a.ParentId).ToDictionary(a => a.ParentId, a => a.AccountId);

        var offerAccounts = await offers.GetAccountsAsync(bill, ct);
        Guid[] accountIds =
        [
            type.DefaultBillAccountId, type.DefaultCashAccountId, type.DefaultDiscountAccountId, type.DefaultExtraAccountId,
            type.DefaultVatAccountId, type.DefaultCostAccountId, type.DefaultStockAccountId, type.DefaultBonusAccountId,
            type.DefaultBonusContraAccountId,
            bill.CustomerAccountId, bill.MaterialAccountId, bill.ItemsDiscountAccountId, bill.ItemsExtraAccountId,
            bill.FirstPaymentAccountId, bill.VatAccountId, bill.CostAccountId, bill.StockAccountId, bill.BonusAccountId,
            bill.BonusContraAccountId, customer?.AddedValueAccountId ?? Guid.Empty,
            .. bill.Adjustments.SelectMany(a => new[] { a.AccountId, a.ContraAccountId }),
            .. special.Values.SelectMany(a => new[]
            {
                a.MaterialAccountId, a.DiscountAccountId, a.ExtraAccountId, a.VatAccountId, a.StoreAccountId, a.CostAccountId,
                a.BonusAccountId, a.BonusContraAccountId, a.CashAccountId
            }),
            .. taxes.Select(t => t.AccountId), .. assetAccounts.Values,
            .. offerAccounts.Values.SelectMany(o => new[] { o.MaterialAccountId, o.DiscountAccountId, o.ContractDiscountAccountId })
        ];
        var costCenterIds = bill.Items.Select(bill.CostCenterOf).Concat(bill.Adjustments.Select(a => a.CostCenterId));
        var data = await ledger.LoadAsync(accountIds, costCenterIds.Append(bill.CostCenterId), [bill.Id, type.Id], ct);

        var generated = new BillEntryGenerator(id => materials[id], (_, id) => special.GetValueOrDefault(id), data.Distribution,
                id => assetAccounts.GetValueOrDefault(id), i => offerAccounts.GetValueOrDefault(i.Id))
            .Generate(bill, type, customer, taxes, number ?? await ledger.NextNumberAsync(bill.BranchId, ct));
        return generated is null ? [] : [.. await ledger.AddAsync(generated, type.AutoEntryPost, ct), .. await debtLinks.ReconnectAsync(bill, generated, ct)];
    }
}
