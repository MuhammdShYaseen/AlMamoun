namespace AlMamoun.Kernel.Enums;

/// <summary>نظام الضريبة في نمط الفاتورة.</summary>
public enum VatSystem
{
    None = 0,
    /// <summary>VAT: تضاف الضريبة إلى قيمة الفاتورة</summary>
    Added = 1,
    /// <summary>TTC: الضريبة مشمولة في السعر</summary>
    Included = 2
}
