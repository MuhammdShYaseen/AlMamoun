namespace AlMamoun.Contracts.DTOs.Payments;

/// <summary>حسم التعجيل بالدفع. يُعرض للمحاسب ولا يُطبَّق وحده: لتطبيقه أضفه إلى حسميات الفاتورة.</summary>
public sealed record PaymentTermDiscountLine
{
    /// <summary>لمن يدفع خلال هذا العدد من الأيام من تاريخ الفاتورة.</summary>
    public required int Days { get; init; }
    /// <summary>نسبة من صافي الفاتورة.</summary>
    public decimal Ratio { get; init; }
    /// <summary>مبلغ بالعملة الأساسية، يضاف إلى النسبة.</summary>
    public decimal Value { get; init; }
    public Guid? AccountId { get; init; }
}

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record PaymentTermRequest
{
    public DueDateRule? Rule { get; init; }
    /// <summary>عدد الأيام، أو رقم اليوم في الشهر (1 إلى 31) أو في الأسبوع (1 السبت إلى 7 الجمعة)، حسب Rule.</summary>
    public int? Days { get; init; }
    /// <summary>للفاتورة فقط: تاريخ محدد بدل القاعدة.</summary>
    public DateTime? DueDate { get; init; }
    /// <summary>شرط الزبون أو النمط المعطّل لا تأخذه الفواتير الجديدة.</summary>
    public bool? IsDisabled { get; init; }
    /// <summary>القائمة المرسلة تحل محل السابقة كلها.</summary>
    public IReadOnlyList<PaymentTermDiscountLine>? Discounts { get; init; }
}

/// <param name="Until">آخر يوم للحسم. للفاتورة فقط.</param>
/// <param name="Amount">مبلغ الحسم بالعملة الأساسية. للفاتورة فقط.</param>
public sealed record PaymentTermDiscountResponse(PaymentTermDiscountLine Line, DateTime? Until, decimal? Amount);

/// <param name="DueDate">للفاتورة فقط.</param>
/// <param name="Amount">صافي الفاتورة بالعملة الأساسية. للفاتورة فقط.</param>
public sealed record PaymentTermResponse(
    PaymentTermOwner Owner, Guid OwnerId, DueDateRule Rule, int Days, bool IsDisabled, DateTime? DueDate, decimal? Amount,
    IReadOnlyList<PaymentTermDiscountResponse> Discounts);
