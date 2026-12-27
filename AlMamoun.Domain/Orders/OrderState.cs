using AlMamoun.Domain.Billing.BillTypes;

namespace AlMamoun.Domain.Orders;

/// <summary>حالة من حالات الطلبيات، تنتقل الكميات بينها بالترتيب. الجدول: oit000</summary>
public class OrderState : AggregateRoot
{
    /// <summary>يساوي Sequence: الأصل يعرف الحالة الأولى مرة بهذا (fnOrderIsAnyItemPosted) ومرة بذاك (fnGetInitialState).</summary>
    public int Number { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public OrderDirection Direction { get; private set; }  // Type
    /// <summary>ترتيب الحالة بين حالات الجهة نفسها.</summary>
    public int Sequence { get; private set; }  // PostQty
    public OrderStateOperation Operation { get; private set; }
    public int Security { get; private set; }
    /// <summary>نمط الفاتورة المولّدة، أو نمط إخراج المناقلة.</summary>
    public Guid GeneratedTypeId { get; private set; }  // BillGuid
    /// <summary>الكمية التي تصل إلى الحالة تُعدّ منجزة من الطلبية.</summary>
    public bool CountsAsCompleted { get; private set; }  // QtyStageCompleted
    /// <summary>لا يُسمح بتغيير النمط عند التوليد.</summary>
    public bool IsGeneratedTypeFixed { get; private set; }  // FixedDefaultBillType
    /// <summary>لا يقرؤه أي إجراء في القاعدة الأصلية. يبقى كما جاء.</summary>
    public int BillTypeCode { get; private set; }  // BillType

    private OrderState() { }

    public OrderState(OrderDirection direction, string name, int sequence)
    {
        Direction = direction;
        Name = NotBlank(name, Name, 250);
        MoveTo(sequence);
    }

    public override string ToString() => Name;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? name = null, string? latinName = null, bool? countsAsCompleted = null)
    {
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        CountsAsCompleted = countsAsCompleted ?? CountsAsCompleted;
    }

    public void MoveTo(int sequence) => Number = Sequence = sequence;

    /// <summary>هل يصلح النمط لما تولّده هذه العملية؟</summary>
    private bool Suits(OrderStateOperation operation, BillType type) => operation switch
    {
        OrderStateOperation.Bill => !type.IsOrder && !type.IsPaired && type.IsInput == (Direction == OrderDirection.Purchase),
        OrderStateOperation.Transfer => type.Group == BillTypeGroup.TransferOutput,
        _ => false
    };

    /// <summary>يفحص النمط الذي اختاره المستخدم عند التوليد.</summary>
    public void EnsureCanGenerate(BillType type)
    {
        Ensure(Suits(Operation, type), "OrderStateOperation", Messages.OrderStateOperationInvalid, Name);
        Ensure(!IsGeneratedTypeFixed || type.Id == GeneratedTypeId, "OrderGeneratedType", Messages.OrderGeneratedTypeFixed, Name);
    }

    /// <param name="generatedType">النمط المقترح عند التوليد، أو null إذا كان المستخدم يختاره كل مرة.</param>
    public void SetOperation(OrderStateOperation operation, BillType? generatedType, bool isTypeFixed)
    {
        Ensure(Enum.IsDefined(operation) && (generatedType is null ? !isTypeFixed : Suits(operation, generatedType)), "OrderStateOperation", Messages.OrderStateOperationInvalid, Name);
        Operation = operation;
        GeneratedTypeId = generatedType?.Id ?? Guid.Empty;
        IsGeneratedTypeFixed = isTypeFixed;
    }
}
