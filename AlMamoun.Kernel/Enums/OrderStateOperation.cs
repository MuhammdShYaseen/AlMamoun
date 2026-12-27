namespace AlMamoun.Kernel.Enums;

/// <summary>ما يُولّد عند نقل كمية من الطلبية إلى الحالة. المصدر: prcFixOriTable و TotalOrderMatInStore.</summary>
public enum OrderStateOperation
{
    None = 0,
    /// <summary>فاتورة بيع أو شراء. الكمية التي تصل إليها هي وحدها المسلّمة أو المستلمة.</summary>
    Bill = 1,
    /// <summary>مناقلة بين مستودعين. الاسم مستنتج: الأصل يربطها بفاتورة ولا يعدّها تسليماً.</summary>
    Transfer = 2,
    /// <summary>عملية تصنيع</summary>
    Manufacturing = 3
}
