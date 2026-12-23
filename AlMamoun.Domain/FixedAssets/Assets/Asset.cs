namespace AlMamoun.Domain.FixedAssets.Assets;

/// <summary>أصل ثابت. الجدول: as000</summary>
public class Asset : CardEntity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public int CalculationType { get; private set; }  // CalcType
    public decimal LifeExpectancy { get; private set; }  // LifeExp
    public Guid AccountId { get; private set; }  // AccGUID
    public Guid DepreciationAccountId { get; private set; }  // DepAccGUID
    public Guid AccumulatedDepreciationAccountId { get; private set; }  // AccuDepAccGUID
    public string Spec { get; private set; } = string.Empty;
    public string Notes { get; private set; } = string.Empty;
    public Guid ExpensesAccountId { get; private set; }  // ExpensesAccGUID
    public Guid RevaluationAccountId { get; private set; }  // RevaluationAccGUID
    public Guid CapitalProfitAccountId { get; private set; }  // CapitalProfitAccGUID
    public Guid CapitalLossAccountId { get; private set; }  // CapitalLossAccGUID

    private Asset() { }

    public Asset(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        Guid? parentId = null, Guid? currencyId = null, decimal? currencyRate = null, int? calculationType = null,
        decimal? lifeExpectancy = null, Guid? accountId = null, Guid? depreciationAccountId = null,
        Guid? accumulatedDepreciationAccountId = null, string? spec = null, string? notes = null,
        Guid? expensesAccountId = null, Guid? revaluationAccountId = null, Guid? capitalProfitAccountId = null,
        Guid? capitalLossAccountId = null)
    {
        SetCard(code, name, latinName, number, security);
        ParentId = parentId ?? ParentId;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        CalculationType = calculationType ?? CalculationType;
        LifeExpectancy = lifeExpectancy ?? LifeExpectancy;
        AccountId = accountId ?? AccountId;
        DepreciationAccountId = depreciationAccountId ?? DepreciationAccountId;
        AccumulatedDepreciationAccountId = accumulatedDepreciationAccountId ?? AccumulatedDepreciationAccountId;
        Spec = Limit(spec, Spec, 250);
        Notes = Limit(notes, Notes, 250);
        ExpensesAccountId = expensesAccountId ?? ExpensesAccountId;
        RevaluationAccountId = revaluationAccountId ?? RevaluationAccountId;
        CapitalProfitAccountId = capitalProfitAccountId ?? CapitalProfitAccountId;
        CapitalLossAccountId = capitalLossAccountId ?? CapitalLossAccountId;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0120", Messages.AssetInUse);
}
