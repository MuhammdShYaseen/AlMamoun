using AlMamoun.Application.Bills;
using AlMamoun.Application.Closing;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Application.Reports;
using AlMamoun.Contracts.DTOs.Maintenance;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Cheques;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.SerialNumbers;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Maintenance;

/// <summary>نقل الحركات بين البطاقات. المصدر: repTransAcc و repTrnMatMove و repTrnStoreMove.</summary>
public sealed class CardMovementService(
    IRepository<Bill> bills,
    IRepository<BillType> billTypes,
    IRepository<PaymentVoucher> vouchers,
    IRepository<JournalEntryType> voucherTypes,
    IRepository<Cheque> cheques,
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<Account> accounts,
    IRepository<CompositeAccountItem> accountItems,
    IRepository<Customer> customers,
    IRepository<Material> materials,
    IRepository<Store> stores,
    IRepository<StoreTransfer> transfers,
    IRepository<SerialNumber> serials,
    IRepository<MaintenanceLog> logs,
    BillService billService,
    BranchAccess branches,
    Ledger ledger,
    DocumentLock documentLock,
    StockRebuilder stock,
    ReportLines reportLines,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : ICardMovementService
{
    // ── الحسابات ─────────────────────────────────────────────────────────────

    public Task<CardMovementsResult> MoveAccountAsync(CardMovementsRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var started = DateTime.Now;
            var (from, to) = (request.SourceId, request.TargetId);
            EnsureDiffer(request);
            await accounts.GetRequiredAsync(from, ct);
            (await accounts.GetRequiredAsync(to, ct)).EnsureUsableAsDefault();
            var (first, next, typeIds) = Range(request);
            var names = await TypeNamesAsync(ct);

            var touched = await entries.Query().Where(e => e.Lines.Any(l => l.AccountId == from || l.ContraAccountId == from)).Select(e => new { e.Id, e.Date }).ToListAsync(ct);
            var touchedIds = touched.ConvertAll(e => e.Id);
            var links = await sources.Query().AsNoTracking().Where(s => touchedIds.Contains(s.JournalEntryId)).ToListAsync(ct);
            var sourceIds = links.Select(s => s.SourceId).Distinct().ToList();
            var entriesOf = links.ToLookup(s => s.SourceId, s => s.JournalEntryId);

            var orderTypes = billTypes.Query().Where(t => t.Group == BillTypeGroup.SalesOrder || t.Group == BillTypeGroup.PurchaseOrder).Select(t => t.Id);
            var ownBills = await bills.Query().Where(b => (first == null || b.Date >= first) && (next == null || b.Date < next) && (typeIds == null || typeIds.Contains(b.BillTypeId)))
                .Where(b => !orderTypes.Contains(b.BillTypeId))
                .Where(b => sourceIds.Contains(b.Id) || b.CustomerAccountId == from || b.MaterialAccountId == from || b.ItemsDiscountAccountId == from
                    || b.BonusDiscountAccountId == from || b.FirstPaymentAccountId == from || b.ItemsExtraAccountId == from || b.CostAccountId == from || b.StockAccountId == from
                    || b.VatAccountId == from || b.BonusAccountId == from || b.BonusContraAccountId == from
                    || b.Adjustments.Any(a => a.AccountId == from || a.ContraAccountId == from)).ToListAsync(ct);
            var ownVouchers = await vouchers.Query().Where(v => (first == null || v.Date >= first) && (next == null || v.Date < next) && (typeIds == null || typeIds.Contains(v.TypeId)))
                .Where(v => sourceIds.Contains(v.Id) || v.AccountId == from).ToListAsync(ct);
            var ownCheques = await cheques.Query().Where(c => (first == null || c.Date >= first) && (next == null || c.Date < next) && (typeIds == null || typeIds.Contains(c.ChequeTypeId)))
                .Where(c => sourceIds.Contains(c.Id) || c.AccountId == from || c.Account2Id == from || c.EndorseAccountId == from
                    || c.History.Any(h => h.DebitAccount == from || h.CreditAccount == from)).ToListAsync(ct);

            var types = await billTypes.LoadRequiredAsync(ownBills.Select(b => b.BillTypeId), ct);
            var oldCustomers = await customers.Query().Where(c => c.AccountId == from).Select(c => c.Id).ToListAsync(ct);
            var newCustomer = await customers.Query().Where(c => c.AccountId == to).OrderBy(c => c.Number).Select(c => new { c.Id, c.CustomerName }).FirstOrDefaultAsync(ct);
            var (documents, changedEntries, customerChanged) = (0, 0, false);
            var skipped = new List<SkippedDocument>();
            var warnings = new List<DomainWarning>();

            foreach (var bill in ownBills)
                await MoveAsync(bill.Id, bill.BillTypeId, bill.Number, bill.Date, () => documentLock.EnsureOpenAsync(bill.Date, types[bill.BillTypeId], ct), () =>
                {
                    // الزبون الذي لا بديل له يبقى على الفاتورة، والأصل يمحوه
                    var customer = newCustomer is not null && oldCustomers.Contains(bill.CustomerId) ? (newCustomer.Id, newCustomer.CustomerName) : ((Guid, string)?)null;
                    customerChanged |= customer is not null;
                    bill.ReplaceAccount(from, to, customer);
                });
            foreach (var voucher in ownVouchers)
            {
                var type = await voucherTypes.GetRequiredAsync(voucher.TypeId, ct);
                await MoveAsync(voucher.Id, voucher.TypeId, voucher.Number, voucher.Date, async () =>
                {
                    // حساب السند لا يرد في أسطره
                    var other = voucher.AccountId == from ? to : voucher.AccountId == to ? from : Guid.Empty;
                    if (other != Guid.Empty && (await ledger.GetByDocumentAsync(voucher.Id, ct)).Exists(e => e.Lines.Any(l => l.AccountId == other)))
                        throw new DomainException("VoucherAccount", Messages.VoucherAccountInLines, voucher.Number);
                }, () => voucher.Update(accountId: voucher.AccountId == from ? to : null), type, voucher);
            }
            foreach (var cheque in ownCheques)
                await MoveAsync(cheque.Id, cheque.ChequeTypeId, cheque.Number, cheque.Date, () => Task.CompletedTask, () => cheque.ReplaceAccount(from, to));

            if (typeIds is null || typeIds.Contains(Guid.Empty))
            {
                var linked = links.Select(s => s.JournalEntryId).ToHashSet();
                foreach (var entryId in touched.Where(e => !linked.Contains(e.Id) && (first is null || e.Date >= first) && (next is null || e.Date < next)).Select(e => e.Id))
                {
                    var entry = await entries.GetRequiredAsync(entryId, ct);
                    await MoveEntriesAsync(entry.Id, Guid.Empty, entry.Number, entry.Date, [entry], () => Task.CompletedTask, () => { });
                }
            }
            if (request.ReplacesInCompositeAccounts)
                await ReplaceInCompositesAsync(from, to, ct);

            await unitOfWork.SaveChangesAsync(ct);
            if (customerChanged)
                await stock.ApplyAsync(resets: false, ct);
            await AddLogAsync(started, "ac000", request, documents, ct);
            return new CardMovementsResult(documents, changedEntries, null, skipped, RegenerationService.Distinct(warnings));

            async Task MoveAsync(Guid id, Guid typeId, int number, DateTime date, Func<Task> check, Action change, JournalEntryType? type = null, PaymentVoucher? voucher = null)
            {
                var ids = entriesOf[id].Distinct().ToList();
                await MoveEntriesAsync(id, typeId, number, date, ids.Count == 0 ? [] : await entries.Query().Where(e => ids.Contains(e.Id)).ToListAsync(ct), check, change, type, voucher);
            }

            async Task MoveEntriesAsync(Guid id, Guid typeId, int number, DateTime date, List<JournalEntry> own, Func<Task> check, Action change,
                JournalEntryType? type = null, PaymentVoucher? voucher = null)
            {
                try
                {
                    await check();
                    foreach (var entry in own)
                        await documentLock.EnsureOpenAsync(entry, ct);
                }
                catch (DomainException e)
                {
                    skipped.Add(new SkippedDocument(id, typeId, typeId == Guid.Empty ? Messages.Entity_JournalEntry : names.GetValueOrDefault(typeId, ""), number, date, e.Message));
                    return;
                }
                change();
                foreach (var entry in own)
                {
                    var wasPosted = entry.IsPosted;
                    if (wasPosted)
                        await ledger.UnpostAsync(entry, ct);
                    entry.ReplaceAccount(from, to);
                    if (wasPosted)
                        warnings.AddRange(await ledger.PostAsync(entry, ct, type, voucher?.AccountId ?? Guid.Empty));
                    changedEntries++;
                }
                documents++;
            }
        }, ct);

    private async Task ReplaceInCompositesAsync(Guid from, Guid to, CancellationToken ct)
    {
        var parents = await accountItems.Query().Where(i => i.ItemAccountId == to).Select(i => i.ParentId).ToListAsync(ct);
        foreach (var item in await accountItems.Query().Where(i => i.ItemAccountId == from).ToListAsync(ct))
            if (item.ParentId != to && !parents.Contains(item.ParentId))
                item.Update(itemAccountId: to);
    }

    // ── المواد والمستودعات ───────────────────────────────────────────────────

    public Task<CardMovementsResult> MoveMaterialAsync(CardMovementsRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            EnsureDiffer(request);
            var (from, to) = (await materials.GetRequiredAsync(request.SourceId, ct), await materials.GetRequiredAsync(request.TargetId, ct));
            if (from.HasExpireDate != to.HasExpireDate || from.IsService != to.IsService)
                throw new DomainException("MovementMaterials", Messages.MovementMaterialsDiffer, from, to);
            if (from.HasSerialNumbers || to.HasSerialNumbers)
                throw new DomainException("MovementSerials", Messages.MovementMaterialSerials, from.HasSerialNumbers ? from : to);

            var selected = await SelectBillsAsync(request, b => b.Items.Any(i => i.MaterialId == from.Id), ct);
            // فاتورتا المناقلة مادتهما واحدة
            var ids = selected.ConvertAll(b => b.Id);
            var pairs = await transfers.Query().Where(t => ids.Contains(t.OutBillId) || ids.Contains(t.InBillId)).ToListAsync(ct);
            var others = pairs.SelectMany(t => new[] { t.OutBillId, t.InBillId }).Except(ids).ToList();
            selected.AddRange((await bills.LoadRequiredAsync(others, ct)).Values);
            var partner = pairs.SelectMany(t => new[] { (t.OutBillId, t.InBillId), (t.InBillId, t.OutBillId) }).ToDictionary(p => p.Item1, p => p.Item2);

            return await MoveInBillsAsync(request, selected, async bill =>
            {
                await branches.EnsureCardsAllowedAsync(bill.BranchId, [to], ct);
                if (bill.Items.Any(i => i.MaterialId == from.Id && (!to.HasUnit(i.Unit) || to.HasVariableFactor(i.Unit) != from.HasVariableFactor(i.Unit))))
                    throw new DomainException("MovementUnit", Messages.MovementUnitMissing, to);
            }, bill => bill.ReplaceMaterial(from, to), partner, refreshesEntries: true, "mt000", ct);
        }, ct);

    public Task<CardMovementsResult> MoveStoreAsync(CardMovementsRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            EnsureDiffer(request);
            var (from, to) = (request.SourceId, request.TargetId);
            await stores.GetRequiredAsync(from, ct);
            var target = await stores.GetRequiredAsync(to, ct);
            target.EnsureHoldsMaterials();

            var selected = await SelectBillsAsync(request, b => b.StoreId == from || b.Items.Any(i => i.StoreId == from), ct);
            var ids = selected.ConvertAll(b => b.Id);
            var pairs = await transfers.Query().Where(t => ids.Contains(t.OutBillId) || ids.Contains(t.InBillId)).ToListAsync(ct);
            var loaded = await bills.LoadRequiredAsync(pairs.SelectMany(t => new[] { t.OutBillId, t.InBillId }), ct);
            var same = new HashSet<Guid>();
            foreach (var pair in pairs)
                if (loaded[pair.OutBillId].Items.OrderBy(i => i.Number).Zip(loaded[pair.InBillId].Items.OrderBy(i => i.Number))
                    .Any(p => NewStoreOf(loaded[pair.OutBillId], p.First) == NewStoreOf(loaded[pair.InBillId], p.Second)))
                    same.UnionWith([pair.OutBillId, pair.InBillId]);

            return await MoveInBillsAsync(request, selected, async bill =>
            {
                await branches.EnsureCardsAllowedAsync(bill.BranchId, [target], ct);
                if (same.Contains(bill.Id))
                    throw new DomainException("TransferStores", Messages.TransferStoresSame);
            }, async bill =>
            {
                var items = bill.ReplaceStore(from, to);
                foreach (var serial in await serials.Query().Where(s => s.Movements.Any(m => m.BillId == bill.Id)).ToListAsync(ct))
                    serial.ChangeStore(items, to);
            }, [], refreshesEntries: false, "st000", ct);

            Guid NewStoreOf(Bill bill, BillItem item) => bill.StoreOf(item) is var store && store == from && ids.Contains(bill.Id) ? to : store;
        }, ct);

    private Task<CardMovementsResult> MoveInBillsAsync(CardMovementsRequest request, List<Bill> selected, Func<Bill, Task> check, Action<Bill> change,
        Dictionary<Guid, Guid> partners, bool refreshesEntries, string table, CancellationToken ct) =>
        MoveInBillsAsync(request, selected, check, b =>
        {
            change(b);
            return Task.CompletedTask;
        }, partners, refreshesEntries, table, ct);

    /// <summary>يغيّر الفواتير التي تقبل التغيير، ثم يعيد حساب المخزون كله، ثم القيود لأن حسابات المادة قد تختلف.</summary>
    /// <param name="partners">فاتورتان لا تتغير إحداهما وحدها.</param>
    private async Task<CardMovementsResult> MoveInBillsAsync(CardMovementsRequest request, List<Bill> selected, Func<Bill, Task> check, Func<Bill, Task> change,
        Dictionary<Guid, Guid> partners, bool refreshesEntries, string table, CancellationToken ct)
    {
        var started = DateTime.Now;
        var types = await billTypes.LoadRequiredAsync(selected.Select(b => b.BillTypeId), ct);
        var names = await TypeNamesAsync(ct);
        var refused = new Dictionary<Guid, string>();
        foreach (var bill in selected)
            try
            {
                await documentLock.EnsureOpenAsync(bill.Date, types[bill.BillTypeId], ct);
                await billService.EnsureNotGeneratedAsync(bill.Id, ct);
                await check(bill);
            }
            catch (DomainException e)
            {
                refused[bill.Id] = e.Message;
                if (partners.TryGetValue(bill.Id, out var partner))
                    refused.TryAdd(partner, e.Message);
            }

        var changed = selected.Where(b => !refused.ContainsKey(b.Id)).OrderBy(b => b.Date).ThenBy(b => b.Number).ToList();
        foreach (var bill in changed)
            await change(bill);
        await unitOfWork.SaveChangesAsync(ct);
        var rebuilt = await stock.ApplyAsync(resets: false, ct);
        await unitOfWork.SaveChangesAsync(ct);

        IReadOnlyList<DomainWarning> warnings = [];
        var entryCount = 0;
        if (refreshesEntries)
        {
            var ids = changed.ConvertAll(b => b.Id);
            entryCount = await sources.Query().CountAsync(s => ids.Contains(s.SourceId) && s.SourceType == JournalEntrySourceType.Bill, ct);
            warnings = await billService.InOrderAsync(changed.Select<Bill, Func<Task<IReadOnlyList<DomainWarning>>>>(b =>
                () => billService.RefreshEntryAsync(b, types[b.BillTypeId], ct)), ct);
        }
        await AddLogAsync(started, table, request, changed.Count, ct);
        return new CardMovementsResult(changed.Count, entryCount, rebuilt,
            [.. selected.Where(b => refused.ContainsKey(b.Id)).Select(b => new SkippedDocument(b.Id, b.BillTypeId, names.GetValueOrDefault(b.BillTypeId, ""), b.Number, b.Date, refused[b.Id]))],
            RegenerationService.Distinct(warnings));
    }

    // ── أدوات ────────────────────────────────────────────────────────────────

    private static void EnsureDiffer(CardMovementsRequest request)
    {
        if (request.SourceId == request.TargetId)
            throw new DomainException("MovementSameCard", Messages.MovementSameCard);
    }

    private static (DateTime? From, DateTime? Next, List<Guid>? TypeIds) Range(CardMovementsRequest request) =>
        (request.From?.Date, request.To?.Date.AddDays(1), request.TypeIds is { Count: > 0 } ids ? [.. ids] : null);

    private Task<List<Bill>> SelectBillsAsync(CardMovementsRequest request, System.Linq.Expressions.Expression<Func<Bill, bool>> usesCard, CancellationToken ct)
    {
        var (first, next, typeIds) = Range(request);
        var orderTypes = billTypes.Query().Where(t => t.Group == BillTypeGroup.SalesOrder || t.Group == BillTypeGroup.PurchaseOrder).Select(t => t.Id);
        return bills.Query().Where(usesCard).Where(b => (first == null || b.Date >= first) && (next == null || b.Date < next)
            && (typeIds == null || typeIds.Contains(b.BillTypeId)) && (request.IsPosted == null || b.IsPosted == request.IsPosted) && !orderTypes.Contains(b.BillTypeId)).ToListAsync(ct);
    }

    private async Task<Dictionary<Guid, string>> TypeNamesAsync(CancellationToken ct)
    {
        var (documents, papers) = await reportLines.TypeNamesAsync(ct);
        foreach (var (id, name) in papers)
            documents[id] = name;
        return documents;
    }

    private Task AddLogAsync(DateTime started, string table, CardMovementsRequest r, int documents, CancellationToken ct) =>
        logs.AddAsync(MaintenanceLogs.Create(MaintenanceOperation.MoveMovements, started, currentUser.UserId,
            $"{table} {r.SourceId} -> {r.TargetId} {r.From:yyyy-MM-dd}..{r.To:yyyy-MM-dd}: {documents}"), ct);
}
