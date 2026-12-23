namespace AlMamoun.Domain.PointOfSale.Sessions;

/// <summary>قيمة عرض على شاشة نقطة البيع. الجدول: POSInfos000</summary>
public class PosDisplaySetting : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid ConfigId { get; private set; }  // ConfigID
    public int ValueIndex { get; private set; }
    public string Value { get; private set; } = string.Empty;
    public int UpperMargin { get; private set; }
    public int Width { get; private set; }
    public int FontSize { get; private set; }
    public int ForegroundColor { get; private set; }
    public int BackgroundColor { get; private set; }
    public int BorderColor { get; private set; }
    public int RowIndex { get; private set; }
    public int ColumnIndex { get; private set; }
    public int FontStyle { get; private set; }
    public bool IsBordered { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? configId = null, int? valueIndex = null, string? value = null,
        int? upperMargin = null, int? width = null, int? fontSize = null, int? foregroundColor = null,
        int? backgroundColor = null, int? borderColor = null, int? rowIndex = null, int? columnIndex = null,
        int? fontStyle = null, bool? isBordered = null)
    {
        Number = number ?? Number;
        ConfigId = configId ?? ConfigId;
        ValueIndex = valueIndex ?? ValueIndex;
        Value = Limit(value, Value, 256);
        UpperMargin = upperMargin ?? UpperMargin;
        Width = width ?? Width;
        FontSize = fontSize ?? FontSize;
        ForegroundColor = foregroundColor ?? ForegroundColor;
        BackgroundColor = backgroundColor ?? BackgroundColor;
        BorderColor = borderColor ?? BorderColor;
        RowIndex = rowIndex ?? RowIndex;
        ColumnIndex = columnIndex ?? ColumnIndex;
        FontStyle = fontStyle ?? FontStyle;
        IsBordered = isBordered ?? IsBordered;
    }
}
