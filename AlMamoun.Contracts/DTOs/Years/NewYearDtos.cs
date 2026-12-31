using System.ComponentModel.DataAnnotations;
using AlMamoun.Contracts.DTOs.Closing;
using AlMamoun.Contracts.DTOs.Files;

namespace AlMamoun.Contracts.DTOs.Years;

/// <summary>إنشاء ملف سنة جديدة من الملف الحالي. الملف الحالي يُقرأ فقط ولا يتغير.</summary>
public sealed record NewYearRequest
{
    /// <summary>اسم قاعدة البيانات الجديدة على السيرفر نفسه. حروف وأرقام و _ فقط.</summary>
    [Required]
    public required string DatabaseName { get; init; }
    /// <summary>آخر يوم في السنة المنتهية. إذا لم يُرسل فهو نهاية المدة المالية في إعدادات الملف.</summary>
    public DateTime? PeriodEnd { get; init; }
    /// <summary>آخر يوم في السنة الجديدة. إذا لم يُرسل فبعد سنة كاملة.</summary>
    public DateTime? NewPeriodEnd { get; init; }

    /// <summary>
    /// الحسابات الختامية التي لا تُنقل أرصدتها، مثل الأرباح والخسائر، ومعها ما تحتها. إذا لم تُرسل فهي التي تمثل قائمة الدخل.
    /// </summary>
    public IReadOnlyList<Guid>? ClosedFinalAccountIds { get; init; }
    /// <summary>حساب ناتج السنة. إذا لم يُرسل فهو ProfitAccountId في إعدادات الملف.</summary>
    public Guid? ResultAccountId { get; init; }
    /// <summary>تفصيل الأرصدة حسب مركز الكلفة.</summary>
    public bool ByCostCenter { get; init; } = true;
    /// <summary>نمط السند الافتتاحي، دون حساب رئيسي. إذا لم يُرسل فهو OpeningVoucherTypeId في الإعدادات، وإلا فقيد يومية.</summary>
    public Guid? VoucherTypeId { get; init; }

    /// <summary>سعر بضاعة أول المدة.</summary>
    public InventoryPriceMethod GoodsPrice { get; init; } = InventoryPriceMethod.Average;
    /// <summary>سعر كل مستودع من حركاته وحده.</summary>
    public bool CostPerStore { get; init; }
    /// <summary>
    /// true للجرد الدوري: قيمة البضاعة تُقيّد على حساب بضاعة أول المدة. و false للجرد المستمر، لأن قيمتها في رصيد حساب المخزون.
    /// إذا لم يُرسل فهو دوري ما لم تكن في الملف فواتير من نمط جرد مستمر.
    /// </summary>
    public bool? GoodsEntry { get; init; }
    /// <summary>يترك المواد التي رصيدها سالب. وإلا يُرفض التدوير حتى تُصحّح.</summary>
    public bool SkipNegativeStock { get; init; }

    /// <summary>كل فاتورة لم تُسدّد تصير استحقاقاً افتتاحياً بتاريخ استحقاقها.</summary>
    public bool CarryDues { get; init; } = true;
    /// <summary>يحفظ تواريخ الديون والبضاعة الأصلية، حتى لا تبدأ أعمارها من أول السنة.</summary>
    public bool CarryAges { get; init; } = true;
    /// <summary>الطلبيات التي لم تكتمل، بحركاتها وموافقاتها ودفعاتها.</summary>
    public bool CarryOrders { get; init; } = true;
    /// <summary>يتابع رغم وجود قيود أو فواتير لم تُرحّل، أو مستندات بعد نهاية السنة. ما لم يُرحّل لا يدخل في الأرصدة.</summary>
    public bool AllowUnfinished { get; init; }
}

/// <summary>رصيد سيُنقل، بعد إخراج الاستحقاقات منه.</summary>
/// <param name="Balance">بالعملة الأساسية: موجب للمدين وسالب للدائن.</param>
/// <param name="CurrencyBalance">بعملة الحساب.</param>
public sealed record OpeningBalanceRow(
    Guid AccountId, string AccountCode, string AccountName, Guid CostCenterId, Guid BranchId, Guid CurrencyId, decimal Balance, decimal CurrencyBalance);

public sealed record NegativeStockRow(Guid MaterialId, string Code, string Name, Guid StoreId, string StoreName, DateTime? ExpireDate, decimal Quantity);

/// <summary>ما سيُنقل، دون إنشاء شيء.</summary>
/// <param name="LaterDocuments">مستندات تاريخها بعد نهاية السنة. أثرها يدخل في الأرصدة الافتتاحية.</param>
/// <param name="Result">ناتج السنة قبل بضاعة آخر المدة: موجب للربح وسالب للخسارة.</param>
/// <param name="GoodsEntry">هل تُقيّد قيمة البضاعة؟ انظر NewYearRequest.GoodsEntry.</param>
/// <param name="ChequesLeft">أوراق لم تنته، ولا يسمح نمطها بنقلها إلى السنة الجديدة.</param>
public sealed record NewYearPreview(
    DateTime PeriodEnd, DateTime NewPeriodStart, DateTime NewPeriodEnd, ClosingCheck Unfinished, int LaterDocuments,
    IReadOnlyList<OpeningBalanceRow> Balances, decimal Result, int GoodsItems, decimal GoodsValue, bool GoodsEntry,
    IReadOnlyList<NegativeStockRow> NegativeStock, int Dues, decimal DuesValue, int Cheques, int ChequesLeft, int Orders);

/// <param name="Entries">القيود الافتتاحية الجديدة.</param>
/// <param name="Cards">بطاقات أُضيفت إلى هذه السنة بعد إنشاء السنة الجديدة، فنُقلت إليها.</param>
/// <param name="Cheques">أوراق مالية أُضيفت أو استُبدلت.</param>
/// <param name="BackupFile">نسخة من ملف السنة الجديدة قبل التحديث، في مجلد نسخه. يمكن استعادتها منه.</param>
public sealed record YearUpdateResult(
    string DatabaseName, DateTime PeriodStart, int Entries, int GoodsBills, int Dues, TransferCardsResult Cards, int Cheques, string BackupFile, IReadOnlyList<DomainWarning> Warnings);

/// <param name="Entries">القيود الافتتاحية: واحد لكل فرع.</param>
public sealed record NewYearResult(
    string DatabaseName, DateTime PeriodStart, DateTime PeriodEnd, int Entries, int GoodsBills, int Dues, int Cheques, int Orders,
    IReadOnlyList<DomainWarning> Warnings);
