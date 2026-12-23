using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Domain.Inventory.SerialNumbers;

/// <summary>قواعد الأرقام التسلسلية عند ترحيل الفاتورة. المصدر: trg_bu000_CheckConstraints_sn.</summary>
public static class SerialNumberRules
{
    /// <param name="serials">الأرقام التسلسلية المدخلة على هذا السطر، برصيدها قبل الترحيل.</param>
    public static void Check(BillItem item, Material material, BillType type, IReadOnlyCollection<SerialNumber> serials)
    {
        if (!material.HasSerialNumbers)
        {
            if (serials.Count > 0)
                throw new DomainException("MamE0031", Messages.MaterialHasNoSerials, material);
            return;
        }

        var forced = type.IsInput ? material.ForceSerialOnInput : material.ForceSerialOnOutput;
        if (forced && serials.Count != item.Quantity + item.BonusQuantity)
            throw new DomainException("MamE0033", Messages.SerialCountMismatch, material);

        if (serials.Select(s => s.Value).Distinct(StringComparer.OrdinalIgnoreCase).Count() != serials.Count)
            throw new DomainException("MamE0036", Messages.SerialDuplicated, material);

        if (type.IsInput && material.ForceSerialOnOutput && serials.FirstOrDefault(s => s.Quantity >= 1) is { } existing)
            throw new DomainException("MamE0032", Messages.SerialAlreadyInStock, existing.Value);

        if (!type.IsInput && material.ForceSerialOnInput && material.ForceSerialOnOutput
            && serials.FirstOrDefault(s => s.Quantity <= 0) is { } missing)
            throw new DomainException("MamE0035", Messages.SerialNotInStock, missing.Value);
    }
}
