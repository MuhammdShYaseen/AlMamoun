namespace AlMamoun.Domain.Orders;

/// <summary>تقييم مورد، لطلبية شراء أو له عامة. الجدول: EVS000</summary>
public class SupplierEvaluation : AggregateRoot
{
    public int Number { get; private set; }
    /// <summary>المورد. من بطاقات الزبائن.</summary>
    public Guid SupplierCustomerId { get; private set; }  // SupplierGuid
    /// <summary>اسم المورد يوم التقييم.</summary>
    public string SupplierName { get; private set; } = string.Empty;
    public Guid OrderTypeId { get; private set; }  // POTypeGuid
    public string OrderTypeName { get; private set; } = string.Empty;  // POTypeName
    public int OrderNumber { get; private set; }  // PONumber
    public DateTime Date { get; private set; } = NoDate;
    public string Remarks { get; private set; } = string.Empty;
    public int Security { get; private set; }

    private readonly List<SupplierEvaluationItem> _items = [];

    public IReadOnlyList<SupplierEvaluationItem> Items => _items;

    private SupplierEvaluation() { }

    public SupplierEvaluation(int number)
    {
        Number = number;
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(DateTime? date = null, string? remarks = null)
    {
        Date = date ?? Date;
        Remarks = Limit(remarks, Remarks, 1000);
    }

    public void SetSupplier(Guid supplierId, string name)
    {
        SupplierCustomerId = NotEmpty(supplierId);
        SupplierName = Limit(name, SupplierName, 250);
    }

    /// <summary>طلبية الشراء التي يخصها التقييم، أو قيم فارغة.</summary>
    public void SetOrder(Guid orderTypeId, string typeName, int orderNumber)
    {
        OrderTypeId = orderTypeId;
        OrderTypeName = Limit(typeName, OrderTypeName, 250);
        OrderNumber = orderNumber;
    }

    public void SetItems(IEnumerable<(Guid CriterionId, int Degree, string? Remarks)> items)
    {
        _items.Clear();
        foreach (var (criterionId, degree, remarks) in items)
        {
            Ensure(degree >= 0 && _items.All(i => i.CriterionId != criterionId), "EvaluationDegrees", Messages.EvaluationDegreesInvalid);
            _items.Add(new SupplierEvaluationItem(Id, criterionId, degree, remarks));
        }
        Ensure(_items.Count > 0, "EvaluationDegrees", Messages.EvaluationDegreesInvalid);
    }

    /// <summary>متوسط الدرجات مرجّحاً بأهمية المعايير. مستنتج: القاعدة الأصلية تعيد الدرجات والأهمية دون حساب.</summary>
    public decimal Score(Func<Guid, SupplierEvaluationCriterion?> criterionOf)
    {
        var graded = _items.ConvertAll(i => (i.Degree, Importance: Math.Max(0, criterionOf(i.CriterionId)?.Importance ?? 0)));
        var weight = graded.Sum(g => g.Importance);
        return graded.Count == 0 ? 0 : weight == 0 ? (decimal)graded.Average(g => g.Degree) : graded.Sum(g => (decimal)g.Degree * g.Importance) / weight;
    }
}
