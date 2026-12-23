namespace AlMamoun.Domain.Offers;

/// <summary>ميزانية العرض لفترة. الجدول: SOPeriodBudgetItem000</summary>
public class SpecialOfferPeriodBudget : AggregateRoot
{
    public int Number { get; private set; }
    public Guid SpecialOfferId { get; private set; }  // SpecialOfferGuid
    public Guid PeriodId { get; private set; }  // PeriodGuid
    public decimal Budget { get; private set; }

    private SpecialOfferPeriodBudget() { }

    public SpecialOfferPeriodBudget(Guid specialOfferId, Guid periodId)
    {
        SpecialOfferId = NotEmpty(specialOfferId);
        PeriodId = NotEmpty(periodId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, decimal? budget = null)
    {
        Number = number ?? Number;
        Budget = budget ?? Budget;
    }
}
