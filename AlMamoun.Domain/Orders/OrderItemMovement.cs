namespace AlMamoun.Domain.Orders;

/// <summary>
/// حركة كمية قلم طلبية بين الحالات. مجموع حركات القلم في حالة هو كميته فيها.
/// القلم الجديد له حركة برقم صفر في الحالة الأولى، وكل نقل سطران برقمين متتاليين: سالب من الحالة وموجب إلى الأخرى. الجدول: ori000
/// </summary>
public class OrderItemMovement : AggregateRoot
{
    public int Number { get; private set; }
    public Guid OrderItemId { get; private set; }  // POIGUID
    /// <summary>بالوحدة الأولى.</summary>
    public decimal Quantity { get; private set; }  // Qty
    /// <summary>صفر في كل ما تكتبه القاعدة الأصلية. التقارير تتجاوز غيره.</summary>
    public int Type { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    public Guid OrderId { get; private set; }  // POGUID
    /// <summary>الفاتورة التي ولّدها النقل، أو فاتورة إخراج المناقلة، أو عملية التصنيع.</summary>
    public Guid BillId { get; private set; }  // BuGuid
    public Guid OrderStateId { get; private set; }  // TypeGuid
    /// <summary>الهدايا التي خرجت مع الكمية في الفاتورة.</summary>
    public decimal BonusPostedQuantity { get; private set; }  // BonusPostedQty
    /// <summary>جاءت من ملف سنة سابقة، فقد لا تكون فاتورتها هنا.</summary>
    public bool IsRecycled { get; private set; }  // bIsRecycled

    private OrderItemMovement() { }

    private OrderItemMovement(int number, Guid orderItemId, Guid orderId, Guid stateId, decimal quantity, DateTime date)
    {
        Number = number;
        OrderItemId = NotEmpty(orderItemId);
        OrderId = NotEmpty(orderId);
        OrderStateId = NotEmpty(stateId);
        Quantity = quantity;
        Date = date;
    }

    /// <summary>كمية القلم الجديد كلها في الحالة الأولى. المصدر: prcCopyBills.</summary>
    public static OrderItemMovement Start(Guid orderItemId, Guid orderId, Guid initialStateId, decimal quantity, DateTime date) =>
        new(0, orderItemId, orderId, initialStateId, quantity, date);

    /// <param name="number">رقم السطر الأول، والثاني بعده.</param>
    /// <param name="billId">الفاتورة المولّدة، أو Guid.Empty.</param>
    public static IReadOnlyList<OrderItemMovement> Move(
        int number, Guid orderItemId, Guid orderId, Guid fromStateId, Guid toStateId, decimal quantity, decimal bonus, DateTime date, Guid billId, string? notes)
    {
        Ensure(quantity > 0, "Quantity", Messages.QuantityNotPositive);
        var taken = new OrderItemMovement(number, orderItemId, orderId, fromStateId, -quantity, date) { BillId = billId };
        var given = new OrderItemMovement(number + 1, orderItemId, orderId, toStateId, quantity, date) { BillId = billId, BonusPostedQuantity = bonus };
        taken.Notes = given.Notes = Limit(notes, "", 250);
        return [taken, given];
    }

    /// <summary>هل السطران نقل واحد؟ المصدر: prcFixOriTable.</summary>
    public bool IsPairOf(OrderItemMovement next) =>
        OrderItemId == next.OrderItemId && Number != 0 && next.Number == Number + 1 && next.Quantity > 0 && Quantity == -next.Quantity && Date == next.Date;

    public void MoveToBill(Guid billId) => BillId = NotEmpty(billId);
}
