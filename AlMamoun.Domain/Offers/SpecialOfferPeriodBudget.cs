namespace AlMamoun.Domain.Offers;

/// <summary>ميزانية العرض لفترة. الجدول: SOPeriodBudgetItem000</summary>
public class SpecialOfferPeriodBudget : Entity
{
    public int Number { get; private set; }
    public Guid SpecialOfferId { get; private set; }  // SpecialOfferGuid
    public Guid PeriodId { get; private set; }  // PeriodGuid
    public decimal Budget { get; private set; }

    private SpecialOfferPeriodBudget() { }

    public SpecialOfferPeriodBudget(Guid periodId)
    {
        PeriodId = NotEmpty(periodId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? periodId = null, decimal? budget = null)
    {
        PeriodId = NotEmpty(periodId ?? PeriodId);
        Budget = budget ?? Budget;
        Ensure(Budget >= 0, "OfferQuantity", Messages.OfferQuantityInvalid);
    }

    internal void AttachTo(Guid parentId, int number)
    {
        SpecialOfferId = parentId;
        Number = number;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE1065", Messages.OfferItemInUse);
}
