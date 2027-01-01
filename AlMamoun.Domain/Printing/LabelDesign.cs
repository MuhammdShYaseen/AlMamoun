namespace AlMamoun.Domain.Printing;

/// <summary>تصميم لصاقة. المصدر: repGetDesign. الجدول: ds000</summary>
public class LabelDesign : AggregateRoot
{
    public int Number { get; private set; }
    public int Type { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public int Width { get; private set; }
    public int Height { get; private set; }

    private readonly List<LabelField> _fields = [];
    public IReadOnlyList<LabelField> Fields => _fields;

    private LabelDesign() { }

    public LabelDesign(int type, string name)
    {
        Type = type;
        Name = NotBlank(name, Name, 250);
    }

    public override string ToString() => Name;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? type = null, string? name = null, string? latinName = null, int? width = null, int? height = null)
    {
        Number = number ?? Number;
        Type = type ?? Type;
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        Width = width ?? Width;
        Height = height ?? Height;
    }

    /// <summary>القائمة الممررة تحل محل السابقة كلها.</summary>
    public void SetFields(IReadOnlyList<LabelField> fields)
    {
        _fields.Clear();
        foreach (var item in fields)
            item.AttachTo(Id);
        _fields.AddRange(fields);
    }
}
