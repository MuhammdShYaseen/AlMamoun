namespace AlMamoun.Domain.Settings.Customization;

/// <summary>تقرير يضيفه المستخدم إلى القوائم مع ملف تصميمه. الجدول: CustomReport000</summary>
public class CustomReport : AggregateRoot
{
    public int Number { get; private set; }
    public int Type { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public string Abbreviation { get; private set; } = string.Empty;  // Abbrev
    public string LatinAbbreviation { get; private set; } = string.Empty;  // LatinAbbrev
    public string FileName { get; private set; } = string.Empty;

    /// <summary>محتوى ملف التصميم. يُحفظ كما هو ولا يُنفَّذ هنا.</summary>
    public string Template { get; private set; } = string.Empty;  // FrxFile

    public int MainMenu { get; private set; }
    public int SubMenu { get; private set; }
    public int MenuGroup { get; private set; }
    public string Notes { get; private set; } = string.Empty;

    /// <summary>درجة السرية المطلوبة لرؤية التقرير.</summary>
    public int Security { get; private set; }

    public bool ApplyStyle { get; private set; }

    private CustomReport() { }

    public CustomReport(string name, int number)
    {
        Name = NotBlank(name, Name, 250);
        Number = number;
        Security = 1;
    }

    public override string ToString() => Name;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? type = null, string? name = null, string? latinName = null, string? abbreviation = null, string? latinAbbreviation = null,
        string? fileName = null, string? template = null, string? notes = null, int? security = null, bool? applyStyle = null)
    {
        Type = type ?? Type;
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        Abbreviation = Limit(abbreviation, Abbreviation, 100);
        LatinAbbreviation = Limit(latinAbbreviation, LatinAbbreviation, 100);
        FileName = Limit(fileName, FileName, 250);
        Template = template ?? Template;
        Notes = Limit(notes, Notes, 250);
        Security = security ?? Security;
        ApplyStyle = applyStyle ?? ApplyStyle;
    }

    /// <summary>مكان التقرير في القوائم.</summary>
    public void PlaceInMenu(int? mainMenu = null, int? subMenu = null, int? menuGroup = null, int? number = null)
    {
        MainMenu = mainMenu ?? MainMenu;
        SubMenu = subMenu ?? SubMenu;
        MenuGroup = menuGroup ?? MenuGroup;
        Number = number ?? Number;
    }
}
