namespace AlMamoun.Domain.ProfitCenters;

/// <summary>مركز ربحية رئيسي. الجدول: MainProfitCenter000</summary>
public class MainProfitCenter : CardEntity
{
    public Guid ParentId { get; private set; }  // ParentGuid

    private MainProfitCenter() { }

    public MainProfitCenter(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        Guid? parentId = null)
    {
        SetCard(code, name, latinName, number, security);
        ParentId = parentId ?? ParentId;
    }
}
