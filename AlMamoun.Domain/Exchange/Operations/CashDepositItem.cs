namespace AlMamoun.Domain.Exchange.Operations;

/// <summary>سطر إيداع. الجدول: TrnDepositDetail000</summary>
public class CashDepositItem : Entity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public int Number { get; private set; }
    public decimal Amount { get; private set; }
    public Guid AccountId { get; private set; }  // AccGuid
    public string Notes { get; private set; } = string.Empty;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(decimal? amount = null, Guid? accountId = null, string? notes = null)
    {
        Amount = amount ?? Amount;
        AccountId = accountId ?? AccountId;
        Notes = Limit(notes, Notes, 250);
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
