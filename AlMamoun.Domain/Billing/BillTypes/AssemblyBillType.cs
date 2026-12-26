namespace AlMamoun.Domain.Billing.BillTypes;

/// <summary>
/// نمط فاتورة تجميع: نمط يخرج المكوّنات، ونمط يدخل المادة المجمّعة، ونمط بيع اختياري تُباع به. الجدول: AssemBillType000
/// </summary>
public class AssemblyBillType : AggregateRoot
{
    public Guid OutTypeId { get; private set; }  // OutTypeGUID
    public Guid InTypeId { get; private set; }  // InTypeGUID

    /// <summary>لا يقرؤه أي إجراء في القاعدة الأصلية، فيبقى كما جاء.</summary>
    public Guid FinalVirtualTypeId { get; private set; }  // FinalVirtualTypeGUID

    /// <summary>نمط الفاتورة النهائية. Guid.Empty: التجميع إلى المستودع فقط.</summary>
    public Guid FinalTypeId { get; private set; }  // FinalTypeGUID
    public string Name { get; private set; } = string.Empty;
    public string Abbreviation { get; private set; } = string.Empty;  // AbbName
    public string LatinName { get; private set; } = string.Empty;
    public string LatinAbbreviation { get; private set; } = string.Empty;  // AbbLatinName

    // خيارات ثلاثة تنفذها شاشة البرنامج الأصلي، ولا أثر لها في إجراءاته، فتبقى كما جاءت
    public int DefaultTypePrice { get; private set; }  // bDefTypePrice
    public int OldAssemblyType { get; private set; }  // bOldAssemType
    public int AllowModify { get; private set; }  // bAllowModify

    private AssemblyBillType() { }

    public AssemblyBillType(Guid outTypeId, Guid inTypeId, string name)
    {
        OutTypeId = NotEmpty(outTypeId);
        InTypeId = NotEmpty(inTypeId);
        Name = NotBlank(name, Name, 250);
    }

    public override string ToString() => Name;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? name = null, string? latinName = null, string? abbreviation = null, string? latinAbbreviation = null)
    {
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        Abbreviation = Limit(abbreviation, Abbreviation, 250);
        LatinAbbreviation = Limit(latinAbbreviation, LatinAbbreviation, 250);
    }

    /// <param name="type">null يلغي الفاتورة النهائية.</param>
    public void SetFinalType(BillType? type)
    {
        Ensure(type is null or { Group: BillTypeGroup.Standard, IsOutput: true }, "AssemblyFinalType", Messages.AssemblyFinalTypeInvalid, type?.Name ?? "");
        FinalTypeId = type?.Id ?? Guid.Empty;
    }
}
