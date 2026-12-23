using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Application.Materials;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record MaterialRequest
{
    public string? Code { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    public Guid? GroupId { get; init; }
    public MaterialType? Type { get; init; }
    public string? Barcode { get; init; }

    public string? Unit1 { get; init; }
    public string? Unit2 { get; init; }
    /// <summary>كم من الوحدة الأولى في الوحدة الثانية.</summary>
    public decimal? Unit2Factor { get; init; }
    public string? Unit3 { get; init; }
    public decimal? Unit3Factor { get; init; }

    /// <summary>أسعار البيع للوحدة الأولى، بالعملة الأساسية. أسعار الوحدتين الأخريين تحسب منها حسب المعامل.</summary>
    public decimal? WholePrice { get; init; }
    public decimal? HalfPrice { get; init; }
    public decimal? ExportPrice { get; init; }
    public decimal? VendorPrice { get; init; }
    public decimal? RetailPrice { get; init; }
    public decimal? EndUserPrice { get; init; }

    /// <summary>نسبة الضريبة المئوية.</summary>
    public decimal? VatRatio { get; init; }

    public decimal? LowLimit { get; init; }
    public decimal? HighLimit { get; init; }
    public decimal? OrderLimit { get; init; }

    /// <summary>عند تفعيله يصبح إدخال الأرقام التسلسلية إلزامياً في كل فاتورة على المادة.</summary>
    public bool? HasSerialNumbers { get; init; }
    /// <summary>عند تفعيله يصبح تاريخ الصلاحية إلزامياً في كل فاتورة على المادة.</summary>
    public bool? HasExpireDate { get; init; }
}

public sealed record MaterialResponse(
    Guid Id, string Code, string Name, string LatinName, Guid GroupId, MaterialType Type, string Barcode,
    string Unit1, string Unit2, decimal Unit2Factor, string Unit3, decimal Unit3Factor,
    decimal WholePrice, decimal HalfPrice, decimal ExportPrice, decimal VendorPrice, decimal RetailPrice, decimal EndUserPrice,
    decimal VatRatio, decimal Quantity, decimal AveragePrice, decimal LastPrice);

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record MaterialGroupRequest
{
    public string? Code { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>للإضافة فقط. لتغيير الأب بعدها استخدم النقل.</summary>
    public Guid? ParentId { get; init; }
    public decimal? VatRatio { get; init; }
    public string? Notes { get; init; }
}

public sealed record MaterialGroupResponse(Guid Id, string Code, string Name, string LatinName, Guid ParentId, decimal VatRatio);
