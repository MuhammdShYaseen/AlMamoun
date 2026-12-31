using AlMamoun.Application.Bills;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Application.Vouchers;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.DTOs.JournalEntries;
using AlMamoun.Contracts.DTOs.Payments;
using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Contracts.DTOs.Vouchers;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Cheques;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Years;

/// <summary>يكتب المستندات الافتتاحية في ملف السنة الجديدة بعد تفريغه، بالخدمات نفسها التي يستعملها المستخدم.</summary>
public sealed class YearOpening(
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<DebtAge> ages,
    IRepository<BillType> types,
    IRepository<Cheque> cheques,
    IRepository<Account> accounts,
    JournalEntryService journalEntries,
    VoucherService vouchers,
    BillService billService,
    Ledger ledger,
    IDueBillService dueBills,
    IOptionService options,
    IUnitOfWork unitOfWork)
{
    private const int OpeningGoods = 1;

    internal async Task<YearDocuments> FillAsync(YearSnapshot year, CancellationToken ct)
    {
        // ما قبل السنة الجديدة مغلق في ملفها
        await options.UpdateSettingsAsync(new FileSettingsRequest
            { PeriodStart = year.Start, PeriodEnd = year.NewPeriodEnd, StopDate = year.Start, BillStopDate = year.Start }, ct);
        await unitOfWork.ExecuteAsync(async () =>
        {
            foreach (var cheque in await cheques.Query().ToListAsync(ct))
                cheque.CarryOver();
            return true;
        }, ct);

        return await WriteAsync(year, ct);
    }

    /// <summary>بضاعة أول المدة والقيد الافتتاحي والاستحقاقات، ثم مطابقتها مع الملف القديم.</summary>
    internal async Task<YearDocuments> WriteAsync(YearSnapshot year, CancellationToken ct)
    {
        var warnings = new List<DomainWarning>();
        var goods = await AddGoodsAsync(year, warnings, ct);
        var opening = await AddEntriesAsync(year, warnings, ct);
        var dues = await AddDuesAsync(year, warnings, ct);
        await EnsureMatchesAsync(year, goods, [.. opening, .. dues.Select(d => d.Id)], ct);
        return new YearDocuments(goods, opening, dues, warnings);
    }

    // ── بضاعة أول المدة ──────────────────────────────────────────────────────

    private async Task<List<Guid>> AddGoodsAsync(YearSnapshot year, List<DomainWarning> warnings, CancellationToken ct)
    {
        var result = new List<Guid>();
        if (year.Goods.Count == 0)
            return result;
        var typeId = await types.Query().Where(t => t.Group == BillTypeGroup.System && t.SortNumber == OpeningGoods).Select(t => t.Id).FirstOrDefaultAsync(ct);
        if (typeId == Guid.Empty)
            throw new DomainException("YearGoodsType", Messages.YearGoodsTypeMissing);

        foreach (var branch in year.Goods.GroupBy(g => g.BranchId))
            result.Add(await unitOfWork.ExecuteAsync(async () =>
            {
                var type = await types.GetRequiredAsync(typeId, ct);
                var list = branch.ToList();
                var bill = await billService.AddAsync(type, new BillRequest
                {
                    BillTypeId = type.Id, Date = year.Start, BranchId = branch.Key == Guid.Empty ? null : branch.Key, StoreId = list[0].StoreId,
                    AccountId = year.ResultAccountId, Notes = Messages.NoteOpeningGoods,
                    Items = list.ConvertAll(g => new BillItemRequest
                    {
                        MaterialId = g.MaterialId, StoreId = g.StoreId, Quantity = g.Quantity, Quantity2 = g.Quantity2 == 0 ? null : g.Quantity2,
                        Quantity3 = g.Quantity3 == 0 ? null : g.Quantity3, Price = g.Price, VatRatio = 0,
                        ExpireDate = g.ExpireDate == Entity.NoDate ? null : g.ExpireDate, SerialNumbers = g.Serials
                    })
                }, null, ct);
                warnings.AddRange(await billService.CompleteAsync(bill, type, ct, post: false));
                warnings.AddRange(await billService.PostAsync(bill, type, ct));
                // قيمة البضاعة في القيد الافتتاحي نفسه، كالأصل
                await ledger.DeleteByDocumentAsync(bill.Id, ct);

                var items = bill.Items.OrderBy(i => i.Number).ToList();
                await ages.AddRangeAsync(list.SelectMany((g, i) => g.Ages.Select(a => new DebtAge(DebtAgeType.BillItem, items[i].Id, a.Date, a.Value))), ct);
                return bill.Id;
            }, ct));
        return result;
    }

    // ── القيد الافتتاحي ──────────────────────────────────────────────────────

    private sealed record Line(EntryLineRequest Request, IReadOnlyList<YearAge> Ages);

    /// <summary>قيد لكل فرع، يوازنه سطر واحد على حساب ناتج السنة.</summary>
    private async Task<List<Guid>> AddEntriesAsync(YearSnapshot year, List<DomainWarning> warnings, CancellationToken ct)
    {
        var goods = year.GoodsEntry ? year.Goods.GroupBy(g => (g.BranchId, g.AccountId)).Select(g => (g.Key.BranchId, g.Key.AccountId, Value: g.Sum(i => i.Quantity * i.Price)))
            .Where(g => g.Value > Tolerance.Price).ToList() : [];
        if (goods.Exists(g => g.AccountId == Guid.Empty))
            throw new DomainException("YearGoodsAccount", Messages.YearGoodsAccountMissing);

        var result = new List<Guid>();
        foreach (var branchId in year.Balances.Select(b => b.BranchId).Concat(goods.Select(g => g.BranchId)).Distinct())
        {
            var lines = year.Balances.Where(b => b.BranchId == branchId).SelectMany(b => ToLines(b, year)).ToList();
            lines.AddRange(goods.Where(g => g.BranchId == branchId).Select(g => new Line(LineOf(g.AccountId, Guid.Empty, year.BaseCurrencyId, 1, g.Value, Messages.NoteOpeningGoods), [])));
            var net = lines.Sum(l => (l.Request.Debit - l.Request.Credit) * l.Request.CurrencyRate!.Value);
            if (Math.Abs(net) > Tolerance.Price)
                lines.Add(new Line(LineOf(year.ResultAccountId, Guid.Empty, year.BaseCurrencyId, 1, -net, Messages.NoteOpeningResult), []));
            if (lines.Count == 0)
                continue;
            result.Add(await unitOfWork.ExecuteAsync(() => AddEntryAsync(year, branchId, lines, warnings, ct), ct));
        }
        return result;
    }

    private async Task<Guid> AddEntryAsync(YearSnapshot year, Guid branchId, List<Line> lines, List<DomainWarning> warnings, CancellationToken ct)
    {
        Guid? branch = branchId == Guid.Empty ? null : branchId;
        var requests = lines.ConvertAll(l => l.Request);
        var saved = year.VoucherTypeId == Guid.Empty
            ? await journalEntries.AddAsync(new JournalEntryRequest { Date = year.Start, BranchId = branch, Notes = Messages.NoteOpening, Lines = requests }, ct)
            // الأسطر متوازنة، فلا يُضاف لها حساب رئيسي ولو كان في النمط
            : await vouchers.AddAsync(new VoucherRequest
                { TypeId = year.VoucherTypeId, AccountId = Guid.Empty, Date = year.Start, BranchId = branch, Notes = Messages.NoteOpening, Lines = requests }, ct);
        warnings.AddRange(saved.Warnings);
        await unitOfWork.SaveChangesAsync(ct);
        var entry = year.VoucherTypeId == Guid.Empty ? await entries.GetRequiredAsync(saved.Id, ct) : (await ledger.GetByDocumentAsync(saved.Id, ct))[0];
        if (!entry.IsPosted)
            warnings.AddRange(await journalEntries.PostAsync(entry, ct));

        var written = entry.Lines.OrderBy(l => l.Number).ToList();
        await ages.AddRangeAsync(lines.SelectMany((l, i) => l.Ages.Select(a =>
            new DebtAge(DebtAgeType.EntryLine, written[i].Id, a.Date, a.Value, a.CurrencyId == Guid.Empty ? year.BaseCurrencyId : a.CurrencyId, a.CurrencyRate == 0 ? 1 : a.CurrencyRate))), ct);
        return entry.Id;
    }

    /// <summary>سطر بعملة الحساب بسعر يحفظ رصيديه معاً. وإذا لم يوجد سعر كهذا فالفرق سطر بالعملة الأساسية. المصدر: prcReadAccountsList.</summary>
    private static IEnumerable<Line> ToLines(YearBalance b, YearSnapshot year)
    {
        if (b.CurrencyId == year.BaseCurrencyId || Math.Abs(b.CurrencyBalance) <= Tolerance.Price)
        {
            yield return new Line(LineOf(b.AccountId, b.CostCenterId, year.BaseCurrencyId, 1, b.Balance), b.Ages);
            yield break;
        }
        if (b.Balance / b.CurrencyBalance > Tolerance.Price)
        {
            yield return new Line(LineOf(b.AccountId, b.CostCenterId, b.CurrencyId, b.Balance / b.CurrencyBalance, b.CurrencyBalance), b.Ages);
            yield break;
        }
        // الرصيدان في جهتين متعاكستين: فرق صرف لم يُسوَّ
        yield return new Line(LineOf(b.AccountId, b.CostCenterId, b.CurrencyId, 1, b.CurrencyBalance), []);
        yield return new Line(LineOf(b.AccountId, b.CostCenterId, year.BaseCurrencyId, 1, b.Balance - b.CurrencyBalance), []);
    }

    /// <param name="amount">بعملة السطر: موجب للمدين.</param>
    private static EntryLineRequest LineOf(Guid accountId, Guid costCenterId, Guid currencyId, decimal rate, decimal amount, string? notes = null) => new()
    {
        AccountId = accountId, CostCenterId = costCenterId, CurrencyId = currencyId, CurrencyRate = rate, Debit = Math.Max(amount, 0), Credit = Math.Max(-amount, 0),
        Notes = notes ?? Messages.NoteOpening
    };

    // ── الاستحقاقات ──────────────────────────────────────────────────────────

    private async Task<List<(Guid Id, Guid SourceId)>> AddDuesAsync(YearSnapshot year, List<DomainWarning> warnings, CancellationToken ct)
    {
        var result = new List<(Guid Id, Guid SourceId)>();
        foreach (var due in year.Dues.OrderBy(d => d.DueDate))
        {
            var saved = await dueBills.CreateOpeningAsync(new OpeningDueRequest
            {
                AccountId = due.AccountId, ContraAccountId = year.ResultAccountId, IsReceivable = due.IsReceivable, Value = due.Value, CurrencyId = due.CurrencyId,
                CurrencyRate = due.CurrencyRate, Date = year.Start, DueDate = due.DueDate, OriginDate = due.OriginDate,
                BillTypeId = due.BillTypeId == Guid.Empty ? null : due.BillTypeId, CostCenterId = due.CostCenterId,
                BranchId = due.BranchId == Guid.Empty ? null : due.BranchId, Notes = due.Notes
            }, ct);
            warnings.AddRange(saved.Warnings);
            await unitOfWork.ExecuteAsync(async () =>
            {
                var line = (await entries.GetRequiredAsync(saved.Id, ct)).Lines.First(l => l.AccountId == due.AccountId);
                await ages.AddAsync(new DebtAge(DebtAgeType.EntryLine, line.Id, due.OriginDate, due.BaseValue, due.CurrencyId, due.CurrencyRate), ct);
                return true;
            }, ct);
            result.Add((saved.Id, due.SourceId));
        }
        return result;
    }

    // ── المطابقة ─────────────────────────────────────────────────────────────

    /// <summary>كل حساب منقول يحمل رصيده القديم نفسه، والكميات كما كانت. وإلا تُلغى العملية كلها.</summary>
    private async Task EnsureMatchesAsync(YearSnapshot year, List<Guid> goodsBills, List<Guid> openings, CancellationToken ct)
    {
        var goods = year.Goods.Select(g => g.AccountId).ToHashSet();
        var written = (await entries.Query().Where(e => e.IsPosted && openings.Contains(e.Id)).SumByAccountAsync(ct)).ToDictionary(s => s.AccountId, s => s.Debit - s.Credit);
        var wrong = year.Totals.Where(t => t.Key != year.ResultAccountId && !goods.Contains(t.Key)
            && Math.Abs(t.Value - written.GetValueOrDefault(t.Key)) > Tolerance.Price * 10).Select(t => t.Key).FirstOrDefault();
        if (wrong != Guid.Empty)
            throw new DomainException("YearMismatch", Messages.YearMismatch, await accounts.GetRequiredAsync(wrong, ct));
        if (Math.Abs(written.Values.Sum()) > Tolerance.Price * 10 || await sources.Query().AnyAsync(s => goodsBills.Contains(s.SourceId), ct))
            throw new DomainException("YearMismatch", Messages.YearMismatch, await accounts.GetRequiredAsync(year.ResultAccountId, ct));
    }
}
