using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;

namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>قواعد تاريخ الصلاحية عند ترحيل الفاتورة. المصدر: trg_bu000_CheckConstraintsExpireDate.</summary>
public static class ExpireDateRules
{
    /// <param name="availableQuantity">المتوفر من المادة بالتاريخ نفسه وفي المستودع نفسه، قبل الترحيل.</param>
    public static void Check(BillItem item, Material material, BillType type, decimal availableQuantity)
    {
        var forced = type.IsInput ? material.ForceExpireOnInput : material.ForceExpireOnOutput;
        if (!material.HasExpireDate || !forced || item.Quantity <= 0)
            return;

        if (item.ExpireDate == Entity.NoDate)
            throw new DomainException("MamE0133", Messages.MaterialRequiresExpireDate, material);

        if (!type.IsInput && item.Quantity + item.BonusQuantity > availableQuantity + Tolerance.Quantity)
            throw new DomainException("MamE0134", Messages.MaterialExpireQuantityNotEnough, material);
    }
}
