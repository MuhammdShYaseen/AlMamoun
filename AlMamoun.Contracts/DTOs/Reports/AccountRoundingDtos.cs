namespace AlMamoun.Contracts.DTOs.Reports;

/// <summary>الأرصدة التي تُقرّب أو تُصفّر، من كل القيود المرحّلة حتى Until.</summary>
public record AccountRoundingFilter
{
    /// <summary>إذا لم يُرسل فاليوم. وهو تاريخ القيد أيضاً.</summary>
    public DateTime? Until { get; init; }
    public Guid? AccountId { get; init; }
    /// <summary>كل الحسابات الفرعية، لا حسابات الزبائن وحدها.</summary>
    public bool AllAccounts { get; init; }
    public Guid? CustomerConditionId { get; init; }
    /// <summary>عملة الأرصدة والقيد. إذا لم تُرسل فالأساسية.</summary>
    public Guid? CurrencyId { get; init; }
    /// <summary>الحسابات التي عملة بطاقتها هي عملة الأرصدة.</summary>
    public bool OwnCurrencyOnly { get; init; }
    /// <summary>المركز وما تحته.</summary>
    public Guid? CostCenterId { get; init; }
    /// <summary>رصيد كل مركز كلفة وحده، ويُسجّل فرقه عليه.</summary>
    public bool PerCostCenter { get; init; } = true;
    /// <summary>إذا لم يُرسل فالفرع الافتراضي، إذا كان في الملف فروع.</summary>
    public Guid? BranchId { get; init; }
    public BalanceSide Side { get; init; }

    public RoundingOperation Operation { get; init; } = RoundingOperation.Round;
    /// <summary>مع Round: يصير الرصيد أحد مضاعفاته. ومع Settle: الحد الذي يُصفَّر ما لا يتجاوزه.</summary>
    public decimal Amount { get; init; }
    public RoundingDirection Direction { get; init; }
}

/// <summary>رصيد يتغير.</summary>
public sealed record AccountRoundingRow(
    Guid AccountId, string AccountCode, string AccountName, Guid CustomerId, string CustomerName, Guid CostCenterId, string CostCenterName, decimal Balance, decimal NewBalance)
{
    /// <summary>ما يُضاف إلى الرصيد: الموجب مدين والسالب دائن.</summary>
    public decimal Difference => NewBalance - Balance;
}

/// <summary>قيد يسجّل الفروق نفسها التي في المعاينة.</summary>
public sealed record RoundingEntryRequest : AccountRoundingFilter
{
    /// <summary>الحساب الذي تُسجّل عليه الفروق.</summary>
    public required Guid ContraAccountId { get; init; }
    /// <summary>سطر مقابل لكل حساب، بدل سطر واحد لمجموعها.</summary>
    public bool ContraPerAccount { get; init; }
    public string? Notes { get; init; }
    public bool Post { get; init; } = true;
}
