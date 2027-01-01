namespace AlMamoun.Domain.Printing;

/// <summary>حقل في تصميم لصاقة: نص أو باركود أو صورة أو قيمة من البطاقة. المواضع بعُشر الميليمتر. المصدر: repGetDesignFlds. الجدول: df000</summary>
public class LabelField : Entity
{
    public Guid DesignId { get; private set; }  // ParentGUID
    public int Number { get; private set; }
    public int Type { get; private set; }
    public int X { get; private set; }  // xPos
    public int Y { get; private set; }  // yPos
    public int Width { get; private set; }
    public int Height { get; private set; }
    public string Text { get; private set; } = string.Empty;
    public int Select { get; private set; }
    public Guid FontId { get; private set; }  // FontGUID
    public int FontColor { get; private set; }
    public int Alignment { get; private set; }  // Align
    public int Direction { get; private set; }  // Direct
    public int RightToLeft { get; private set; }  // RTL
    public int WrapText { get; private set; }  // WrapTxt
    public int BackColor { get; private set; }
    public int BorderColor { get; private set; }
    public int LeftBorder { get; private set; }
    public int RightBorder { get; private set; }
    public int TopBorder { get; private set; }
    public int BottomBorder { get; private set; }  // ButtonBorder
    public int AsBarcode { get; private set; }

    private readonly List<LabelFieldAttribute> _attributes = [];
    public IReadOnlyList<LabelFieldAttribute> Attributes => _attributes;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? type = null, int? x = null, int? y = null, int? width = null, int? height = null, string? text = null,
        int? select = null, Guid? fontId = null, int? fontColor = null, int? alignment = null, int? direction = null, int? rightToLeft = null,
        int? wrapText = null, int? backColor = null, int? borderColor = null, int? leftBorder = null, int? rightBorder = null,
        int? topBorder = null, int? bottomBorder = null, int? asBarcode = null)
    {
        Number = number ?? Number;
        Type = type ?? Type;
        X = x ?? X;
        Y = y ?? Y;
        Width = width ?? Width;
        Height = height ?? Height;
        Text = Limit(text, Text, 250);
        Select = select ?? Select;
        FontId = fontId ?? FontId;
        FontColor = fontColor ?? FontColor;
        Alignment = alignment ?? Alignment;
        Direction = direction ?? Direction;
        RightToLeft = rightToLeft ?? RightToLeft;
        WrapText = wrapText ?? WrapText;
        BackColor = backColor ?? BackColor;
        BorderColor = borderColor ?? BorderColor;
        LeftBorder = leftBorder ?? LeftBorder;
        RightBorder = rightBorder ?? RightBorder;
        TopBorder = topBorder ?? TopBorder;
        BottomBorder = bottomBorder ?? BottomBorder;
        AsBarcode = asBarcode ?? AsBarcode;
    }

    internal void AttachTo(Guid parentId) => DesignId = parentId;

    /// <summary>القائمة الممررة تحل محل السابقة كلها.</summary>
    public void SetAttributes(IReadOnlyList<LabelFieldAttribute> attributes)
    {
        _attributes.Clear();
        foreach (var item in attributes)
            item.AttachTo(Id);
        _attributes.AddRange(attributes);
    }
}
