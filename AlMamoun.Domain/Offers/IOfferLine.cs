using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Domain.Offers;

/// <summary>بند في العرض يشير إلى مادة أو مجموعة أو شرط مواد.</summary>
public interface IOfferLine
{
    Guid Id { get; }
    OfferItemType ItemType { get; }
    Guid ItemId { get; }

    /// <summary>المجموعات التي تحت المجموعة أيضاً.</summary>
    bool IsIncludeGroups { get; }
}

internal static class OfferUnits
{
    public static MaterialUnit Of(this OfferUnit unit, Material material)
    {
        var wanted = unit switch
        {
            OfferUnit.Second => MaterialUnit.Second,
            OfferUnit.Third => MaterialUnit.Third,
            OfferUnit.Default => material.MainUnit,
            _ => MaterialUnit.First
        };
        return material.HasUnit(wanted) ? wanted : MaterialUnit.First;
    }

    /// <summary>كم وحدة أولى في وحدة البند.</summary>
    public static decimal FactorOf(this OfferUnit unit, Material material) => material.UnitFactor(unit.Of(material));
}
