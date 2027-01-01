using System.ComponentModel.DataAnnotations;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.DTOs.Cheques;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Contracts.DTOs.Vouchers;

namespace AlMamoun.Contracts.DTOs.Printing;

// ── المستندات ───────────────────────────────────────────────────────────────

public sealed record PrintDocumentFilter
{
    public required PrintDocumentKind Kind { get; init; }
    /// <summary>نمط الفاتورة أو السند أو الورقة. مطلوب إلا للقيود.</summary>
    public Guid? TypeId { get; init; }
    public int? FromNumber { get; init; }
    public int? ToNumber { get; init; }
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
}

public sealed record PrintDocument(Guid Id, int Number, DateTime Date, string Name, bool IsPrinted);

public sealed record MarkPrintedRequest
{
    public required PrintDocumentKind Kind { get; init; }
    public required IReadOnlyList<Guid> Ids { get; init; }
}

/// <summary>المبالغ بعملة الفاتورة، لا بالعملة الأساسية.</summary>
public sealed record BillPrintTotals(decimal Total, decimal Discount, decimal Extra, decimal Vat, decimal NetTotal, decimal SalesTax, decimal FirstPayment);

/// <summary>قلم كما يُطبع: بوحدته وبعملة الفاتورة. السعر شامل الضريبة إذا كان نظام النمط كذلك. بقية حقول البطاقة من materials/{id}.</summary>
public sealed record BillPrintLine
{
    public required int Number { get; init; }
    public required Guid MaterialId { get; init; }
    public required string MaterialCode { get; init; }
    public required string MaterialName { get; init; }
    public required string MaterialLatinName { get; init; }
    public required string Barcode { get; init; }
    public required string Specification { get; init; }
    public required string UnitName { get; init; }
    public required decimal Quantity { get; init; }
    public required decimal BonusQuantity { get; init; }
    public required decimal Price { get; init; }
    public required decimal LineTotal { get; init; }
    public required decimal Discount { get; init; }
    public required decimal Extra { get; init; }
    public required decimal BonusDiscount { get; init; }
    public required decimal VatRatio { get; init; }
    public required decimal Vat { get; init; }
    public required string StoreName { get; init; }
    public required string CostCenterName { get; init; }
    public required string Class { get; init; }
    public required string Notes { get; init; }
    public required DateTime? ExpireDate { get; init; }
    public required DateTime? ProductionDate { get; init; }
    public required decimal Length { get; init; }
    public required decimal Width { get; init; }
    public required decimal Height { get; init; }
    public required decimal Count { get; init; }
    public required IReadOnlyList<string> SerialNumbers { get; init; }
    /// <summary>الموجود الآن في مستودع الفاتورة، بالوحدة الأولى.</summary>
    public required decimal QuantityInStore { get; init; }
    public required decimal TotalQuantity { get; init; }
}

/// <param name="Balance">رصيد حسابه الآن بالعملة الأساسية: موجب إذا كان مديناً. null إذا لم يكن له حساب أو لا يراه المستخدم.</param>
/// <param name="LastBillDate">تاريخ آخر فاتورة له.</param>
public sealed record BillPrintCustomer(
    Guid Id, string Name, string LatinName, string Address, string Country, string City, string Area, string Street, string Phone1, string Phone2, string Mobile,
    string Fax, string Email, string PostBox, string ZipCode, string Notes, string Barcode, decimal? Balance, DateTime? LastBillDate);

public sealed record BillPrintStore(string Code, string Name, string LatinName, string Address, string Keeper, string Notes);

/// <summary>حسم أو إضافة على الفاتورة كلها، بعملته.</summary>
public sealed record BillPrintAdjustment(
    string AccountCode, string AccountName, decimal Discount, decimal Extra, string CurrencyName, decimal CurrencyRate, string CostCenterName, string ContraAccountName, string Notes);

/// <param name="Bill">الفاتورة كما في bills/{id}، ومبالغها بالعملة الأساسية.</param>
/// <param name="AmountInWords">الصافي كتابةً بعملة الفاتورة.</param>
public sealed record BillPrintData(
    BillResponse Bill, string TypeAbbreviation, string CurrencyName, BillPrintTotals Totals, string AmountInWords, BillPrintStore Store, string CostCenterName,
    BillPrintCustomer? Customer, IReadOnlyList<BillPrintLine> Lines, IReadOnlyList<BillPrintAdjustment> Adjustments);

