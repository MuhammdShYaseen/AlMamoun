using AlMamoun.Domain.Accounting.Accounts;

namespace AlMamoun.Domain.Accounting.Allotments;

/// <summary>مبلغ موزّع بالتساوي على أشهر، ولكل شهر سطران في قيده. الجدول: Allocations000</summary>
public class Allocation : Entity
{
    public Guid AllotmentId { get; private set; }  // AllotmentGuid
    /// <summary>الحساب الدائن: المصروف المدفوع مقدماً، أو الإيراد إذا كان المبلغ إيراداً مقبوضاً مقدماً.</summary>
    public Guid CreditAccountId { get; private set; }  // AccountGuid
    public decimal Total { get; private set; }
    /// <summary>الحساب المدين: المصروف نفسه، أو الإيراد المؤجل.</summary>
    public Guid DebitAccountId { get; private set; }  // CounterAccountGuid
    public int PaymentsCount { get; private set; }
    /// <summary>حصة الشهر دون تقريب، فيبقى مجموع الأشهر مساوياً للمبلغ.</summary>
    public decimal MonthPortion { get; private set; }
    public DateTime FromMonth { get; private set; } = NoDate;
    public DateTime ToMonth { get; private set; } = NoDate;
    public Guid BranchId { get; private set; }  // BranchGuid
    public string BranchName { get; private set; } = string.Empty;
    /// <summary>1 إذا وُلّد له قيد شهر أو أكثر.</summary>
    public int EntryGenerated { get; private set; }  // EntryGenrated
    public long BranchMask { get; private set; }
    public int RowState { get; private set; }
    public int AllocNumber { get; private set; }

    private Allocation() { }

    /// <param name="from">أي يوم في الشهر الأول.</param>
    /// <param name="to">أي يوم في الشهر الأخير.</param>
    public Allocation(Account credit, Account debit, decimal total, DateTime from, DateTime to)
    {
        credit.EnsureAcceptsEntries();
        debit.EnsureAcceptsEntries();
        Ensure(credit.Id != debit.Id, "AllocationAccounts", Messages.AllocationAccountsSame, credit);
        Ensure(total > 0, "AllocationTotal", Messages.AllocationTotalInvalid);
        var (first, last) = (FirstDay(from), FirstDay(to));
        Ensure(first <= last, "Period", Messages.PeriodEndBeforeStart);
        CreditAccountId = credit.Id;
        DebitAccountId = debit.Id;
        Total = total;
        FromMonth = first;
        ToMonth = last.AddMonths(1).AddDays(-1);
        PaymentsCount = (last.Year - first.Year) * 12 + last.Month - first.Month + 1;
        MonthPortion = total / PaymentsCount;
    }

    public static DateTime FirstDay(DateTime date) => new(date.Year, date.Month, 1);

    public bool IsGenerated => EntryGenerated != 0;

    /// <summary>الشهر كله داخل مدة السطر. المصدر: prcGenerateAllocations.</summary>
    /// <param name="month">أول يوم في الشهر.</param>
    public bool Covers(DateTime month) => FromMonth.Date <= month && ToMonth.Date >= month.AddMonths(1).AddDays(-1);

    internal void MarkGenerated(bool isGenerated) => EntryGenerated = isGenerated ? 1 : 0;

    internal void AttachTo(Guid allotmentId, int number)
    {
        AllotmentId = allotmentId;
        AllocNumber = number;
    }

    /// <summary>السطر الذي وُلّدت قيوده لا يتغير، وإلا خالفته قيوده.</summary>
    internal void EnsureNotGenerated() =>
        Ensure(!IsGenerated, "AllocationGenerated", Messages.AllocationHasEntries, AllocNumber);

    internal void ChangeTo(Allocation other)
    {
        if ((CreditAccountId, DebitAccountId, Total, FromMonth.Date, ToMonth.Date)
            == (other.CreditAccountId, other.DebitAccountId, other.Total, other.FromMonth, other.ToMonth))
            return;
        EnsureNotGenerated();
        CreditAccountId = other.CreditAccountId;
        DebitAccountId = other.DebitAccountId;
        Total = other.Total;
        FromMonth = other.FromMonth;
        ToMonth = other.ToMonth;
        PaymentsCount = other.PaymentsCount;
        MonthPortion = other.MonthPortion;
    }
}
