namespace AlMamoun.Domain.Settings.Customization;

/// <summary>بند في تقرير تحليلي: قيمة من بطاقة، أو قيمة ثابتة. الجدول: ei000</summary>
public class AnalyticalReportItem : Entity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;

    /// <summary>نوع البند كما يرقّمه البرنامج الأصلي.</summary>
    public int Type { get; private set; }

    public int SubType { get; private set; }

    /// <summary>البطاقة التي تؤخذ منها القيمة، حسب نوع البند.</summary>
    public Guid ObjectId { get; private set; }  // ObjGUID

    public Guid StoreId { get; private set; }  // StoreGUID
    public Guid CostCenterId { get; private set; }  // CostGUID
    public decimal ConstantValue { get; private set; }
    public int Number { get; private set; }

    private readonly List<AnalyticalReportItemSource> _sources = [];

    public IReadOnlyList<AnalyticalReportItemSource> Sources => _sources;

    private AnalyticalReportItem() { }

    /// <param name="sourceIds">الأنماط التي تؤخذ منها حركات البند.</param>
    public AnalyticalReportItem(
        string name, string? latinName, int type, int subType, Guid objectId, Guid storeId, Guid costCenterId, decimal constantValue,
        IEnumerable<Guid> sourceIds)
    {
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        Type = type;
        SubType = subType;
        ObjectId = objectId;
        StoreId = storeId;
        CostCenterId = costCenterId;
        ConstantValue = constantValue;
        _sources.AddRange(sourceIds.Distinct().Select(s => new AnalyticalReportItemSource(Id, s)));
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
