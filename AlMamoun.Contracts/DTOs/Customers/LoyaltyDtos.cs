namespace AlMamoun.Contracts.DTOs.Customers;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو. ‏1980-01-01 تلغي أي تاريخ.</summary>
public sealed record LoyaltyCustomerRequest
{
    /// <summary>بطاقة الزبون في المحاسبة. بطاقات الحسم والفواتير تتبعها. لا يشترك الزبون مرتين.</summary>
    public Guid? CustomerId { get; init; }
    /// <summary>عدد صحيح لا يتكرر. إذا لم يُرسل عند الإضافة أخذ الرقم التالي، ولا يتغير بعد أول حركة.</summary>
    public string? SubscriptionCode { get; init; }
    public string? Code { get; init; }
    /// <summary>إذا لم يُرسل عند الإضافة فهو اسم الزبون في بطاقته.</summary>
    public string? FirstName { get; init; }
    public string? MidName { get; init; }
    public string? LastName { get; init; }
    public string? LatinFirstName { get; init; }
    public string? LatinMidName { get; init; }
    public string? LatinLastName { get; init; }
    public string? NationalIdentityNumber { get; init; }
    public DateTime? BirthDate { get; init; }
    public string? Profession { get; init; }
    public string? Hobbies { get; init; }
    public string? Interests { get; init; }
    public string? Note { get; init; }
    public string? Phone1 { get; init; }
    public string? Phone2 { get; init; }
    public string? Email { get; init; }
    public string? Residence { get; init; }
    public string? Address { get; init; }
    public string? City { get; init; }
    public string? State { get; init; }
    public string? PostalAddress { get; init; }
    /// <summary>أفضل وقت للاتصال.</summary>
    public DateTime? BestTime { get; init; }
    /// <summary>استلام الاستمارة، وهو تاريخ الانتساب.</summary>
    public DateTime? FormReceiptDate { get; init; }
    public DateTime? FormSubmitDate { get; init; }
    /// <summary>الفرع الذي قدّم الاشتراك.</summary>
    public Guid? OfferedBranchId { get; init; }
    /// <summary>الفرع الذي يتعامل معه الزبون.</summary>
    public Guid? DealtWithBranchId { get; init; }
}

/// <param name="CardNumber">رقم تسلسلي. الأكبر هو بطاقة الزبون الأحدث.</param>
/// <param name="TotalBuy">ما سُجّل على البطاقة من مشتريات.</param>
public sealed record LoyaltyCardResponse(
    Guid Id, string Code, int CardNumber, Guid LoyaltyCustomerId, string LoyaltyCustomerName, string SubscriptionCode, Guid CardTypeId,
    string CardTypeName, Guid StatusId, string StatusName, DateTime? StartDate, DateTime? EndDate, bool IsLocked, decimal TotalBuy, decimal TotalPoints);

/// <param name="Phone1">من بطاقة الزبون في المحاسبة، ومثله Phone2.</param>
/// <param name="LatestCard">أحدث بطاقة حسم للزبون، أو null.</param>
public sealed record LoyaltyCustomerSummary(
    Guid Id, int Number, string Code, string SubscriptionCode, string Name, Guid CustomerId, string CustomerName, string Phone1, string Phone2,
    string City, string Email, DateTime? BirthDate, DateTime? FormReceiptDate, DateTime? FormSubmitDate, Guid OfferedBranchId, string OfferedBranchName,
    Guid DealtWithBranchId, string DealtWithBranchName, LoyaltyCardResponse? LatestCard);

/// <param name="PurchasePoints">نقاط المشتريات بعد خصم نقاط المرتجعات.</param>
/// <param name="AddedPoints">ما أُضيف بحركات النقاط.</param>
/// <param name="SpentPoints">ما صُرف بحركات النقاط.</param>
public sealed record LoyaltyBalance(decimal TotalBuy, decimal PurchasePoints, decimal AddedPoints, decimal SpentPoints)
{
    public decimal Points => PurchasePoints + AddedPoints - SpentPoints;
}

/// <param name="Info">كل حقول البطاقة، بأسماء حقول الحفظ نفسها.</param>
/// <param name="Cards">الأحدث أولاً.</param>
public sealed record LoyaltyCustomerDetails(
    Guid Id, int Number, string Name, string CustomerName, LoyaltyCustomerRequest Info, LoyaltyBalance Balance, IReadOnlyList<LoyaltyCardResponse> Cards);

/// <summary>فاتورة مبيع أو مرتجعه تُسجّل لزبون النقاط.</summary>
public sealed record LoyaltyPurchaseRequest
{
    /// <summary>فاتورة الزبون نفسه، أو فاتورة بلا زبون. لا تُسجّل مرتين.</summary>
    public required Guid BillId { get; init; }
    /// <summary>نقاط الفاتورة دون إشارة: تُضاف في المبيع وتُخصم في المرتجع. لا تُحسب آلياً.</summary>
    public int Points { get; init; }
    /// <summary>بطاقة الحسم. إذا لم تُرسل فأحدث بطاقة صالحة في تاريخ الفاتورة، إن وُجدت.</summary>
    public Guid? CardId { get; init; }
}

/// <param name="BillId">null إذا لم تكن مرتبطة بفاتورة، مثل طلبية نقطة بيع.</param>
/// <param name="TotalBuy">سالب في المرتجع، ومثله Points.</param>
/// <param name="Type">رقم من البرنامج الأصلي، معناه غير معروف.</param>
public sealed record LoyaltyPurchaseResponse(
    Guid Id, DateTime Date, decimal TotalBuy, int Points, int CardNumber, Guid BranchId, string BranchName, int BillNumber, Guid? BillId, Guid OrderId,
    int Type);

/// <summary>إضافة نقاط أو صرفها. يُرسل أحدهما فقط.</summary>
public sealed record LoyaltyPointsRequest
{
    /// <summary>إذا لم يُرسل فهو اليوم.</summary>
    public DateTime? Date { get; init; }
    public decimal Added { get; init; }
    /// <summary>لا يزيد على الرصيد.</summary>
    public decimal Spent { get; init; }
    /// <summary>بطاقة الحسم. إذا لم تُرسل فأحدث بطاقة صالحة في التاريخ، إن وُجدت.</summary>
    public Guid? CardId { get; init; }
    /// <summary>رقم الفاتورة التي صُرفت فيها النقاط، للعلم فقط.</summary>
    public int BillNumber { get; init; }
    public Guid? BranchId { get; init; }
    public string? Note { get; init; }
}

public sealed record LoyaltyPointsResponse(
    Guid Id, int Number, DateTime Date, decimal Added, decimal Spent, int CardNumber, Guid BranchId, string BranchName, int BillNumber, string Note);
