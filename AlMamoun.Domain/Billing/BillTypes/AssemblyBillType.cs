namespace AlMamoun.Domain.Billing.BillTypes;

/// <summary>نمط فاتورة تجميع. الجدول: AssemBillType000</summary>
public class AssemblyBillType : AggregateRoot
{
    public Guid OutTypeId { get; private set; }  // OutTypeGUID
    public Guid InTypeId { get; private set; }  // InTypeGUID
    public Guid FinalVirtualTypeId { get; private set; }  // FinalVirtualTypeGUID
    public Guid FinalTypeId { get; private set; }  // FinalTypeGUID
    public string Name { get; private set; } = string.Empty;
    public string AbbreviationName { get; private set; } = string.Empty;  // AbbName
    public string LatinName { get; private set; } = string.Empty;
    public string AbbreviationLatinName { get; private set; } = string.Empty;  // AbbLatinName
    public int DefaultTypePrice { get; private set; }  // bDefTypePrice
    public int OldAssemblyType { get; private set; }  // bOldAssemType
    public int AllowModify { get; private set; }  // bAllowModify

    private AssemblyBillType() { }

    public AssemblyBillType(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? outTypeId = null, Guid? inTypeId = null, Guid? finalVirtualTypeId = null, Guid? finalTypeId = null,
        string? name = null, string? abbreviationName = null, string? latinName = null,
        string? abbreviationLatinName = null, int? defaultTypePrice = null, int? oldAssemblyType = null,
        int? allowModify = null)
    {
        OutTypeId = outTypeId ?? OutTypeId;
        InTypeId = inTypeId ?? InTypeId;
        FinalVirtualTypeId = finalVirtualTypeId ?? FinalVirtualTypeId;
        FinalTypeId = finalTypeId ?? FinalTypeId;
        Name = NotBlank(name, Name, 250);
        AbbreviationName = Limit(abbreviationName, AbbreviationName, 250);
        LatinName = Limit(latinName, LatinName, 250);
        AbbreviationLatinName = Limit(abbreviationLatinName, AbbreviationLatinName, 250);
        DefaultTypePrice = defaultTypePrice ?? DefaultTypePrice;
        OldAssemblyType = oldAssemblyType ?? OldAssemblyType;
        AllowModify = allowModify ?? AllowModify;
    }
}
