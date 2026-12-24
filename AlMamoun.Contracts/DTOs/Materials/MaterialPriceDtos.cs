namespace AlMamoun.Contracts.DTOs.Materials;

/// <summary>تعديل سعر واحد في مجموعة مواد. السعر الجديد يُحسب من السعر المصدر حسب العملية.</summary>
public sealed record MaterialPriceUpdateRequest
{
    public required MaterialFilter Filter { get; init; }
    public required MaterialPriceType Target { get; init; }
    /// <summary>إذا لم تُرسل فهي الوحدة الافتراضية لكل مادة.</summary>
    public MaterialUnit? TargetUnit { get; init; }
    /// <summary>إذا لم يُرسل فهو السعر الهدف نفسه.</summary>
    public MaterialPriceType? Source { get; init; }
    /// <summary>إذا لم تُرسل فهي وحدة السعر الهدف.</summary>
    public MaterialUnit? SourceUnit { get; init; }
    /// <summary>يحوّل السعر المصدر إلى الوحدة الهدف حسب المعاملين.</summary>
    public bool ConvertUnits { get; init; } = true;
    public required PriceUpdateOperation Operation { get; init; }
    /// <summary>المبلغ في Add و Set و Replace، والنسبة في Percent، والمضروب في Multiply.</summary>
    public decimal Value { get; init; }
    /// <summary>السعر البديل في Replace.</summary>
    public decimal NewValue { get; init; }
    /// <summary>عملة المبالغ المرسلة. إذا لم تُرسل فهي الأساسية.</summary>
    public Guid? CurrencyId { get; init; }
    /// <summary>يعيد النتيجة دون أن يحفظها.</summary>
    public bool Preview { get; init; }
}

public sealed record MaterialPriceChange(Guid MaterialId, string Code, string Name, MaterialUnit Unit, decimal OldPrice, decimal NewPrice);

/// <summary>أسعار مادة كما كانت في تاريخ مسجّل.</summary>
public sealed record MaterialPriceHistoryRow(DateTime Date, MaterialPrices Prices, MaterialPrices Unit2Prices, MaterialPrices Unit3Prices);
