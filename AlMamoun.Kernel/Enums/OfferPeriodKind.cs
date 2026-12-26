namespace AlMamoun.Kernel.Enums;

/// <summary>كيف احتُسب الحسم المشروط لفترة. المصدر: prcSOContractCondDiscounts_GenEntry.</summary>
public enum OfferPeriodKind
{
    /// <summary>لكل المشتريات، دون فحص الشرط</summary>
    Monthly = 0,
    /// <summary>لمن حقق الشرط على مدى السنة وحده</summary>
    Yearly = 1
}
