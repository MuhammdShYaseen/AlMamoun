namespace AlMamoun.Contracts.DTOs.Reports;

/// <summary>هل يساوي رصيد حسابات المخزون قيمة البضاعة؟ يلزم الجرد المستمر.</summary>
public sealed record StockAccountCheckFilter
{
    /// <summary>حساب المخزون وما تحته.</summary>
    public required Guid AccountId { get; init; }
    /// <summary>إذا لم يُرسل فاليوم.</summary>
    public DateTime? To { get; init; }
    /// <summary>الوسطي المرجح الثابت بدل الوسطي المتحرك. تُفحص نهاية كل شهر بدل كل يوم.</summary>
    public bool UsesPeriodAverage { get; init; }
    public Guid? MaterialId { get; init; }
    public Guid? GroupId { get; init; }
    /// <summary>فرق لا يُعدّ خطأ.</summary>
    public decimal Tolerance { get; init; } = 0.01m;
}

/// <param name="Goods">قيمة البضاعة في نهاية اليوم.</param>
/// <param name="Accounts">رصيد الحسابات في نهايته.</param>
public sealed record StockAccountPoint(DateTime Date, decimal Goods, decimal Accounts)
{
    public decimal Difference => Goods - Accounts;
}

/// <param name="Movement">حركتها في أول يوم فيه فرق.</param>
public sealed record StockAccountMaterial(Guid MaterialId, string Code, string Name, string Unit, decimal Quantity, decimal Value, decimal Movement);

public sealed record StockAccountBalance(Guid AccountId, string Code, string Name, decimal Balance, decimal Movement);

/// <param name="FirstProblem">أول يوم فيه فرق، أو null إذا لم يوجد. القوائم في هذا اليوم.</param>
/// <param name="End">الحال في آخر المدة.</param>
public sealed record StockAccountCheck(
    StockAccountPoint? FirstProblem, StockAccountPoint End, IReadOnlyList<StockAccountMaterial> Materials, IReadOnlyList<StockAccountBalance> Accounts);
