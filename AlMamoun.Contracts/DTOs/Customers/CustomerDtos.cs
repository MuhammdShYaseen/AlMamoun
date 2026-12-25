namespace AlMamoun.Contracts.DTOs.Customers;

/// <summary>زبون أو مورد. في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record CustomerRequest
{
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>حساب موجود للزبون. إذا لم يُرسل في الإضافة يُنشأ له حساب جديد باسمه تحت ParentAccountId.</summary>
    public Guid? AccountId { get; init; }
    /// <summary>رمز الحساب الجديد. إذا لم يُرسل يأخذ الرمز التالي تحت أبيه.</summary>
    public string? AccountCode { get; init; }
    public Guid? ParentAccountId { get; init; }
    public string? Notes { get; init; }
    /// <summary>درجة السرية المطلوبة لرؤية الزبون.</summary>
    public int? Security { get; init; }
    /// <summary>السعر الذي يباع به للزبون: 0 جملة، 1 نصف جملة، 2 تصدير، 3 موزع، 4 مفرق، 5 مستهلك.</summary>
    public int? DefaultPrice { get; init; }
    public decimal? DiscountRatio { get; init; }
    /// <summary>الحساب المقابل للحسم الممنوح للزبون.</summary>
    public Guid? ContraDiscountAccountId { get; init; }
    /// <summary>الحساب المقابل للحسم المشروط.</summary>
    public Guid? ConditionalContraDiscountAccountId { get; init; }
    public Guid? AddedValueAccountId { get; init; }
    public Guid? CostCenterId { get; init; }
    /// <summary>لا يتكرر بين زبونين.</summary>
    public string? Barcode { get; init; }
    public string? Head { get; init; }
    public Guid? PictureId { get; init; }
    /// <summary>المخفي لا يظهر في قوائم الاختيار.</summary>
    public bool? IsHidden { get; init; }

    // العنوان ووسائل الاتصال
    public string? Phone { get; init; }
    public string? Phone2 { get; init; }
    public string? Mobile { get; init; }
    public string? Fax { get; init; }
    public string? Telex { get; init; }
    public string? Pager { get; init; }
    public string? Email { get; init; }
    public string? HomePage { get; init; }
    public string? Country { get; init; }
    public string? City { get; init; }
    public string? Area { get; init; }
    public string? Street { get; init; }
    public string? Address { get; init; }
    public string? PostBox { get; init; }
    public string? ZipCode { get; init; }
    public decimal? GpsX { get; init; }
    public decimal? GpsY { get; init; }
    public decimal? GpsZ { get; init; }

    // البيانات الشخصية
    public string? Prefix { get; init; }
    public string? Suffix { get; init; }
    public string? Nationality { get; init; }
    public string? Gender { get; init; }
    public string? Certificate { get; init; }
    public string? Job { get; init; }
    public string? JobCategory { get; init; }
    public string? Hobbies { get; init; }
    public string? UserField1 { get; init; }
    public string? UserField2 { get; init; }
    public string? UserField3 { get; init; }
    public string? UserField4 { get; init; }
    public DateTime? DateOfBirth { get; init; }
    /// <summary>قيم الحقول الإضافية. في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    public IReadOnlyList<CustomFieldInput>? CustomFields { get; init; }
}

/// <summary>الزبون كما يظهر في القوائم.</summary>
public sealed record CustomerResponse(
    Guid Id, int Number, string Name, string LatinName, Guid AccountId, string AccountCode, decimal Debit, decimal Credit,
    string Phone, string Mobile, string Email, string Address, string City, string Country, bool IsHidden, string Notes)
{
    /// <summary>موجب إذا كان الزبون مديناً لنا.</summary>
    public decimal Balance => Debit - Credit;
}

/// <summary>بطاقة الزبون كاملة. معاني الحقول في CustomerRequest.</summary>
public sealed record CustomerDetails
{
    public required Guid Id { get; init; }
    public required int Number { get; init; }
    public required string Name { get; init; }
    public required string LatinName { get; init; }
    public required Guid AccountId { get; init; }
    public required string AccountCode { get; init; }
    public required decimal Debit { get; init; }
    public required decimal Credit { get; init; }
    public decimal Balance => Debit - Credit;
    public required string Notes { get; init; }
    public required int Security { get; init; }
    public required int DefaultPrice { get; init; }
    public required decimal DiscountRatio { get; init; }
    public required Guid ContraDiscountAccountId { get; init; }
    public required Guid ConditionalContraDiscountAccountId { get; init; }
    public required Guid AddedValueAccountId { get; init; }
    public required Guid CostCenterId { get; init; }
    public required string Barcode { get; init; }
    public required string Head { get; init; }
    public required Guid PictureId { get; init; }
    public required bool IsHidden { get; init; }

    // العنوان ووسائل الاتصال
    public required string Phone { get; init; }
    public required string Phone2 { get; init; }
    public required string Mobile { get; init; }
    public required string Fax { get; init; }
    public required string Telex { get; init; }
    public required string Pager { get; init; }
    public required string Email { get; init; }
    public required string HomePage { get; init; }
    public required string Country { get; init; }
    public required string City { get; init; }
    public required string Area { get; init; }
    public required string Street { get; init; }
    public required string Address { get; init; }
    public required string PostBox { get; init; }
    public required string ZipCode { get; init; }
    public required decimal GpsX { get; init; }
    public required decimal GpsY { get; init; }
    public required decimal GpsZ { get; init; }

    // البيانات الشخصية
    public required string Prefix { get; init; }
    public required string Suffix { get; init; }
    public required string Nationality { get; init; }
    public required string Gender { get; init; }
    public required string Certificate { get; init; }
    public required string Job { get; init; }
    public required string JobCategory { get; init; }
    public required string Hobbies { get; init; }
    public required string UserField1 { get; init; }
    public required string UserField2 { get; init; }
    public required string UserField3 { get; init; }
    public required string UserField4 { get; init; }
    public required DateTime? DateOfBirth { get; init; }
    /// <summary>كل الحقول الإضافية للبطاقة، ومنها الفارغة.</summary>
    public IReadOnlyList<CustomFieldValueResponse> CustomFields { get; init; } = [];
}

/// <summary>آخر سعر بيعت به المادة للزبون. يُحدَّث آلياً عند ترحيل الفواتير التي يسمح نمطها بذلك.</summary>
/// <param name="Price">سعر الوحدة المذكورة في Unit، بالعملة الأساسية.</param>
public sealed record CustomerPriceResponse(
    Guid MaterialId, string MaterialCode, string MaterialName, int Unit, decimal Price, decimal Discount, decimal Extra,
    Guid CurrencyId, decimal CurrencyRate, DateTime Date);
