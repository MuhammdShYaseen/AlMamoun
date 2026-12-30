namespace AlMamoun.Kernel.Enums;

/// <summary>هل يكفي الموجود في المستودع لتسليم الباقي؟ المصدر: prcReadyOrdersRep.</summary>
public enum OrderReadiness
{
    /// <summary>كل الطلبيات</summary>
    Any = 0,
    /// <summary>الطلبيات التي يكفي الموجود لكل أقلامها</summary>
    WholeOrders = 1,
    /// <summary>الأقلام التي يكفيها الموجود</summary>
    WholeItems = 2,
    /// <summary>الأقلام التي يوجد منها شيء ولا يكفيها</summary>
    PartialItems = 3
}
