namespace AlMamoun.Contracts.DTOs.Stores;

/// <summary>مادة في كرتونة أو في عدة كراتين متتالية متماثلة. الكرتونة التي فيها عدة مواد لها سطر لكل مادة بالرقم نفسه.</summary>
public sealed record PackingListLine
{
    public required Guid MaterialId { get; init; }
    public required int FromCarton { get; init; }
    /// <summary>إذا لم يُرسل فهي كرتونة واحدة.</summary>
    public int? ToCarton { get; init; }
    public MaterialUnit Unit { get; init; } = MaterialUnit.First;
    /// <summary>الكمية في الكرتونة الواحدة بوحدة السطر.</summary>
    public required decimal Quantity { get; init; }
    /// <summary>وزن الكرتونة الواحدة. إذا كان فيها عدة مواد فلكل سطر حصته.</summary>
    public decimal Weight { get; init; }
    public decimal Length { get; init; }
    public decimal Width { get; init; }
    public decimal Height { get; init; }
    public string? Notes { get; init; }
    /// <summary>حتى 6 أرقام حرة.</summary>
    public IReadOnlyList<decimal> Numbers { get; init; } = [];
    /// <summary>حتى 4 نصوص حرة.</summary>
    public IReadOnlyList<string> Texts { get; init; } = [];
    /// <summary>حتى تاريخين حرّين.</summary>
    public IReadOnlyList<DateTime?> Dates { get; init; } = [];
}

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record PackingListRequest
{
    public string? Code { get; init; }
    /// <summary>إذا لم يُرسل عند الإضافة: تاريخ الفاتورة، وإلا فاليوم.</summary>
    public DateTime? Date { get; init; }
    public string? Notes { get; init; }
    /// <summary>الفاتورة التي تُعبّأ موادها. Guid.Empty يلغي الربط.</summary>
    public Guid? BillId { get; init; }
    public Guid? BranchId { get; init; }
    /// <summary>القائمة المرسلة تحل محل السابقة كلها.</summary>
    public IReadOnlyList<PackingListLine>? Items { get; init; }
    /// <summary>حتى 5 أرقام حرة.</summary>
    public IReadOnlyList<decimal>? Numbers { get; init; }
    /// <summary>حتى 4 نصوص حرة.</summary>
    public IReadOnlyList<string>? Texts { get; init; }
    /// <summary>حتى 3 تواريخ حرة.</summary>
    public IReadOnlyList<DateTime?>? Dates { get; init; }
}

/// <param name="TotalCartons">الكرتونة التي فيها عدة مواد تُحسب مرة واحدة.</param>
/// <param name="TotalQuantity">بالوحدة الأولى لكل مادة.</param>
public sealed record PackingListSummary(
    Guid Id, int Number, string Code, DateTime Date, Guid? BillId, int? BillNumber, decimal TotalCartons, decimal TotalQuantity, Guid BranchId,
    string Notes);

/// <param name="TotalQuantity">الكمية في كل كراتين السطر بوحدته.</param>
public sealed record PackingListItemResponse(int Number, string MaterialCode, string MaterialName, decimal TotalQuantity, PackingListLine Line);

/// <summary>مقارنة ما عُبّئ في هذه القائمة بالفاتورة. الكميات بالوحدة الأولى، والهدايا ضمنها.</summary>
public sealed record PackingDifference(Guid MaterialId, string Code, string Name, decimal BillQuantity, decimal PackedQuantity)
{
    /// <summary>موجب: بقي منها ما لم يُعبّأ. سالب: عُبّئ أكثر من الفاتورة.</summary>
    public decimal Remaining => BillQuantity - PackedQuantity;
}

/// <param name="Differences">المواد التي لا تطابق كميتها الفاتورة. فارغة إذا تطابقت أو لم تكن هناك فاتورة.</param>
public sealed record PackingListDetails(
    PackingListSummary Summary, decimal TotalWeight, IReadOnlyList<PackingListItemResponse> Items, IReadOnlyList<PackingDifference> Differences,
    IReadOnlyList<decimal> Numbers, IReadOnlyList<string> Texts, IReadOnlyList<DateTime?> Dates);
