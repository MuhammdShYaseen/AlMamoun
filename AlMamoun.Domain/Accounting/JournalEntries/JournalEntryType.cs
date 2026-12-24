using System.Reflection;
using AlMamoun.Domain.Accounting.Accounts;

namespace AlMamoun.Domain.Accounting.JournalEntries;

/// <summary>نمط سند. الجدول: et000</summary>
public class JournalEntryType : AggregateRoot
{
    public int SortNumber { get; private set; }  // SortNum
    public int EntryGroup { get; private set; }
    public int EntryType { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public string Abbreviation { get; private set; } = string.Empty;  // Abbrev
    public string LatinAbbreviation { get; private set; } = string.Empty;  // LatinAbbrev
    public string DbTerm { get; private set; } = string.Empty;
    public string CrTerm { get; private set; } = string.Empty;
    public int Color1 { get; private set; }
    public int Color2 { get; private set; }
    public bool AcceptCostAccount { get; private set; }  // bAcceptCostAcc
    public bool AutoPost { get; private set; }  // bAutoPost
    public bool Detailed { get; private set; }  // bDetailed
    public int FieldAccountName { get; private set; }  // FldAccName
    public int FieldDebit { get; private set; }  // FldDebit
    public int FieldCredit { get; private set; }  // FldCredit
    public int FieldNotes { get; private set; }  // FldNotes
    public int FieldCurrencyName { get; private set; }  // FldCurName
    public int FieldCurrencyRate { get; private set; }  // FldCurVal
    public int FieldClass { get; private set; }  // FldStat
    public int FieldCostCenter { get; private set; }  // FldCostPtr
    public int FieldDate { get; private set; }  // FldDate
    public int FieldVendor { get; private set; }  // FldVendor
    public int FieldSalesman { get; private set; }  // FldSalesMan
    public int FieldAccountParent { get; private set; }  // FldAccParent
    public int FieldAccountFinal { get; private set; }  // FldAccFinal
    public int FieldAccountCredit { get; private set; }  // FldAccCredit
    public int FieldAccountDebit { get; private set; }  // FldAccDebit
    public int FieldAccountBalance { get; private set; }  // FldAccBalance
    public int FieldContraAccount { get; private set; }  // FldContraAcc
    public Guid DefaultAccountId { get; private set; }  // DefAccGUID
    public long BranchMask { get; private set; }  // branchMask
    public int FieldCurrencyEquivalent { get; private set; }  // FldCurEqu
    public bool ShowDiscountGrid { get; private set; }  // ShowDiscGrid
    public bool CostForBothAccount { get; private set; }  // CostForBothAcc
    public string MenuName { get; private set; } = string.Empty;
    public string MenuLatinName { get; private set; } = string.Empty;
    public Guid DefaultCurrencyId { get; private set; }  // DefCurrency
    public bool FixedAccount { get; private set; }
    public bool FixedCurrency { get; private set; }
    public Guid DefaultBranchId { get; private set; }  // DefBranchGUID
    public bool FixedNumber { get; private set; }
    public bool FixedBranch { get; private set; }
    public bool FixedDate { get; private set; }
    public bool IsStopDate { get; private set; }
    public DateTime StopDate { get; private set; } = NoDate;
    public bool RepeatedPhrase { get; private set; }  // bRepeatedPhrase
    public bool ForceCostCenter { get; private set; }
    public bool IsUsingAddedValue { get; private set; }
    public int FieldAddedValue { get; private set; }  // FldAddedValue

    private JournalEntryType() { }

    public JournalEntryType(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? sortNumber = null, int? entryGroup = null, int? entryType = null, string? name = null,
        string? latinName = null, string? abbreviation = null, string? latinAbbreviation = null,
        string? dbTerm = null, string? crTerm = null, int? color1 = null, int? color2 = null,
        bool? acceptCostAccount = null, bool? autoPost = null, bool? detailed = null, Guid? defaultAccountId = null,
        long? branchMask = null, bool? showDiscountGrid = null, bool? costForBothAccount = null,
        string? menuName = null, string? menuLatinName = null, Guid? defaultCurrencyId = null,
        bool? fixedAccount = null, bool? fixedCurrency = null, Guid? defaultBranchId = null, bool? fixedNumber = null,
        bool? fixedBranch = null, bool? fixedDate = null, bool? isStopDate = null, DateTime? stopDate = null,
        bool? repeatedPhrase = null, bool? forceCostCenter = null, bool? isUsingAddedValue = null)
    {
        SortNumber = sortNumber ?? SortNumber;
        EntryGroup = entryGroup ?? EntryGroup;
        EntryType = entryType ?? EntryType;
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        Abbreviation = Limit(abbreviation, Abbreviation, 100);
        LatinAbbreviation = Limit(latinAbbreviation, LatinAbbreviation, 100);
        DbTerm = Limit(dbTerm, DbTerm, 100);
        CrTerm = Limit(crTerm, CrTerm, 100);
        Color1 = color1 ?? Color1;
        Color2 = color2 ?? Color2;
        AcceptCostAccount = acceptCostAccount ?? AcceptCostAccount;
        AutoPost = autoPost ?? AutoPost;
        Detailed = detailed ?? Detailed;
        DefaultAccountId = defaultAccountId ?? DefaultAccountId;
        BranchMask = branchMask ?? BranchMask;
        ShowDiscountGrid = showDiscountGrid ?? ShowDiscountGrid;
        CostForBothAccount = costForBothAccount ?? CostForBothAccount;
        MenuName = Limit(menuName, MenuName, 250);
        MenuLatinName = Limit(menuLatinName, MenuLatinName, 250);
        DefaultCurrencyId = defaultCurrencyId ?? DefaultCurrencyId;
        FixedAccount = fixedAccount ?? FixedAccount;
        FixedCurrency = fixedCurrency ?? FixedCurrency;
        DefaultBranchId = defaultBranchId ?? DefaultBranchId;
        FixedNumber = fixedNumber ?? FixedNumber;
        FixedBranch = fixedBranch ?? FixedBranch;
        FixedDate = fixedDate ?? FixedDate;
        IsStopDate = isStopDate ?? IsStopDate;
        StopDate = stopDate ?? StopDate;
        RepeatedPhrase = repeatedPhrase ?? RepeatedPhrase;
        ForceCostCenter = forceCostCenter ?? ForceCostCenter;
        IsUsingAddedValue = isUsingAddedValue ?? IsUsingAddedValue;
    }

    /// <summary>لكل عمود خاصية باسمه تبدأ بـ Field، قيمتها ترتيبه في شاشة السند، والصفر يعني أنه مخفي.</summary>
    private static readonly Dictionary<EntryColumn, PropertyInfo> ColumnProperties =
        Enum.GetValues<EntryColumn>().ToDictionary(c => c, c => typeof(JournalEntryType).GetProperty($"Field{c}")!);

    /// <summary>أعمدة شاشة السند الظاهرة، مرتبة كما تظهر.</summary>
    public IReadOnlyList<EntryColumn> GetColumns() =>
        [.. ColumnProperties.Select(p => (Column: p.Key, Position: (int)p.Value.GetValue(this)!))
            .Where(c => c.Position > 0).OrderBy(c => c.Position).Select(c => c.Column)];

    public void SetColumns(IReadOnlyList<EntryColumn> columns)
    {
        Ensure(columns.Distinct().Count() == columns.Count && columns.Contains(EntryColumn.AccountName),
            "EntryColumns", Messages.EntryColumnsInvalid, Name);
        var positions = columns.Select((c, i) => (c, i)).ToDictionary(c => c.c, c => c.i + 1);
        foreach (var (column, property) in ColumnProperties)
            property.SetValue(this, positions.GetValueOrDefault(column));
    }

    /// <summary>الحساب الافتراضي للسند حساب فرعي، أو توزيعي يوزع القيد مبلغه.</summary>
    public static void EnsureDefaultAccountUsable(Account account)
    {
        if (account.Type != AccountType.Distributive)
        {
            account.EnsureLeaf();
            account.EnsureAcceptsEntries();
        }
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0310", Messages.EntryTypeInUse, Name);
}
