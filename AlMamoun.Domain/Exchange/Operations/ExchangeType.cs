namespace AlMamoun.Domain.Exchange.Operations;

/// <summary>نمط صرافة. الجدول: TrnExchangeTypes000</summary>
public class ExchangeType : AggregateRoot, IBranchCard
{
    public int SortNumber { get; private set; }  // SortNum
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public string Abbreviation { get; private set; } = string.Empty;  // Abbrev
    public string LatinAbbreviation { get; private set; } = string.Empty;  // LatinAbbrev
    public int Type { get; private set; }
    public Guid ProfitAccountId { get; private set; }  // ProfitAccGUID
    public bool AffectProfit { get; private set; }  // bAffectProfit
    public bool CanChangeCashAccount { get; private set; }  // bCanChangeCashAcc
    public bool AutoPostEntry { get; private set; }  // bAutoPostEntry
    public bool CanChangeCurrencyRate { get; private set; }  // bCanChangeCurrVal
    public long BranchMask { get; private set; }
    public bool CanChangeDate { get; private set; }  // bCanChangeDate
    public Guid CostCenterId { get; private set; }  // CostGuid
    public Guid PrintType { get; private set; }
    public bool ForceCurrencyClasses { get; private set; }  // bForceCurClasses
    public Guid RoundAccountId { get; private set; }  // RoundAccGuid
    public Guid ExchangeAccount { get; private set; }  // ExchangeAcc
    public Guid DiffAccount { get; private set; }  // DiffAcc
    public int ReportType { get; private set; }
    public bool AutoContraAccount { get; private set; }  // bAutoContraAcc
    public string MenuName { get; private set; } = string.Empty;
    public string MenuLatinName { get; private set; } = string.Empty;
    public bool CanAddNegativeBalance { get; private set; }  // bCanAddnegBalance
    public Guid GroupCurrencyAccountId { get; private set; }  // GroupCurrencyAccGUID
    public int BillFormType { get; private set; }
    public string CashTerm { get; private set; } = string.Empty;
    public string PayTerm { get; private set; } = string.Empty;
    public bool IncludeCurrencyValueRange { get; private set; }  // bIncludeCurValRange
    public Guid ManagerGroupCurrencyAccountId { get; private set; }  // MngerGroupCurrencyAccGUID
    public bool IsManagerType { get; private set; }  // bIsManagerType
    public bool ActivateCommission { get; private set; }  // bActivateCommission
    public bool ModifyCommission { get; private set; }  // bModifyCommission

    private ExchangeType() { }

    public ExchangeType(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? sortNumber = null, string? name = null, string? latinName = null, string? abbreviation = null,
        string? latinAbbreviation = null, int? type = null, Guid? profitAccountId = null, bool? affectProfit = null,
        bool? canChangeCashAccount = null, bool? autoPostEntry = null, bool? canChangeCurrencyRate = null,
        long? branchMask = null, bool? canChangeDate = null, Guid? costCenterId = null, Guid? printType = null,
        bool? forceCurrencyClasses = null, Guid? roundAccountId = null, Guid? exchangeAccount = null,
        Guid? diffAccount = null, int? reportType = null, bool? autoContraAccount = null, string? menuName = null,
        string? menuLatinName = null, bool? canAddNegativeBalance = null, Guid? groupCurrencyAccountId = null,
        int? billFormType = null, string? cashTerm = null, string? payTerm = null,
        bool? includeCurrencyValueRange = null, Guid? managerGroupCurrencyAccountId = null,
        bool? isManagerType = null, bool? activateCommission = null, bool? modifyCommission = null)
    {
        SortNumber = sortNumber ?? SortNumber;
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        Abbreviation = Limit(abbreviation, Abbreviation, 100);
        LatinAbbreviation = Limit(latinAbbreviation, LatinAbbreviation, 100);
        Type = type ?? Type;
        ProfitAccountId = profitAccountId ?? ProfitAccountId;
        AffectProfit = affectProfit ?? AffectProfit;
        CanChangeCashAccount = canChangeCashAccount ?? CanChangeCashAccount;
        AutoPostEntry = autoPostEntry ?? AutoPostEntry;
        CanChangeCurrencyRate = canChangeCurrencyRate ?? CanChangeCurrencyRate;
        BranchMask = branchMask ?? BranchMask;
        CanChangeDate = canChangeDate ?? CanChangeDate;
        CostCenterId = costCenterId ?? CostCenterId;
        PrintType = printType ?? PrintType;
        ForceCurrencyClasses = forceCurrencyClasses ?? ForceCurrencyClasses;
        RoundAccountId = roundAccountId ?? RoundAccountId;
        ExchangeAccount = exchangeAccount ?? ExchangeAccount;
        DiffAccount = diffAccount ?? DiffAccount;
        ReportType = reportType ?? ReportType;
        AutoContraAccount = autoContraAccount ?? AutoContraAccount;
        MenuName = Limit(menuName, MenuName, 250);
        MenuLatinName = Limit(menuLatinName, MenuLatinName, 250);
        CanAddNegativeBalance = canAddNegativeBalance ?? CanAddNegativeBalance;
        GroupCurrencyAccountId = groupCurrencyAccountId ?? GroupCurrencyAccountId;
        BillFormType = billFormType ?? BillFormType;
        CashTerm = Limit(cashTerm, CashTerm, 100);
        PayTerm = Limit(payTerm, PayTerm, 100);
        IncludeCurrencyValueRange = includeCurrencyValueRange ?? IncludeCurrencyValueRange;
        ManagerGroupCurrencyAccountId = managerGroupCurrencyAccountId ?? ManagerGroupCurrencyAccountId;
        IsManagerType = isManagerType ?? IsManagerType;
        ActivateCommission = activateCommission ?? ActivateCommission;
        ModifyCommission = modifyCommission ?? ModifyCommission;
    }
}
