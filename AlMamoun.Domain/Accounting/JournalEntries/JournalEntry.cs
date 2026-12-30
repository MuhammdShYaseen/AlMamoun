namespace AlMamoun.Domain.Accounting.JournalEntries;

/// <summary>سند قيد. الجدول: ce000</summary>
public class JournalEntry : AggregateRoot, IBranchDocument
{
    public int Type { get; private set; }
    public int Number { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public decimal Debit { get; private set; }
    public decimal Credit { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public bool IsPosted { get; private set; }  // IsPosted (int)
    public int State { get; private set; }
    public int Security { get; private set; }
    public decimal Number1 { get; private set; }  // Num1
    public decimal Number2 { get; private set; }  // Num2
    public Guid BranchId { get; private set; }  // Branch
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public Guid JournalEntryTypeId { get; private set; }  // TypeGUID
    public bool IsPrinted { get; private set; }
    public DateTime PostedDate { get; private set; } = NoDate;  // PostDate

    private JournalEntry() { }

    public JournalEntry(DateTime date)
    {
        Date = date;
    }

    public void SetBranch(Guid branchId) => BranchId = branchId;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? type = null, int? number = null, string? notes = null, decimal? currencyRate = null, int? state = null,
        int? security = null, decimal? number1 = null, decimal? number2 = null, Guid? branchId = null,
        Guid? currencyId = null, Guid? journalEntryTypeId = null, bool? isPrinted = null)
    {
        EnsureNotPosted();
        Type = type ?? Type;
        Number = number ?? Number;
        Notes = Limit(notes, Notes, 1000);
        CurrencyRate = currencyRate ?? CurrencyRate;
        State = state ?? State;
        Security = security ?? Security;
        Number1 = number1 ?? Number1;
        Number2 = number2 ?? Number2;
        BranchId = branchId ?? BranchId;
        CurrencyId = currencyId ?? CurrencyId;
        JournalEntryTypeId = journalEntryTypeId ?? JournalEntryTypeId;
        IsPrinted = isPrinted ?? IsPrinted;
    }

    private readonly List<JournalEntryLine> _lines = [];

    public IReadOnlyList<JournalEntryLine> Lines => _lines;

    public bool IsBalanced => Math.Abs(Debit - Credit) <= Tolerance.Price;

    public JournalEntryLine AddLine(JournalEntryLine line)
    {
        EnsureNotPosted();
        line.AttachTo(Id, _lines.Count == 0 ? 0 : _lines.Max(l => l.Number) + 1, Date);
        _lines.Add(line);
        RecalculateTotals();
        return line;
    }

    /// <summary>مبالغ السطر ثابتة بعد إضافته: لتعديله احذفه وأضف سطراً جديداً.</summary>
    public void RemoveLine(Guid lineId)
    {
        EnsureNotPosted();
        _lines.RemoveAll(l => l.Id == lineId);
        RecalculateTotals();
    }

    /// <summary>البيان لا يؤثر على الأرصدة، فيُعدَّل في القيد المرحّل أيضاً. المصدر: prcupdateceNote.</summary>
    public void ChangeNotes(string notes) => Notes = Limit(notes, Notes, 1000);

    /// <summary>المصدر: prcupdateenNote.</summary>
    public void ChangeLineNotes(Guid lineId, string notes)
    {
        var line = _lines.Find(l => l.Id == lineId);
        Ensure(line is not null, "NotFound", Messages.EntryLineNotFound, Number);
        line!.ChangeNotes(notes);
    }

    /// <summary>
    /// يثبّت الحساب المقابل لسطر، ولو كان القيد مرحّلاً، لأنه لا يؤثر على الأرصدة. يلزم لقيد يُعرف منه صاحب كل سطر بحسابه المقابل،
    /// فقد يربط الترحيل سطرين تساوت قيمتاهما مصادفة.
    /// </summary>
    public void ChangeLineContraAccount(Guid lineId, Guid accountId) => _lines.Single(l => l.Id == lineId).SetContraAccount(accountId);

    /// <summary>إعادة الترقيم تشمل القيود المرحّلة.</summary>
    public void ChangeNumber(int number) => Number = number;

    /// <summary>السرية لا تؤثر في الأرصدة، فتتغير ولو كان القيد مرحّلاً.</summary>
    public void ChangeSecurity(int security) => Security = security;

    /// <summary>المصدر: SetEntryPrinted.</summary>
    public void MarkPrinted() => IsPrinted = true;

    /// <summary>
    /// يصحح أسعار العملات في القيد وأسطره. القيد الذي يختل توازنه لا يُصحَّح، مثل قيد صرف عملة بأخرى. المصدر: prcModifyCurValDifferences.
    /// </summary>
    /// <param name="rateOf">السعر الصحيح لعملة في يوم، أو null لما لا يتغير.</param>
    public void ChangeRates(Func<Guid, DateTime, decimal?> rateOf)
    {
        EnsureNotPosted();
        var wasBalanced = IsBalanced;
        foreach (var line in _lines)
            if (rateOf(line.CurrencyId, line.Date) is { } rate && Currencies.ExchangeDifference.IsRealRate(line.CurrencyRate))
                line.ChangeRate(rate);
        CurrencyRate = rateOf(CurrencyId, Date) ?? CurrencyRate;
        RecalculateTotals();
        Ensure(!wasBalanced || IsBalanced, "MamE0042", Messages.EntryNotBalanced, Number, Debit, Credit);
    }

    /// <summary>ينقل أسطر حساب ومقابلاته إلى حساب آخر. المبالغ ومعرّفات الأسطر تبقى، فتبقى الدفعات مربوطة. المصدر: repTransAcc.</summary>
    public void ReplaceAccount(Guid from, Guid to)
    {
        EnsureNotPosted();
        foreach (var line in _lines)
            line.ReplaceAccount(from, to);
    }

    public void EnsureCanDelete() =>
        Ensure(!IsPosted, "MamE0001", Messages.EntryDeletePosted, Number);

    /// <summary>
    /// يملأ الحساب المقابل للأسطر الفارغة: إذا كان في القيد مدين واحد فهو مقابل كل دائن، والعكس.
    /// ثم يربط كل مدين بالدائن الوحيد الذي يساويه في القيمة. المصدر: prcEntry_assignContraAcc.
    /// </summary>
    /// <param name="overwrite">يستبدل الحساب المقابل المملوء أيضاً.</param>
    /// <param name="matchAmounts">الربط حسب تساوي القيمة. لا يُستعمل في المعالجة الجماعية، لأنه يستبدل المملوء.</param>
    /// <returns>عدد الأسطر التي تغيّر حسابها المقابل.</returns>
    public int AssignContraAccounts(bool overwrite = false, bool matchAmounts = true)
    {
        var before = _lines.ToDictionary(l => l.Id, l => l.ContraAccountId);
        var debits = _lines.Where(l => l.Credit == 0).ToList();
        if (debits.Count == 1)
            foreach (var line in _lines.Where(l => l.Debit == 0 && (overwrite || l.ContraAccountId == Guid.Empty)))
                line.SetContraAccount(debits[0].AccountId);

        var credits = _lines.Where(l => l.Debit == 0).ToList();
        if (credits.Count == 1)
            foreach (var line in _lines.Where(l => l.Credit == 0 && (overwrite || l.ContraAccountId == Guid.Empty)))
                line.SetContraAccount(credits[0].AccountId);

        foreach (var group in _lines.Where(l => matchAmounts && l.Debit != 0).GroupBy(l => l.Debit))
        {
            var matching = _lines.Where(l => l.Credit == group.Key).ToList();
            if (group.Count() != 1 || matching.Count != 1)
                continue;
            var debit = group.Single();
            debit.SetContraAccount(matching[0].AccountId);
            matching[0].SetContraAccount(debit.AccountId);
        }
        return _lines.Count(l => l.ContraAccountId != before[l.Id]);
    }

    /// <summary>يستدعيها JournalEntryPosting بعد فحص الحسابات ومراكز الكلفة.</summary>
    internal List<DomainWarning> MarkPosted(DateTime now)
    {
        EnsureNotPosted();
        RecalculateTotals();
        Ensure(IsBalanced, "MamE0042", Messages.EntryNotBalanced, Number, Debit, Credit);

        IsPosted = true;
        if (PostedDate == NoDate)
            PostedDate = now;
        AssignContraAccounts();

        var warnings = new List<DomainWarning>();
        foreach (var group in _lines.Where(l => l.CostCenterId != Guid.Empty).GroupBy(l => l.CostCenterId))
            if (Math.Abs(group.Sum(l => l.Debit) - group.Sum(l => l.Credit)) > Tolerance.Price)
                warnings.Add(new("MamW0043", group.Key, Messages.EntryCostCenterNotBalanced));
        // ينبّه إلى السطر الناقص فقط إذا كان القيد يستخدم مراكز الكلفة، وإلا لتكرر التنبيه مع كل قيد
        var usesCostCenters = _lines.Any(l => l.CostCenterId != Guid.Empty);
        foreach (var line in _lines.Where(l => usesCostCenters && l.CostCenterId == Guid.Empty))
            warnings.Add(new("MamW0077", line.Id, Messages.EntryLineWithoutCostCenter, line.Number));
        return warnings;
    }

    internal void MarkUnposted()
    {
        Ensure(IsPosted, "NotPosted", Messages.EntryNotPosted, Number);
        IsPosted = false;
    }

    private void RecalculateTotals()
    {
        Debit = _lines.Sum(l => l.Debit);
        Credit = _lines.Sum(l => l.Credit);
    }

    private void EnsureNotPosted() =>
        Ensure(!IsPosted, "MamE0271", Messages.EntryModifyPosted, Number);
}
