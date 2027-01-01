namespace AlMamoun.Domain.Accounting.CostCenters;

/// <summary>مركز كلفة. الجدول: co000</summary>
public class CostCenter : CardEntity, IGuardedCard
{
    Guid IGuardedCard.ParentCardId => ParentId;

    public string Notes { get; private set; } = string.Empty;
    public decimal Debit { get; private set; }
    public decimal Credit { get; private set; }
    public CostCenterType Type { get; private set; }
    public decimal Number1 { get; private set; }  // Num1
    public decimal Number2 { get; private set; }  // Num2
    public Guid ParentId { get; private set; }  // ParentGUID
    public long BranchMask { get; private set; }  // branchMask
    public bool IsChangeableRatio { get; private set; }

    private CostCenter() { }

    public CostCenter(string code, string name)
    {
        SetCard(code, name);
    }

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        string? notes = null, CostCenterType? type = null, decimal? number1 = null, decimal? number2 = null,
        long? branchMask = null, bool? isChangeableRatio = null)
    {
        SetCard(code, name, latinName, number, security);
        Notes = Limit(notes, Notes, 250);
        Type = type ?? Type;
        Number1 = number1 ?? Number1;
        Number2 = number2 ?? Number2;
        BranchMask = branchMask ?? BranchMask;
        IsChangeableRatio = isChangeableRatio ?? IsChangeableRatio;
    }

    public decimal Balance => Debit - Credit;

    public bool HasItems => Type is CostCenterType.Composite or CostCenterType.Distributive;

    /// <param name="inUse">هل للمركز أبناء أو عليه أسطر قيود؟</param>
    public void EnsureCanChangeType(CostCenterType newType, bool inUse) =>
        Ensure(newType == Type || !inUse, "CardType", Messages.CardTypeLocked, this);

    /// <summary>الفروع مراكز عادية فقط: التوزيع والتجميع على مستوى واحد. المصدر: fnGetCostsList و prcNote_genEntry.</summary>
    public void EnsureCanContain(CostCenter item) =>
        Ensure(item.Type == CostCenterType.Normal, "CompositeItems", Messages.CompositeItemNotAllowed, item, this);

    /// <summary>قيد المركز التجميعي أو التوزيعي يُسجّل على فروعه، فالموازنة عليها لا عليه.</summary>
    public void EnsureCanHaveBudget() =>
        Ensure(!HasItems, "BudgetCostCenter", Messages.BudgetCostCenterInvalid, this);

    public void MoveTo(Guid newParentId, Func<Guid, Guid?> parentOf)
    {
        Hierarchy.EnsureValidParent(Id, newParentId, parentOf, "MamE0091", "MamE0092");
        ParentId = newParentId;
    }

    public void EnsureCanDelete(bool hasChildren, bool isUsed)
    {
        Ensure(!hasChildren, "MamE0093", Messages.CostCenterHasChildren, this);
        Ensure(!isUsed, "MamE0094", Messages.CostCenterInUse, this);
    }

    /// <summary>للصيانة فقط: يستبدل الرصيد المخزن بالرصيد المحسوب من القيود المرحّلة.</summary>
    public void CorrectBalance(decimal debit, decimal credit)
    {
        Debit = debit;
        Credit = credit;
    }

    internal void ApplyPosting(decimal debit, decimal credit)
    {
        Debit += debit;
        Credit += credit;
    }
}
