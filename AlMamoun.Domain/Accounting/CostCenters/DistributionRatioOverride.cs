namespace AlMamoun.Domain.Accounting.CostCenters;

/// <summary>نسبة توزيع معدّلة لقيد أو مستند بعينه. الجدول: AccCostNewRatio000</summary>
public class DistributionRatioOverride : AggregateRoot
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid DistributiveId { get; private set; }  // PrimaryGUID
    public Guid ItemId { get; private set; }  // SonGUID
    public decimal Ratio { get; private set; }
    public string ControlDbColumn { get; private set; } = string.Empty;
    public int EntryRelation { get; private set; }  // Entry_Rel
    public int Debit { get; private set; }
    public int Number { get; private set; }

    private DistributionRatioOverride() { }

    public DistributionRatioOverride(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>اسم الحقل كما يُخزّن في ControlDbColumn. سطر الحسميات يُخزّن برقمه.</summary>
    /// <param name="adjustmentNumber">رقم سطر الحسميات، ويبدأ من 0.</param>
    public static string ColumnOf(DistributionField field, int adjustmentNumber = 0) => field switch
    {
        DistributionField.BillMaterialAccount => "MatAccGUID",
        DistributionField.BillCostCenter => "DefCostGUID",
        DistributionField.BillAdjustmentAccount => adjustmentNumber.ToString(),
        DistributionField.BillTypeMaterialAccount => "DefBillAccGUID",
        DistributionField.ChequeAccount => "AccountGUID",
        DistributionField.ChequePortfolioAccount => "Account2GUID",
        DistributionField.ChequeCostCenter => "Cost1GUID",
        DistributionField.ChequePortfolioCostCenter => "Cost2GUID",
        _ => throw new ArgumentOutOfRangeException(nameof(field))
    };

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? distributiveId = null, Guid? itemId = null, decimal? ratio = null, string? controlDbColumn = null,
        int? entryRelation = null, int? debit = null, int? number = null)
    {
        DistributiveId = distributiveId ?? DistributiveId;
        ItemId = itemId ?? ItemId;
        Ratio = ratio ?? Ratio;
        ControlDbColumn = Limit(controlDbColumn, ControlDbColumn, 250);
        EntryRelation = entryRelation ?? EntryRelation;
        Debit = debit ?? Debit;
        Number = number ?? Number;
    }
}
