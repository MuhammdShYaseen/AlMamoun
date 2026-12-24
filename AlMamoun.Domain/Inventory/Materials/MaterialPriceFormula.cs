namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>معادلة تعديل الأسعار بالجملة. المصدر: repUpdateMatPrice و rep_UpdateMatPrice.</summary>
/// <param name="TargetUnit">null هي الوحدة الافتراضية لكل مادة.</param>
/// <param name="SourceUnit">null هي الوحدة الافتراضية لكل مادة.</param>
/// <param name="ConvertUnits">يحوّل السعر المصدر إلى الوحدة الهدف حسب المعاملين.</param>
/// <param name="NewValue">السعر البديل في عملية Replace.</param>
public sealed record MaterialPriceFormula(
    MaterialPriceType Target, MaterialUnit? TargetUnit, MaterialPriceType Source, MaterialUnit? SourceUnit,
    bool ConvertUnits, PriceUpdateOperation Operation, decimal Value, decimal NewValue)
{
    public MaterialUnit TargetUnitOf(Material material) => TargetUnit ?? material.MainUnit;

    /// <summary>
    /// السعر الجديد، أو null إذا كان التعديل لا ينطبق على المادة: ليست لها الوحدة المطلوبة،
    /// أو آخر سعر فيها من فاتورة، أو أحد السعرين نسبة ربح والآخر سعر حقيقي.
    /// </summary>
    public decimal? Calculate(Material material)
    {
        var (to, from) = (TargetUnitOf(material), SourceUnit ?? material.MainUnit);
        if (!material.HasUnit(to) || (Target == MaterialPriceType.LastPrice && material.DisableLastPrice))
            return null;
        if (Operation == PriceUpdateOperation.Set)
            return Value;
        if (!material.HasUnit(from) || material.IsPercent(Source) != material.IsPercent(Target))
            return null;

        var price = material.GetPrice(Source, from);
        if (Operation == PriceUpdateOperation.Replace)
            return Math.Abs(price - Value) < Tolerance.Price ? NewValue : null;
        if (ConvertUnits && from != to && !material.IsPercent(Source))
            price = price * material.UnitFactor(to) / material.UnitFactor(from);
        return Operation switch
        {
            PriceUpdateOperation.Add => price + Value,
            PriceUpdateOperation.Percent => price * Value / 100,
            PriceUpdateOperation.Multiply => price * Value,
            _ => price
        };
    }
}
