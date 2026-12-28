namespace AlMamoun.Domain.Orders;

/// <summary>تقييم عينة مادة من مورد. الجدول: EVM000</summary>
public class MaterialEvaluation : AggregateRoot
{
    public int Number { get; private set; }
    /// <summary>المورد. من بطاقات الزبائن.</summary>
    public Guid SupplierCustomerId { get; private set; }  // SupplierGuid
    /// <summary>اسم المورد يوم التقييم.</summary>
    public string SupplierName { get; private set; } = string.Empty;
    public Guid MaterialId { get; private set; }  // MatGuid
    public string MaterialName { get; private set; } = string.Empty;  // MatName
    public string SampleType { get; private set; } = string.Empty;
    /// <summary>القسم الذي طلب العينة.</summary>
    public string OrderDept { get; private set; } = string.Empty;
    public DateTime DeliverDate { get; private set; } = NoDate;  // DileverDate
    public DateTime EvaluationDate { get; private set; } = NoDate;  // EvalSampleDate
    public int Security { get; private set; }

    private readonly List<MaterialEvaluationTest> _tests = [];

    public IReadOnlyList<MaterialEvaluationTest> Tests => _tests;

    private MaterialEvaluation() { }

    public MaterialEvaluation(int number)
    {
        Number = number;
    }

    public void SetSupplier(Guid supplierId, string name)
    {
        SupplierCustomerId = NotEmpty(supplierId);
        SupplierName = Limit(name, SupplierName, 255);
    }

    public void SetMaterial(Guid materialId, string name)
    {
        MaterialId = NotEmpty(materialId);
        MaterialName = Limit(name, MaterialName, 255);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? sampleType = null, string? orderDept = null, DateTime? deliverDate = null, DateTime? evaluationDate = null)
    {
        SampleType = Limit(sampleType, SampleType, 255);
        OrderDept = Limit(orderDept, OrderDept, 255);
        DeliverDate = deliverDate ?? DeliverDate;
        EvaluationDate = evaluationDate ?? EvaluationDate;
    }

    public void SetTests(IEnumerable<(string? SampleNumber, string TestType, string? Result, string? State, string? Remarks)> tests)
    {
        _tests.Clear();
        _tests.AddRange(tests.Select(t => new MaterialEvaluationTest(Id, t.SampleNumber, t.TestType, t.Result, t.State, t.Remarks)));
    }
}
