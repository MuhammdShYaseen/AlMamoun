namespace AlMamoun.Domain.Exchange.Currencies;

/// <summary>حساب في التقييم. الجدول: TrnAccountsEvlDetail000</summary>
public class CurrencyRevaluationItem : Entity
{
    public Guid ParentId { get; private set; }  // ParentGuid
    public int Number { get; private set; }
    public Guid AccountId { get; private set; }  // AccountGuid
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public decimal Balance { get; private set; }
    public decimal EquivalentBalance { get; private set; }  // EquivilantBalance
    public decimal AccountCurrencyRate { get; private set; }  // AccCurrencyVal
    public decimal EqBalanceInDiffCurrency { get; private set; }  // EqBalInDiffCurr
    public string Notes { get; private set; } = string.Empty;
    public decimal EvaluatedValue { get; private set; }  // EvaluatedVal
    public decimal EqEvaluationBalance { get; private set; }  // EqEvlBalance

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? accountId = null, Guid? currencyId = null, decimal? balance = null, decimal? equivalentBalance = null,
        decimal? accountCurrencyRate = null, decimal? eqBalanceInDiffCurrency = null, string? notes = null,
        decimal? evaluatedValue = null, decimal? eqEvaluationBalance = null)
    {
        AccountId = accountId ?? AccountId;
        CurrencyId = currencyId ?? CurrencyId;
        Balance = balance ?? Balance;
        EquivalentBalance = equivalentBalance ?? EquivalentBalance;
        AccountCurrencyRate = accountCurrencyRate ?? AccountCurrencyRate;
        EqBalanceInDiffCurrency = eqBalanceInDiffCurrency ?? EqBalanceInDiffCurrency;
        Notes = Limit(notes, Notes, 250);
        EvaluatedValue = evaluatedValue ?? EvaluatedValue;
        EqEvaluationBalance = eqEvaluationBalance ?? EqEvaluationBalance;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
