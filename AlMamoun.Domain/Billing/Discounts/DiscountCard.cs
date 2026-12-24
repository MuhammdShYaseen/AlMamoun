namespace AlMamoun.Domain.Billing.Discounts;

/// <summary>بطاقة حسم لزبون. الجدول: DiscountCard000</summary>
public class DiscountCard : AggregateRoot, IBranchCard
{
    public int Number { get; private set; }  // Number (float)
    public string Code { get; private set; } = string.Empty;
    public Guid Type { get; private set; }
    public Guid CustomerId { get; private set; }  // CustomerGuid
    public DateTime StartDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;
    public Guid State { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public long BranchMask { get; private set; }
    public int Locked { get; private set; }
    public Guid BranchId { get; private set; }  // BranchGUID
    public string Password { get; private set; } = string.Empty;
    public decimal Point { get; private set; }
    public int CardNumber { get; private set; }  // ID
    public decimal TotalBuy { get; private set; }
    public decimal TotalPoints { get; private set; }

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? code = null, Guid? type = null, Guid? customerId = null,
        DateTime? startDate = null, DateTime? endDate = null, Guid? state = null, string? notes = null,
        int? security = null, long? branchMask = null, int? locked = null, Guid? branchId = null,
        string? password = null, decimal? point = null, int? cardNumber = null, decimal? totalBuy = null,
        decimal? totalPoints = null)
    {
        Number = number ?? Number;
        Code = Limit(code, Code, 100);
        Type = type ?? Type;
        CustomerId = customerId ?? CustomerId;
        StartDate = startDate ?? StartDate;
        EndDate = endDate ?? EndDate;
        State = state ?? State;
        Notes = Limit(notes, Notes, 100);
        Security = security ?? Security;
        BranchMask = branchMask ?? BranchMask;
        Locked = locked ?? Locked;
        BranchId = branchId ?? BranchId;
        Password = Limit(password, Password, 250);
        Point = point ?? Point;
        CardNumber = cardNumber ?? CardNumber;
        TotalBuy = totalBuy ?? TotalBuy;
        TotalPoints = totalPoints ?? TotalPoints;
    }
}