/// <summary>سطر كما يُطبع: المبلغ بعملة السطر.</summary>
public sealed record EntryPrintLine(
    int Number, string AccountCode, string AccountName, decimal Debit, decimal Credit, string CostCenterName, string CurrencyName, decimal CurrencyRate, string Notes,
    string Class, DateTime Date, string ContraAccountCode, string ContraAccountName);

/// <param name="Total">المجموع بعملة القيد.</param>
public sealed record EntryPrintData(
    Guid Id, int Number, DateTime Date, string Notes, string CurrencyName, decimal CurrencyRate, decimal Total, string AmountInWords, IReadOnlyList<EntryPrintLine> Lines);

/// <param name="Entry">أسطر السند التي تظهر في عمودي نمطه، دون أسطر الحساب الرئيسي.</param>
public sealed record VoucherPrintData(VoucherResponse Voucher, string AccountCode, string AccountName, EntryPrintData Entry);

/// <param name="Value">القيمة بعملة الورقة.</param>
public sealed record ChequePrintData(ChequeResponse Cheque, string CurrencyName, decimal Value, string AmountInWords, string AccountCode, string AccountName);

public sealed record AmountInWordsResponse(string Text);

// ── اللصاقات ────────────────────────────────────────────────────────────────

public sealed record LabelRequest
{
    public LabelSource Source { get; init; }
    /// <summary>إذا لم تُرسل: كل المواد التي يراها المستخدم.</summary>
    public Guid? MaterialId { get; init; }
    public Guid? GroupId { get; init; }
    /// <summary>حساب الزبائن: هو وما تحته. إذا لم يُرسل فكل الزبائن.</summary>
    public Guid? AccountId { get; init; }
    public Guid? BillTypeId { get; init; }
    public int? BillNumber { get; init; }
    /// <summary>شرط محفوظ على المواد. لا يعمل مع الزبائن.</summary>
    public Guid? MaterialConditionId { get; init; }
    public LabelUnit Unit { get; init; }
    /// <summary>عدد اللصاقات لكل مادة أو زبون. للفاتورة: صفر يعني كمية القلم وهداياه.</summary>
    [Range(0, 10000)] public int Count { get; init; }
    public bool IncludeInStock { get; init; } = true;
    public bool IncludeOutOfStock { get; init; } = true;
    public bool IncludeNegative { get; init; } = true;
    /// <summary>الورق، لحساب عدد الصفحات.</summary>
    public Guid? PaperId { get; init; }
    /// <summary>موضع أول لصاقة على الورقة، لورقة استُعمل بعضها.</summary>
    [Range(1, 10000)] public int StartAt { get; init; } = 1;
}

/// <summary>مادة كما تظهر على اللصاقة. الباركود والوحدة والأسعار للوحدة المطلوبة.</summary>
public sealed record LabelMaterial(
    Guid Id, string Code, string Name, string LatinName, string GroupName, string Barcode, string UnitName, MaterialPrices Prices,
    string CurrencyName, string Specification, string Origin, string Company, string Position, string Dimensions, string Color, string Provenance,
    string Quality, string Model, decimal Quantity, Guid PictureId);

public sealed record LabelCustomer(Guid Id, string Name, string LatinName, string Address, string City, string Phone1, string Mobile, string Barcode, Guid PictureId);

/// <param name="Price">سعر الوحدة بعملة الفاتورة. صفر لمن لا يرى أسعار النمط.</param>
public sealed record LabelBillLine(
    Guid BillId, int BillNumber, DateTime Date, string CustomerName, int Number, decimal Price, DateTime? ExpireDate, DateTime? ProductionDate, string Class, string Notes, string SerialNumber);

/// <param name="Count">كم لصاقة منها متتالية.</param>
public sealed record LabelLine(int Count, LabelMaterial? Material, LabelCustomer? Customer, LabelBillLine? Bill);

/// <param name="FractionalLines">أقلام كميتها فيها كسر في الوحدة المطلوبة: يُؤخذ عددها الصحيح وحده.</param>
/// <param name="Pages">null إذا لم يُرسل الورق.</param>
public sealed record LabelsResponse(IReadOnlyList<LabelLine> Labels, int Total, int FractionalLines, int? Pages);
