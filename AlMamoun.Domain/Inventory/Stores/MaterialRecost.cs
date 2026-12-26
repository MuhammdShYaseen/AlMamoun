namespace AlMamoun.Domain.Inventory.Stores;

/// <summary>بطاقة إعادة تكليف مواد: فاتورة تخرجها بكلفتها، وأخرى تعيدها بالكلفة الجديدة. الجدول: RecostMaterials000</summary>
public class MaterialRecost : AggregateRoot, IBranchDocument
{
    /// <summary>اسما نمطي الفاتورتين كما يعرفهما البرنامج الأصلي: حساب وسطي الفترة يبحث عن نمط الإدخال باسمه. المصدر: fnCalcOutbalanceAveragePrice.</summary>
    public const string InTypeName = "إدخال تكلفة", OutTypeName = "إخراج تكلفة";

    public int Number { get; private set; }
    public Guid InBillId { get; private set; }  // InBillGuid
    public Guid OutBillId { get; private set; }  // OutBillGuid

    /// <summary>فارغ إذا كانت البطاقة لكل المستودعات.</summary>
    public Guid StoreId { get; private set; }  // StoreGuid

    public Guid BranchId { get; private set; }  // BranchGuid
    public int Security { get; private set; }
    public DateTime Date { get; private set; } = NoDate;

    private MaterialRecost() { }

    public MaterialRecost(int number, DateTime date, Guid storeId, Guid branchId, Guid outBillId, Guid inBillId)
    {
        Number = number;
        Date = date;
        StoreId = storeId;
        BranchId = branchId;
        OutBillId = NotEmpty(outBillId);
        InBillId = NotEmpty(inBillId);
        Security = 1;
    }

    public void SetBranch(Guid branchId) => BranchId = branchId;
}
