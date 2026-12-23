namespace AlMamoun.Domain.Orders;

/// <summary>تقييم عينة مادة. الجدول: EVM000</summary>
public class MaterialEvaluation : AggregateRoot
{
    public int Number { get; private set; }
    public Guid SupplierId { get; private set; }  // SupplierGuid
    public string SupplierName { get; private set; } = string.Empty;
    public Guid MaterialId { get; private set; }  // MatGuid
    public string MaterialName { get; private set; } = string.Empty;  // MatName
    public string SampleType { get; private set; } = string.Empty;
    public string OrderDept { get; private set; } = string.Empty;
    public DateTime DeliverDate { get; private set; } = NoDate;  // DileverDate
    public DateTime EvaluationSampleDate { get; private set; } = NoDate;  // EvalSampleDate
    public int Security { get; private set; }

    private MaterialEvaluation() { }

    public MaterialEvaluation(Guid supplierId, Guid materialId)
    {
        SupplierId = NotEmpty(supplierId);
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? supplierName = null, string? materialName = null, string? sampleType = null,
        string? orderDept = null, DateTime? deliverDate = null, DateTime? evaluationSampleDate = null,
        int? security = null)
    {
        Number = number ?? Number;
        SupplierName = Limit(supplierName, SupplierName, 255);
        MaterialName = Limit(materialName, MaterialName, 255);
        SampleType = Limit(sampleType, SampleType, 255);
        OrderDept = Limit(orderDept, OrderDept, 255);
        DeliverDate = deliverDate ?? DeliverDate;
        EvaluationSampleDate = evaluationSampleDate ?? EvaluationSampleDate;
        Security = security ?? Security;
    }

    private readonly List<MaterialEvaluationTest> _tests = [];

    public IReadOnlyList<MaterialEvaluationTest> Tests => _tests;

    public void AddTest(MaterialEvaluationTest test)
    {
        test.AttachTo(Id);
        _tests.Add(test);
    }

    public void RemoveTest(Guid id) => _tests.RemoveAll(x => x.Id == id);
}
