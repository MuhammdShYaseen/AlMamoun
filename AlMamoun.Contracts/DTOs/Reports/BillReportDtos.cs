using AlMamoun.Contracts.DTOs.Bills;

namespace AlMamoun.Contracts.DTOs.Reports;

// ── الضريبة ──────────────────────────────────────────────────────────────────

/// <summary>ضريبة الفواتير. إذا لم تُرسل أنماط ففواتير المستخدم كلها، دون أنماط النظام والمناقلات.</summary>
public sealed record VatFilter : StockReportFilter
{
    /// <summary>الأقلام التي عليها ضريبة.</summary>
    public bool IncludeTaxed { get; init; } = true;
    /// <summary>الأقلام التي لا ضريبة عليها.</summary>
    public bool IncludeUntaxed { get; init; } = true;
    /// <summary>مجاميع حسب أي أبعاد، مثل الزبون أو مركز الكلفة أو اليوم أو النمط.</summary>
    public IReadOnlyList<StockDimension>? By { get; init; }
}

/// <summary>كل الأرقام للأقلام المختارة.</summary>
/// <param name="Value">قبل الحسم والإضافة.</param>
/// <param name="TaxableValue">ما حُسبت عليه الضريبة: بعد الحسم والإضافة أو قبلهما حسب نمط الفاتورة.</param>
public sealed record VatTotals(decimal Value, decimal Discount, decimal Extra, decimal Vat, decimal TaxableValue)
{
    public decimal Net => Value - Discount + Extra + Vat;
}

public sealed record VatBillRow(
    Guid BillId, int Number, Guid BillTypeId, string BillTypeName, DateTime Date, bool IsInput, Guid CustomerId, string CustomerName, Guid CostCenterId, string CostCenterName,
    long SalesmanNumber, long VendorNumber, string Notes, VatTotals Totals);

public sealed record VatGroupRow(IReadOnlyList<StockKey> Keys, VatTotals In, VatTotals Out);

/// <param name="In">فواتير الإدخال: ضريبة المدخلات.</param>
/// <param name="Out">فواتير الإخراج: ضريبة المخرجات.</param>
public sealed record VatReport(IReadOnlyList<VatBillRow> Bills, IReadOnlyList<VatGroupRow> Groups, VatTotals In, VatTotals Out)
{
    /// <summary>الموجب مستحق للضريبة، والسالب مسترد منها.</summary>
    public decimal Payable => Out.Vat - In.Vat;
}

/// <param name="Line">سطر الحساب دون الضريبة.</param>
/// <param name="Amount">مدين ناقص دائن.</param>
/// <param name="Tax">ما سُجّل من هذا السطر على حساب الضريبة.</param>
public sealed record VoucherTaxRow(ReportLine Line, decimal Amount, decimal Tax)
{
    public decimal Total => Amount + Tax;
}

public sealed record VoucherTaxReport(IReadOnlyList<VoucherTaxRow> Rows, decimal Amount, decimal Tax)
{
    public decimal Total => Amount + Tax;
}

// ── الهدايا ──────────────────────────────────────────────────────────────────

public sealed record BonusFilter : StockReportFilter
{
    public LinePricing Pricing { get; init; }
    /// <summary>مع MaterialPrice.</summary>
    public InventoryPriceMethod Method { get; init; }
    /// <summary>مجاميع حسب أي أبعاد، مثل الزبون أو المجموعة.</summary>
    public IReadOnlyList<StockDimension>? By { get; init; }
    public bool RollUp { get; init; }
}

/// <param name="Line">القلم، والهدية في Bonus منه.</param>
/// <param name="Price">سعر وحدة الهدية، بوحدة التقرير وعملته.</param>
public sealed record BonusRow(MaterialMoveRow Line, decimal Price)
{
    public decimal Value => Line.Bonus * Price;
}

/// <summary>هدايا الإخراج ناقص هدايا الإدخال.</summary>
public sealed record BonusGroupRow(IReadOnlyList<StockKey> Keys, string Unit, decimal Quantity, decimal Value);

/// <param name="GivenValue">هدايا فواتير الإخراج.</param>
/// <param name="ReceivedValue">هدايا فواتير الإدخال.</param>
public sealed record BonusReport(IReadOnlyList<BonusRow> Rows, IReadOnlyList<BonusGroupRow> Groups, decimal GivenValue, decimal ReceivedValue);

// ── الاعتمادات والفواتير المرتبطة ────────────────────────────────────────────

/// <param name="Details">المبالغ بالعملة الأساسية، كشاشة الفاتورة.</param>
public sealed record LetterCostRow(DateTime Date, Guid BillTypeId, string BillTypeName, Guid CustomerId, string CustomerName, LetterOfCreditBillDetails Details);

public sealed record LetterCostTotal(Guid FieldId, string FieldName, decimal Value);

public sealed record LetterCostReport(IReadOnlyList<LetterCostRow> Bills, IReadOnlyList<LetterCostTotal> Totals);

public sealed record RelatedBillsFilter
{
    public Guid? BillTypeId { get; init; }
    public int? Number { get; init; }
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public Guid? BranchId { get; init; }
    /// <summary>جزء من بيان الفاتورة.</summary>
    public string? NotesContain { get; init; }
}

/// <param name="Related">المرتبطة بها، من أي طرف كان الربط.</param>
public sealed record RelatedBillsRow(BillSummary Bill, string BillTypeName, IReadOnlyList<RelatedBillRow> Related);

public sealed record RelatedBillRow(BillSummary Bill, string BillTypeName);

// ── مطابقة القيود ────────────────────────────────────────────────────────────

/// <summary>هل سُجّل في قيد كل فاتورة ما يجب أن يُسجّل؟ النمط الذي لا يسجّل على الحساب المطلوب لا يدخل، مثل حساب الكلفة في نمط ليس جرده مستمراً.</summary>
public sealed record BillEntryCheckFilter : StockReportFilter
{
    public CheckedAccount Account { get; init; }
    /// <summary>السعر الذي تُحسب به القيمة. إذا لم يُرسل: سعر الفاتورة لحساب المواد، والكلفة عند الترحيل للحسابين الآخرين.</summary>
    public LinePricing? Pricing { get; init; }
    /// <summary>مع MaterialPrice.</summary>
    public InventoryPriceMethod Method { get; init; }
    /// <summary>الفواتير التي فيها فرق وحدها.</summary>
    public bool OnlyDifferent { get; init; } = true;
}

/// <summary>كل أقلام المادة في الفاتورة معاً.</summary>
/// <param name="Quantity">بوحدة التقرير: الهدايا لحسابها، والكمية لغيره.</param>
/// <param name="Expected">الكمية في السعر.</param>
/// <param name="Entered">ما سُجّل لها على الحساب، أو null في القيد المختصر لأنه لا يفصل الأقلام.</param>
public sealed record BillEntryCheckItem(
    Guid MaterialId, string Code, string Name, string Unit, Guid AccountId, string AccountName, decimal Quantity, decimal Price, decimal Expected, decimal? Entered)
{
    public decimal? Difference => Expected - Entered;
}

/// <param name="IsDetailed">القيد يفصل الأقلام. القيد المختصر يُطابق مجموعه وحده.</param>
public sealed record BillEntryCheckRow(
    Guid BillId, int Number, Guid BillTypeId, string BillTypeName, DateTime Date, bool HasEntry, bool IsDetailed, decimal Expected, decimal Entered,
    IReadOnlyList<BillEntryCheckItem> Items)
{
    public decimal Difference => Expected - Entered;
}
