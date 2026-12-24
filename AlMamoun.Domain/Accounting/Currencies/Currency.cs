namespace AlMamoun.Domain.Accounting.Currencies;

/// <summary>عملة. الجدول: my000</summary>
public class Currency : CardEntity, IBranchCard
{
    public decimal Rate { get; private set; }  // CurrencyVal
    public string PartName { get; private set; } = string.Empty;
    public int PartPrecision { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public string LatinPartName { get; private set; } = string.Empty;
    public long BranchMask { get; private set; }  // branchMask

    private Currency() { }

    public Currency(string code, string name)
    {
        SetCard(code, name);
    }

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        decimal? rate = null, string? partName = null, int? partPrecision = null, DateTime? date = null,
        string? latinPartName = null, long? branchMask = null)
    {
        SetCard(code, name, latinName, number, security);
        Rate = rate ?? Rate;
        PartName = Limit(partName, PartName, 250);
        PartPrecision = partPrecision ?? PartPrecision;
        Date = date ?? Date;
        LatinPartName = Limit(latinPartName, LatinPartName, 250);
        BranchMask = branchMask ?? BranchMask;
        EnsureBaseRate(Rate);
    }

    /// <summary>العملة الأساسية رقمها 1، وكل المبالغ مخزّنة بها، فسعرها ثابت. المصدر: prcCheckDB_ac_Fields.</summary>
    public bool IsBase => Number == 1;

    public void EnsureBaseRate(decimal rate) =>
        Ensure(!IsBase || rate == 1, "CurrencyRate", Messages.BaseCurrencyRateFixed, this);
}
