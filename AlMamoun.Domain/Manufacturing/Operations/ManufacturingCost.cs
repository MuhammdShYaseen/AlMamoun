namespace AlMamoun.Domain.Manufacturing.Operations;

/// <summary>كلفة إضافية على عملية التصنيع. الجدول: MX000</summary>
public class ManufacturingCost : Entity
{
    public int Type { get; private set; }
    public int Number { get; private set; }
    public decimal Discount { get; private set; }
    public decimal Extra { get; private set; }
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public string Notes { get; private set; } = string.Empty;
    public int Flag { get; private set; }
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid AccountId { get; private set; }  // AccountGUID
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public string Class { get; private set; } = string.Empty;
    public Guid CostCenterId { get; private set; }  // CostGUID
    public Guid ContraAccountId { get; private set; }  // ContraAccGUID
    public Guid ReadyMaterialId { get; private set; }  // ReadyMatGUID
    public bool IsValue { get; private set; }
    public bool IsRatio { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? type = null, decimal? discount = null, decimal? extra = null, decimal? currencyRate = null,
        string? notes = null, int? flag = null, Guid? accountId = null, Guid? currencyId = null,
        string? @class = null, Guid? costCenterId = null, Guid? contraAccountId = null, Guid? readyMaterialId = null,
        bool? isValue = null, bool? isRatio = null)
    {
        Type = type ?? Type;
        Discount = discount ?? Discount;
        Extra = extra ?? Extra;
        CurrencyRate = currencyRate ?? CurrencyRate;
        Notes = Limit(notes, Notes, 250);
        Flag = flag ?? Flag;
        AccountId = accountId ?? AccountId;
        CurrencyId = currencyId ?? CurrencyId;
        Class = Limit(@class, Class, 250);
        CostCenterId = costCenterId ?? CostCenterId;
        ContraAccountId = contraAccountId ?? ContraAccountId;
        ReadyMaterialId = readyMaterialId ?? ReadyMaterialId;
        IsValue = isValue ?? IsValue;
        IsRatio = isRatio ?? IsRatio;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
