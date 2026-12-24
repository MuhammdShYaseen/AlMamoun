namespace AlMamoun.Contracts.DTOs.Currencies;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record CurrencyRequest
{
    public string? Code { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>كم تساوي وحدة منها بالعملة الأساسية. العملة الأساسية سعرها 1 دائماً.</summary>
    public decimal? Rate { get; init; }
    /// <summary>اسم الجزء، مثل فلس.</summary>
    public string? PartName { get; init; }
    public string? LatinPartName { get; init; }
    /// <summary>عدد خانات الجزء.</summary>
    public int? PartPrecision { get; init; }
    /// <summary>درجة السرية المطلوبة لرؤية العملة.</summary>
    public int? Security { get; init; }
}

public sealed record CurrencyResponse(
    Guid Id, int Number, string Code, string Name, string LatinName, decimal Rate, bool IsBase,
    string PartName, string LatinPartName, int PartPrecision, int Security);

/// <summary>سعر العملة من هذا التاريخ حتى تاريخ السعر الذي يليه.</summary>
public sealed record CurrencyRateResponse(Guid Id, DateTime Date, decimal Rate);

/// <summary>يملأ سجل الأسعار من أسعار العملات المستعملة فعلاً في القيود.</summary>
public sealed record GenerateRatesRequest
{
    public required DateTime From { get; init; }
    public required DateTime To { get; init; }
    /// <summary>إذا لم تُرسل فكل العملات عدا الأساسية.</summary>
    public Guid? CurrencyId { get; init; }
    /// <summary>أي سعر يُعتمد إذا اختلف السعر داخل اليوم الواحد.</summary>
    public DailyRatePolicy Policy { get; init; } = DailyRatePolicy.Average;
    /// <summary>هل يُستبدل السعر المسجّل مسبقاً لليوم نفسه؟</summary>
    public bool Overwrite { get; init; }
}
