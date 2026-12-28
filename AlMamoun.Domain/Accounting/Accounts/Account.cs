namespace AlMamoun.Domain.Accounting.Accounts;

/// <summary>حساب في شجرة الحسابات. الجدول: ac000</summary>
public class Account : CardEntity, IBranchCard
{
    public DateTime CreatedDate { get; private set; } = NoDate;  // CDate
    public int ChildrenCount { get; private set; }  // NSons
    public decimal Debit { get; private set; }
    public decimal Credit { get; private set; }
    public decimal InitDebit { get; private set; }
    public decimal InitCredit { get; private set; }
    public int UsageCount { get; private set; }  // UseFlag
    public decimal BalanceLimit { get; private set; }  // MaxDebit
    public string Notes { get; private set; } = string.Empty;
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public BalanceLimitSide BalanceLimitSide { get; private set; }  // Warn
    public DateTime CheckDate { get; private set; } = NoDate;
    public int DebitOrCredit { get; private set; }
    public AccountType Type { get; private set; } = AccountType.Normal;
    public int State { get; private set; }
    public decimal Number1 { get; private set; }  // Num1
    public decimal Number2 { get; private set; }  // Num2
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid FinalAccountId { get; private set; }  // FinalGUID
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public Guid BranchId { get; private set; }  // BranchGUID
    public long BranchMask { get; private set; }  // branchMask
    /// <summary>للحساب الختامي: القائمة التي يمثلها (FinancialStatement). ولغيره: رقم سطره فيها (StatementLine).</summary>
    public int IncomeType { get; private set; }
    public CashFlowActivity CashFlowActivity { get; private set; }  // CashFlowType
    public Guid BalanceSheetSectionId { get; private set; }  // BalsheetGuid
    public bool ForceCostCenter { get; private set; }
    public Guid CostCenterId { get; private set; }  // CostGuid
    public Guid AddedValueAccountId { get; private set; }  // AddedValueAccGUID
    public bool IsUsingAddedValue { get; private set; }
    public decimal DefaultAddedValue { get; private set; }
    public bool IsDefaultAddedValueFixed { get; private set; }
    public bool IsSync { get; private set; }
    public bool IsChangeableRatio { get; private set; }
    public bool ConsiderChecksInBudget { get; private set; }

    protected override int CodeLength => 250;

    private Account() { }

