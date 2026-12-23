namespace AlMamoun.Domain.Exchange.Transfers;

/// <summary>حد حوالات. الجدول: TransferConditions000</summary>
public class TransferLimit : AggregateRoot
{
    public int Number { get; private set; }
    public DateTime FromDate { get; private set; } = NoDate;
    public DateTime ToDate { get; private set; } = NoDate;
    public decimal Amount { get; private set; }
    public decimal TotalAmount { get; private set; }  // SumAmount
    public int TotalCount { get; private set; }  // TotalCnt
    public Guid BranchId { get; private set; }  // BranchGuid
    public Guid CenterId { get; private set; }  // CenterGuid
    public int AppliesTo { get; private set; }  // TransferType

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, DateTime? fromDate = null, DateTime? toDate = null, decimal? amount = null,
        decimal? totalAmount = null, int? totalCount = null, Guid? branchId = null, Guid? centerId = null,
        int? appliesTo = null)
    {
        Number = number ?? Number;
        FromDate = fromDate ?? FromDate;
        ToDate = toDate ?? ToDate;
        Amount = amount ?? Amount;
        TotalAmount = totalAmount ?? TotalAmount;
        TotalCount = totalCount ?? TotalCount;
        BranchId = branchId ?? BranchId;
        CenterId = centerId ?? CenterId;
        AppliesTo = appliesTo ?? AppliesTo;
    }

    /// <summary>القيمة صفر في أي حد تعني: بلا حد. المصدر: trgTrnTransferVoucher_CheckConditions.</summary>
    /// <param name="amount">مبلغ الحوالة الحالية.</param>
    /// <param name="dayTotal">مجموع حوالات اليوم مع الحالية.</param>
    /// <param name="dayCount">عدد حوالات اليوم مع الحالية.</param>
    public void EnsureAllows(decimal amount, decimal dayTotal, int dayCount)
    {
        Ensure(Amount == 0 || amount <= Amount, "MamE0175", Messages.TransferAmountOverLimit, amount, Amount);
        Ensure(TotalAmount == 0 || dayTotal <= TotalAmount, "MamE0176", Messages.TransferDayTotalOverLimit, dayTotal, TotalAmount);
        Ensure(TotalCount == 0 || dayCount <= TotalCount, "MamE0177", Messages.TransferDayCountOverLimit, dayCount, TotalCount);
    }

    /// <summary>هل يسري الحد في هذا التاريخ؟ تاريخ النهاية NoDate يعني: دون نهاية.</summary>
    public bool IsEffectiveOn(DateTime date) => date >= FromDate && (ToDate == NoDate || date <= ToDate);
}
