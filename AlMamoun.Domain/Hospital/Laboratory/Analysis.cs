namespace AlMamoun.Domain.Hospital.Laboratory;

/// <summary>تحليل مخبري. الجدول: hosAnalysis000</summary>
public class Analysis : CardEntity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public int Type { get; private set; }  // type
    public decimal Price { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public decimal ExternalPrice { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public decimal CurrencyRate { get; private set; }  // CurrencyVal

    protected override int NameLength => 100;

    private Analysis() { }

    public Analysis(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        int? type = null, decimal? price = null, string? notes = null, decimal? externalPrice = null,
        Guid? currencyId = null, decimal? currencyRate = null)
    {
        SetCard(code, name, latinName, number, security);
        Type = type ?? Type;
        Price = price ?? Price;
        Notes = Limit(notes, Notes, 100);
        ExternalPrice = externalPrice ?? ExternalPrice;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
    }

    /// <param name="newParentIsUsed">هل التحليل الأب مستخدم في طلبات؟</param>
    public void MoveTo(Guid newParentId, Func<Guid, Guid?> parentOf, bool newParentIsUsed)
    {
        Hierarchy.EnsureValidParent(Id, newParentId, parentOf, "MamE0513", "MamE0513");
        Ensure(!newParentIsUsed, "MamE0514", Messages.AnalysisParentInUse);
        ParentId = newParentId;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0506", Messages.AnalysisInUse, this);
}