    public Account(string code, string name)
    {
        SetCard(code, name);
    }

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        DateTime? createdDate = null, decimal? initDebit = null, decimal? initCredit = null,
        decimal? balanceLimit = null, string? notes = null, decimal? currencyRate = null,
        BalanceLimitSide? balanceLimitSide = null, DateTime? checkDate = null, int? debitOrCredit = null,
        AccountType? type = null, int? state = null, decimal? number1 = null, decimal? number2 = null,
        Guid? finalAccountId = null, Guid? currencyId = null, Guid? branchId = null, long? branchMask = null,
        bool? forceCostCenter = null, Guid? costCenterId = null, Guid? addedValueAccountId = null,
        bool? isUsingAddedValue = null, decimal? defaultAddedValue = null, bool? isDefaultAddedValueFixed = null,
        bool? isSync = null, bool? isChangeableRatio = null, bool? considerChecksInBudget = null)
    {
        SetCard(code, name, latinName, number, security);
        CreatedDate = createdDate ?? CreatedDate;
        InitDebit = initDebit ?? InitDebit;
        InitCredit = initCredit ?? InitCredit;
        BalanceLimit = balanceLimit ?? BalanceLimit;
        Notes = Limit(notes, Notes, 250);
        CurrencyRate = currencyRate ?? CurrencyRate;
        BalanceLimitSide = balanceLimitSide ?? BalanceLimitSide;
        CheckDate = checkDate ?? CheckDate;
        DebitOrCredit = debitOrCredit ?? DebitOrCredit;
        Type = type ?? Type;
        State = state ?? State;
        Number1 = number1 ?? Number1;
        Number2 = number2 ?? Number2;
        FinalAccountId = finalAccountId ?? FinalAccountId;
        CurrencyId = currencyId ?? CurrencyId;
        BranchId = branchId ?? BranchId;
        BranchMask = branchMask ?? BranchMask;
        ForceCostCenter = forceCostCenter ?? ForceCostCenter;
        CostCenterId = costCenterId ?? CostCenterId;
        AddedValueAccountId = addedValueAccountId ?? AddedValueAccountId;
        IsUsingAddedValue = isUsingAddedValue ?? IsUsingAddedValue;
        DefaultAddedValue = defaultAddedValue ?? DefaultAddedValue;
        IsDefaultAddedValueFixed = isDefaultAddedValueFixed ?? IsDefaultAddedValueFixed;
        IsSync = isSync ?? IsSync;
        IsChangeableRatio = isChangeableRatio ?? IsChangeableRatio;
        ConsiderChecksInBudget = considerChecksInBudget ?? ConsiderChecksInBudget;
    }

    /// <summary>الرصيد: موجب للمدين وسالب للدائن.</summary>
    public decimal Balance => Debit - Credit;

    public bool IsLeaf => ChildrenCount == 0;

    /// <summary>القيود لا تسجَّل مباشرة على الحسابات الختامية والتجميعية والتوزيعية.</summary>
    public bool AcceptsEntries => Type == AccountType.Normal;

    /// <summary>التجميعي يجمع حسابات في التقارير، والتوزيعي يوزع المبلغ على فروعه عند توليد القيد.</summary>
    public bool HasItems => Type is AccountType.Composite or AccountType.Distributive;

    /// <summary>الحساب الذي يُختار لزبون أو مستودع أو سطر قيد: عادي وليس له أبناء.</summary>
    public void EnsureAcceptsEntries() =>
        Ensure(AcceptsEntries && IsLeaf, "MamE0045", Messages.AccountNotForEntries, this);

    /// <summary>الحساب الافتراضي لنمط أو محفظة: حساب فرعي، أو توزيعي يوزع القيد مبلغه. المصدر: trg_bt000_CheckConstraints.</summary>
    public void EnsureUsableAsDefault()
    {
        if (Type == AccountType.Distributive)
            return;
        EnsureLeaf();
        EnsureAcceptsEntries();
    }

    /// <param name="inUse">هل للحساب أبناء أو عليه أسطر قيود؟</param>
    public void EnsureCanChangeType(AccountType newType, bool inUse) =>
        Ensure(newType == Type || !inUse, "CardType", Messages.CardTypeLocked, this);

    /// <summary>القائمة التي يمثلها الحساب الختامي.</summary>
    public FinancialStatement Statement =>
        Type == AccountType.Final && Enum.IsDefined((FinancialStatement)IncomeType) ? (FinancialStatement)IncomeType : FinancialStatement.None;

    /// <summary>موقع الحساب في القوائم المالية. ما لا يُمرَّر يبقى كما هو، والنشاط النقدي يتبع السطر إذا لم يُمرَّر.</summary>
    /// <param name="final">الحساب الختامي الذي يصب فيه، أو null.</param>
    public void Classify(int? line, CashFlowActivity? activity, Guid? sectionId, Account? final)
    {
        BalanceSheetSectionId = sectionId ?? BalanceSheetSectionId;
        if (Type == AccountType.Final)
        {
            Ensure(line is null || Enum.IsDefined((FinancialStatement)line), "StatementLine", Messages.StatementLineInvalid, line ?? 0);
            IncomeType = line ?? IncomeType;
            CashFlowActivity = activity ?? CashFlowActivity;
            return;
        }
        if (line is null && activity is null)
            return;
        IncomeType = line ?? IncomeType;
        var known = StatementLine.Find(IncomeType);
        Ensure(IncomeType == 0 || known is not null, "StatementLine", Messages.StatementLineInvalid, IncomeType);
        Ensure(known is null || final is null || final.Statement == FinancialStatement.None || final.Statement == known.Statement,
            "StatementOther", Messages.StatementLineOfAnother, IncomeType, final ?? this);
        CashFlowActivity = activity ?? known?.Activity ?? CashFlowActivity.None;
        // قائمة التدفقات تجمع السطر ونشاطه معاً، فالحساب الذي اختلفا فيه يسقط منها
        Ensure(known is null || known.Activity == CashFlowActivity.None || known.Activity == CashFlowActivity,
            "CashFlowActivity", Messages.CashFlowActivityMismatch, IncomeType);
    }

    /// <summary>يأخذ حسابه الختامي وموقعه في القوائم من حساب فوقه. المصدر: prcUpdateFinancialstatementOptionsSubAcc.</summary>
    public void ClassifyAs(Account parent)
    {
        FinalAccountId = parent.FinalAccountId;
        IncomeType = parent.IncomeType;
        CashFlowActivity = parent.CashFlowActivity;
        BalanceSheetSectionId = parent.BalanceSheetSectionId;
    }

    public void EnsureFinal() =>
        Ensure(Type == AccountType.Final, "FinalAccount", Messages.FinalAccountRequired, this);

    public void EnsureNotFinal() =>
        Ensure(Type != AccountType.Final, "FinalAccount", Messages.FinalAccountNotAllowed, this);

    /// <summary>مبلغ الحساب التصحيحي هو حركاته وحركات ما تحته.</summary>
    public void EnsureCanBeCorrective() => EnsureNotFinal();

    /// <summary>لماذا لا يظهر الحساب في القوائم، أو null إذا كان يظهر.</summary>
    public UnclassifiedReason? FindUnclassifiedReason(Account? final) =>
        final is null ? UnclassifiedReason.NoFinalAccount
        : final.Statement == FinancialStatement.None ? UnclassifiedReason.FinalAccountHasNoStatement
        : StatementLine.Find(IncomeType) is not { } line ? UnclassifiedReason.NoLine
        : line.Statement != final.Statement ? UnclassifiedReason.LineOfAnotherStatement
        : null;

    /// <summary>الختامي لا يكون فرعاً. وفرع التوزيعي يستقبل القيد، فإما أن يقبل القيود أو يكون توزيعياً هو أيضاً.</summary>
    public void EnsureCanContain(Account item) =>
        Ensure(Type == AccountType.Distributive
                ? item.Type == AccountType.Distributive || (item.AcceptsEntries && item.IsLeaf)
                : item.Type != AccountType.Final,
            "CompositeItems", Messages.CompositeItemNotAllowed, item, this);

    /// <summary>الرصيد كما يقارَن بالسقف، مع الشيكات المعلّقة إذا كان الحساب يحتسبها.</summary>
    public decimal LimitedBalance(decimal pendingReceivedCheques = 0, decimal pendingPaidCheques = 0)
    {
        var cheques = ConsiderChecksInBudget ? pendingReceivedCheques - pendingPaidCheques : 0;
        return BalanceLimitSide == BalanceLimitSide.Debit ? Balance + cheques : -Balance - cheques;
    }

    /// <summary>ينبّه إذا كان المبلغ سيتجاوز سقف الرصيد، دون أن يغيّر الرصيد. المصدر: prcCheckIfAccExceededBalance.</summary>
    public DomainWarning? CheckLimit(decimal debit, decimal credit)
    {
        var change = BalanceLimitSide == BalanceLimitSide.Debit ? debit - credit : credit - debit;
        var over = LimitedBalance() + change - BalanceLimit;
        return BalanceLimitSide == BalanceLimitSide.None || over <= 0
            ? null
            : new DomainWarning("MamW0055", Id, Messages.AccountLimitExceeded, this, over);
    }

    /// <param name="newParentHasMovements">هل الأب الجديد مستخدم في قيود أو أنماط؟</param>
    public void MoveTo(Guid newParentId, Func<Guid, Guid?> parentOf, bool newParentHasMovements)
    {
        Hierarchy.EnsureValidParent(Id, newParentId, parentOf, "MamE0051", "MamE0052");
        Ensure(!newParentHasMovements, "MamE0053", Messages.AccountParentHasMovements);
        ParentId = newParentId;
    }

    /// <summary>عدد الأبناء يشمل: الفروع المباشرة، والحسابات المرتبطة بالختامي، وفروع الحساب التجميعي.</summary>
    public void SetChildrenCount(int count) => ChildrenCount = count;

    public void EnsureLeaf() =>
        Ensure(IsLeaf, "MamE0151", Messages.AccountIsNotLeaf, this);

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed && IsLeaf, "MamE0400", Messages.AccountInUse, this);

    /// <summary>يضيف حركة مرحّلة إلى الحساب، ويعيد تنبيهاً إذا تجاوز الرصيد السقف.</summary>
    internal DomainWarning? ApplyPosting(decimal debit, decimal credit)
    {
        var before = LimitedBalance();
        Debit += debit;
        Credit += credit;
        var after = LimitedBalance();

        if (BalanceLimitSide == BalanceLimitSide.None || after <= BalanceLimit)
            return null;

        var over = after - BalanceLimit;
        if (before < BalanceLimit)
            return new DomainWarning("MamW0055", Id, Messages.AccountLimitExceeded, this, over);
        if (before < after)
            return new DomainWarning("MamW0056", Id, Messages.AccountLimitExceededMore, this, over);
        return new DomainWarning("MamW0057", Id, Messages.AccountLimitStillExceeded, this, over);
    }

    /// <summary>للصيانة فقط: يستبدل الرصيد المخزن بالرصيد المحسوب من القيود المرحّلة.</summary>
    public void CorrectBalance(decimal debit, decimal credit)
    {
        Debit = debit;
        Credit = credit;
    }

    /// <summary>عدد مرات استخدام الحساب في الأنماط والبطاقات الأخرى.</summary>
    public void ChangeUsage(int change) => UsageCount += change;
}
