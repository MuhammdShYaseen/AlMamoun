namespace AlMamoun.Domain.Settings;

/// <summary>خط. الجدول: fn000</summary>
public class Font : AggregateRoot
{
    public int Number { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public int Height { get; private set; }
    public int Width { get; private set; }
    public int Escapement { get; private set; }
    public int Orientation { get; private set; }
    public int Weight { get; private set; }
    public int Italic { get; private set; }
    public int Underline { get; private set; }
    public int StrikeOut { get; private set; }
    public int CharSet { get; private set; }
    public int OutPrecision { get; private set; }
    public int ClipPrecision { get; private set; }
    public int Quality { get; private set; }
    public int PitchAndFamily { get; private set; }
    public int Color { get; private set; }

    private Font() { }

    public Font(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? name = null, int? height = null, int? width = null, int? escapement = null,
        int? orientation = null, int? weight = null, int? italic = null, int? underline = null, int? strikeOut = null,
        int? charSet = null, int? outPrecision = null, int? clipPrecision = null, int? quality = null,
        int? pitchAndFamily = null, int? color = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 250);
        Height = height ?? Height;
        Width = width ?? Width;
        Escapement = escapement ?? Escapement;
        Orientation = orientation ?? Orientation;
        Weight = weight ?? Weight;
        Italic = italic ?? Italic;
        Underline = underline ?? Underline;
        StrikeOut = strikeOut ?? StrikeOut;
        CharSet = charSet ?? CharSet;
        OutPrecision = outPrecision ?? OutPrecision;
        ClipPrecision = clipPrecision ?? ClipPrecision;
        Quality = quality ?? Quality;
        PitchAndFamily = pitchAndFamily ?? PitchAndFamily;
        Color = color ?? Color;
    }
}
