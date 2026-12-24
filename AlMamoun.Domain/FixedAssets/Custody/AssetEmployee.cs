namespace AlMamoun.Domain.FixedAssets.Custody;

/// <summary>موظف يستلم عهدة. الجدول: AssetEmployee000</summary>
public class AssetEmployee : AggregateRoot, IBranchDocument
{
    public int Number { get; private set; }
    public int Security { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public Guid BranchId { get; private set; }  // BranchGuid
    public string Phone { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;

    private AssetEmployee() { }

    public AssetEmployee(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    public void SetBranch(Guid branchId) => BranchId = branchId;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? security = null, string? name = null, string? latinName = null,
        Guid? branchId = null, string? phone = null, string? address = null)
    {
        Number = number ?? Number;
        Security = security ?? Security;
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        BranchId = branchId ?? BranchId;
        Phone = Limit(phone, Phone, 250);
        Address = Limit(address, Address, 250);
    }
}
