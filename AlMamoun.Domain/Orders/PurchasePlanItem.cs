namespace AlMamoun.Domain.Orders;

/// <summary>قلم من طلبية بيع في خطة شراء. الجدول: ppi000</summary>
public class PurchasePlanItem : Entity
{
    public Guid PurchasePlanId { get; private set; }  // PPOGuid
    public Guid SalesOrderId { get; private set; }  // SOGuid
    /// <summary>قلم طلبية البيع. المصدر: vwPPOrderBiItems.</summary>
    public Guid OrderItemId { get; private set; }  // SOIGuid
    public Guid MaterialId { get; private set; }  // MatGuid
    /// <summary>لا يستعمله أي إجراء في القاعدة الأصلية. يبقى كما جاء.</summary>
    public int Type { get; private set; }
    /// <summary>ما سيُشترى له، بالوحدة الأولى. صفر إذا كان متوفراً كله.</summary>
    public decimal Quantity { get; private set; }
    /// <summary>1 بين إضافة القلم وحساب كميته في البرنامج الأصلي. هنا يُحسب عند الحفظ.</summary>
    public int IsQuantityNotCalculated { get; private set; }
    /// <summary>متى يلزم أن يكون القلم جاهزاً.</summary>
    public DateTime PreparationDate { get; private set; } = NoDate;

    private PurchasePlanItem() { }

    public PurchasePlanItem(Guid salesOrderId, Guid orderItemId, Guid materialId, DateTime preparationDate)
    {
        SalesOrderId = NotEmpty(salesOrderId);
        OrderItemId = NotEmpty(orderItemId);
        MaterialId = NotEmpty(materialId);
        PreparationDate = preparationDate;
    }

    public void SetQuantity(decimal quantity)
    {
        Ensure(quantity >= 0, "Quantity", Messages.QuantityNotPositive);
        Quantity = quantity;
        IsQuantityNotCalculated = 0;
    }

    internal void AttachTo(Guid parentId) => PurchasePlanId = parentId;
}
