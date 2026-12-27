namespace AlMamoun.Domain.Billing.Discounts;

/// <summary>بطاقة حسم لزبون. الجدول: DiscountCard000</summary>
public class DiscountCard : AggregateRoot, IBranchCard
{
    public int Number { get; private set; }  // Number (float)
    public string Code { get; private set; } = string.Empty;
    public Guid CardTypeId { get; private set; }  // Type
    public Guid CustomerId { get; private set; }  // CustomerGuid
    public DateTime StartDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;
    public Guid StatusId { get; private set; }  // State
    public string Notes { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public long BranchMask { get; private set; }
    public bool IsLocked { get; private set; }  // Locked
    public Guid BranchId { get; private set; }  // BranchGUID

    /// <summary>كلمة سر البطاقة كما كتبها البرنامج الأصلي. لا تُقرأ ولا تُعرض ولا تُعدّل من هنا.</summary>
    public string Password { get; private set; } = string.Empty;
    public decimal Point { get; private set; }

    /// <summary>الرقم التسلسلي للبطاقة: بطاقة الزبون الأحدث هي ذات الرقم الأكبر. المصدر: prcGetCustomerCardId.</summary>
    public int CardNumber { get; private set; }  // ID
    public decimal TotalBuy { get; private set; }
    public decimal TotalPoints { get; private set; }

    private DiscountCard() { }

    public DiscountCard(string code, int number, int cardNumber, Guid branchId)
    {
        Code = NotBlank(code, Code, 100);
        Number = number;
        CardNumber = cardNumber;
        BranchId = branchId;
        Security = 1;
    }

    public override string ToString() => Code;

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, Guid? cardTypeId = null, Guid? customerId = null, Guid? statusId = null, DateTime? startDate = null,
        DateTime? endDate = null, string? notes = null, Guid? branchId = null)
    {
        Code = NotBlank(code, Code, 100);
        CardTypeId = NotEmpty(cardTypeId ?? CardTypeId);
        CustomerId = NotEmpty(customerId ?? CustomerId);
        StatusId = NotEmpty(statusId ?? StatusId);
        StartDate = startDate ?? StartDate;
        EndDate = endDate ?? EndDate;
        Notes = Limit(notes, Notes, 100);
        BranchId = branchId ?? BranchId;
        Ensure(EndDate == NoDate || EndDate >= StartDate, "PeriodOrder", Messages.PeriodEndBeforeStart);
    }

    /// <summary>البطاقة المقفلة لا تعطي حسماً. المصدر: repChangeStateFromReport.</summary>
    public void SetLocked(bool isLocked) => IsLocked = isLocked;

    /// <summary>يزيد مشتريات البطاقة ونقاطها، أو ينقصها إذا كانت القيمة سالبة.</summary>
    public void AddLoyalty(decimal purchases, decimal points)
    {
        TotalBuy += purchases;
        TotalPoints += points;
    }

    /// <summary>لماذا لا تصلح البطاقة في هذا التاريخ، أو null إذا كانت تصلح.</summary>
    public DomainWarning? FindObstacle(DateTime date) =>
        IsLocked ? new DomainWarning("DiscountCardLocked", Id, Messages.DiscountCardLocked, Code)
        : (StartDate != NoDate && date.Date < StartDate.Date) || (EndDate != NoDate && date.Date > EndDate.Date)
            ? new DomainWarning("DiscountCardDate", Id, Messages.DiscountCardNotInDate, Code)
            : null;
}
