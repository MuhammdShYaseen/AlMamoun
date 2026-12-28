using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Billing.Bills;

namespace AlMamoun.Domain.Orders;

/// <summary>معلومات إضافية وتواريخ للطلب. الجدول: ORADDINFO000</summary>
public class OrderInfo : AggregateRoot
{
    public Guid OrderId { get; private set; }  // ParentGuid
    public string ShippingCondition { get; private set; } = string.Empty;  // ORDERSHIPCONDITION
    public DateTime SuggestedArrivalDate { get; private set; } = NoDate;  // SADATE
    public DateTime SuggestedDeliveryDate { get; private set; } = NoDate;  // SDDATE
    public DateTime ApprovalDate { get; private set; } = NoDate;  // SPDATE
    public DateTime SuggestedShippingDate { get; private set; } = NoDate;  // SSDATE
    public DateTime AgreedArrivalDate { get; private set; } = NoDate;  // AADATE
    public DateTime AgreedDeliveryDate { get; private set; } = NoDate;  // ADDATE
    public DateTime ExpectedDeliveryDate { get; private set; } = NoDate;  // APDATE
    public DateTime AgreedShippingDate { get; private set; } = NoDate;  // ASDATE
    public int Finished { get; private set; }
    public string CancelledFlag { get; private set; } = string.Empty;  // Add1
    /// <summary>معناه غير معروف. تنبيه استحقاق الطلبيات في الأصل يشترط أن يكون "0" (prcGetMaturityOrders).</summary>
    public string Add2 { get; private set; } = string.Empty;
    public string Add3 { get; private set; } = string.Empty;
    public string Add4 { get; private set; } = string.Empty;
    public OrderPaymentRule PaymentRule { get; private set; }  // PTType
    public OrderDateField PaymentDateField { get; private set; }  // PTOrderDate
    public DateTime PaymentDate { get; private set; } = NoDate;  // PTDate
    public int PaymentDays { get; private set; }  // PTDaysCount
    public string ShippingType { get; private set; } = string.Empty;
    public string ShippingCompany { get; private set; } = string.Empty;
    public string DeliveryConditions { get; private set; } = string.Empty;
    public string ArrivalPosition { get; private set; } = string.Empty;
    public string Bank { get; private set; } = string.Empty;
    public string AccountNumber { get; private set; } = string.Empty;
    public string CreditNumber { get; private set; } = string.Empty;
    public DateTime ExpectedDate { get; private set; } = NoDate;
    public DateTime FinishDate { get; private set; } = NoDate;  // FDATE

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? shippingCondition = null, string? add2 = null, string? add3 = null, string? add4 = null,
        string? shippingType = null, string? shippingCompany = null,
        string? deliveryConditions = null, string? arrivalPosition = null, string? bank = null,
        string? accountNumber = null, string? creditNumber = null, DateTime? expectedDate = null)
    {
        ShippingCondition = Limit(shippingCondition, ShippingCondition, 250);
        Add2 = Limit(add2, Add2, 250);
        Add3 = Limit(add3, Add3, 250);
        Add4 = Limit(add4, Add4, 250);
        ShippingType = Limit(shippingType, ShippingType, 250);
        ShippingCompany = Limit(shippingCompany, ShippingCompany, 250);
        DeliveryConditions = Limit(deliveryConditions, DeliveryConditions, 250);
        ArrivalPosition = Limit(arrivalPosition, ArrivalPosition, 250);
        Bank = Limit(bank, Bank, 250);
        AccountNumber = Limit(accountNumber, AccountNumber, 250);
        CreditNumber = Limit(creditNumber, CreditNumber, 250);
        ExpectedDate = expectedDate ?? ExpectedDate;
    }

    public bool IsCancelled => CancelledFlag is not ("" or "0");
    public bool IsActive => Status == OrderStatus.Active;
    public OrderStatus Status => IsCancelled ? OrderStatus.Cancelled : (OrderStatus)Finished;

    private OrderInfo() { }

    /// <summary>
    /// تواريخ الطلبية الجديدة: مواعيد التسليم = تاريخ الطلبية + مدة التسليم الافتراضية في النمط، والبقية = تاريخ الطلبية.
    /// </summary>
    public OrderInfo(Bill order, BillType type)
    {
        type.EnsureIsOrder();
        OrderId = order.Id;
        SuggestedShippingDate = SuggestedArrivalDate = AgreedShippingDate = AgreedArrivalDate = ApprovalDate = order.Date;
        SuggestedDeliveryDate = AgreedDeliveryDate = ExpectedDeliveryDate = order.Date.AddDays(type.DefaultDeliveryDays);
        CancelledFlag = Add2 = "0";
        PaymentDateField = OrderDateField.AgreedDelivery;
    }

    public DateTime DateOf(OrderDateField field) => field switch
    {
        OrderDateField.SuggestedShipping => SuggestedShippingDate,
        OrderDateField.SuggestedArrival => SuggestedArrivalDate,
        OrderDateField.SuggestedDelivery => SuggestedDeliveryDate,
        OrderDateField.AgreedShipping => AgreedShippingDate,
        OrderDateField.AgreedArrival => AgreedArrivalDate,
        OrderDateField.Approval => ApprovalDate,
        OrderDateField.ExpectedDelivery => ExpectedDeliveryDate,
        _ => AgreedDeliveryDate
    };

    /// <summary>استحقاق الدفعة الواحدة. المصدر: vwOrderPayments.</summary>
    public DateTime SinglePaymentDate => PaymentRule switch
    {
        OrderPaymentRule.DaysAfterOrderDate => DateOf(PaymentDateField).AddDays(PaymentDays),
        OrderPaymentRule.OnFixedDate => PaymentDate,
        _ => DateOf(PaymentDateField)
    };

    public void SetPaymentRule(OrderPaymentRule rule, OrderDateField? field = null, int? days = null, DateTime? date = null)
    {
        EnsureActive();
        Ensure(Enum.IsDefined(rule) && (field is null || Enum.IsDefined(field.Value)) && days is not < 0
            && (rule != OrderPaymentRule.OnFixedDate || date is not null), "OrderPaymentRule", Messages.OrderPaymentRuleInvalid);
        PaymentRule = rule;
        PaymentDateField = field ?? PaymentDateField;
        PaymentDays = rule == OrderPaymentRule.DaysAfterOrderDate ? days ?? 0 : 0;
        PaymentDate = rule == OrderPaymentRule.OnFixedDate ? date!.Value.Date : NoDate;
    }

    /// <summary>طلبية مقسّمة من أخرى: كل المواعيد بعد مدة التسليم من اليوم. المصدر: prcOrderCopyOrderInfo.</summary>
    public static OrderInfo ForDivided(Bill order, BillType type, DateTime today)
    {
        var info = new OrderInfo(order, type);
        var date = today.AddDays(type.DefaultDeliveryDays);
        info.SuggestedShippingDate = info.SuggestedArrivalDate = info.SuggestedDeliveryDate = info.AgreedShippingDate = info.AgreedArrivalDate =
            info.AgreedDeliveryDate = info.ApprovalDate = info.ExpectedDeliveryDate = info.ExpectedDate = date;
        return info;
    }

    /// <summary>يعدّل التواريخ الممررة فقط. لا يقبل تاريخاً يسبق تاريخ الطلبية.</summary>
    /// <param name="orderDate">تاريخ الطلبية نفسها (Bill.Date).</param>
    public void SetDates(DateTime orderDate,
        DateTime? suggestedShipping = null, DateTime? suggestedArrival = null, DateTime? suggestedDelivery = null,
        DateTime? agreedShipping = null, DateTime? agreedArrival = null, DateTime? agreedDelivery = null,
        DateTime? approval = null, DateTime? expectedDelivery = null)
    {
        EnsureActive();
        SuggestedShippingDate = Check(suggestedShipping, SuggestedShippingDate, Messages.SuggestedShippingDate);
        SuggestedArrivalDate = Check(suggestedArrival, SuggestedArrivalDate, Messages.SuggestedArrivalDate);
        SuggestedDeliveryDate = Check(suggestedDelivery, SuggestedDeliveryDate, Messages.SuggestedDeliveryDate);
        AgreedShippingDate = Check(agreedShipping, AgreedShippingDate, Messages.AgreedShippingDate);
        AgreedArrivalDate = Check(agreedArrival, AgreedArrivalDate, Messages.AgreedArrivalDate);
        AgreedDeliveryDate = Check(agreedDelivery, AgreedDeliveryDate, Messages.AgreedDeliveryDate);
        ApprovalDate = Check(approval, ApprovalDate, Messages.ApprovalDate);
        ExpectedDeliveryDate = Check(expectedDelivery, ExpectedDeliveryDate, Messages.ExpectedDeliveryDate);

        DateTime Check(DateTime? value, DateTime current, string title)
        {
            Ensure(value is null || value.Value.Date >= orderDate.Date, "OrderDate", Messages.OrderDateTooEarly, title);
            return value ?? current;
        }
    }

    public void Finish(DateTime date)
    {
        EnsureActive();
        Finished = (int)OrderStatus.Finished;
        FinishDate = date;
    }

    /// <summary>
    /// يُنهي الطلبية التي وصلت كمياتها إلى الحالة الأخيرة، ويعيد فتحها إذا عادت منها. ما أنهاه المستخدم أو ألغاه يبقى.
    /// المصدر: AutoFinishAchievedOrders و prcFixAutoFinishedOrders.
    /// </summary>
    public void FollowQuantities(bool isComplete, DateTime date)
    {
        if (isComplete && IsActive)
            (Finished, FinishDate) = ((int)OrderStatus.Completed, date);
        else if (!isComplete && Status == OrderStatus.Completed)
            (Finished, FinishDate) = (0, NoDate);
    }

    public void Cancel()
    {
        EnsureActive();
        CancelledFlag = "1";
    }

    /// <summary>يعيد فتح طلبية منتهية أو ملغاة.</summary>
    public void Reopen()
    {
        Finished = 0;
        FinishDate = NoDate;
        CancelledFlag = "0";
    }

    public void EnsureActive() => Ensure(IsActive, "OrderClosed", Messages.OrderClosed);
}
