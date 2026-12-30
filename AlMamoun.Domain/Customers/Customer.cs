namespace AlMamoun.Domain.Customers;

/// <summary>زبون أو مورد. الجدول: cu000</summary>
public class Customer : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public string CustomerName { get; private set; } = string.Empty;
    public string Nationality { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string Phone1 { get; private set; } = string.Empty;
    public string Phone2 { get; private set; } = string.Empty;
    public string Fax { get; private set; } = string.Empty;  // FAX
    public string Telex { get; private set; } = string.Empty;  // TELEX
    public string Notes { get; private set; } = string.Empty;
    public int UseFlag { get; private set; }  // UseFlag (float)
    public DateTime CheckDate { get; private set; } = NoDate;
    public int Security { get; private set; }
    public int Type { get; private set; }
    public decimal DiscountRatio { get; private set; }  // DiscRatio
    public int DefaultPrice { get; private set; }  // DefPrice
    /// <summary>سعر البيع الذي يعنيه الرقم في DefaultPrice، أو null إذا لم يكن أحد الأسعار الستة.</summary>
    public MaterialPriceType? PriceType => DefaultPrice switch
    {
        0 => MaterialPriceType.Whole,
        1 => MaterialPriceType.Half,
        2 => MaterialPriceType.Export,
        3 => MaterialPriceType.Vendor,
        4 => MaterialPriceType.Retail,
        5 => MaterialPriceType.EndUser,
        _ => null
    };
    public int State { get; private set; }
    public string LatinName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;  // EMail
    public string HomePage { get; private set; } = string.Empty;
    public string Prefix { get; private set; } = string.Empty;
    public string Suffix { get; private set; } = string.Empty;
    public decimal GpsX { get; private set; }  // GPSX
    public decimal GpsY { get; private set; }  // GPSY
    public decimal GpsZ { get; private set; }  // GPSZ
    public string Area { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string Street { get; private set; } = string.Empty;
    public string PostBox { get; private set; } = string.Empty;  // POBox
    public string ZipCode { get; private set; } = string.Empty;
    public string Mobile { get; private set; } = string.Empty;
    public string Pager { get; private set; } = string.Empty;
    public string Country { get; private set; } = string.Empty;
    public string Hobbies { get; private set; } = string.Empty;  // Hoppies
    public string Gender { get; private set; } = string.Empty;
    public string Certificate { get; private set; } = string.Empty;
    public DateTime DateOfBirth { get; private set; } = NoDate;
    public string Job { get; private set; } = string.Empty;
    public string JobCategory { get; private set; } = string.Empty;
    public string UserField1 { get; private set; } = string.Empty;  // UserFld1
    public string UserField2 { get; private set; } = string.Empty;  // UserFld2
    public string UserField3 { get; private set; } = string.Empty;  // UserFld3
    public string UserField4 { get; private set; } = string.Empty;  // UserFld4
    public Guid PictureId { get; private set; }  // PictureGUID
    public Guid AccountId { get; private set; }  // AccountGUID
    public string Barcode { get; private set; } = string.Empty;  // BarCode
    public int GlnFlag { get; private set; }  // GLNFlag
    public bool Hide { get; private set; }  // bHide
    public Guid ContraDiscountAccountId { get; private set; }  // ContraDiscAccGUID
    public Guid ConditionalContraDiscountAccountId { get; private set; }  // ConditionalContraDiscAccGUID
    public Guid AddedValueAccountId { get; private set; }  // AddedValueAccountGUID
    public Guid CostCenterId { get; private set; }  // CostGUID
    public string Head { get; private set; } = string.Empty;

    /// <summary>قيمة حقل تُجمع حسبه التقارير.</summary>
    public string TextOf(CustomerField field) => field switch
    {
        CustomerField.Country => Country,
        CustomerField.City => City,
        CustomerField.Area => Area,
        CustomerField.Street => Street,
        CustomerField.Address => Address,
        CustomerField.Nationality => Nationality,
        CustomerField.Job => Job,
        CustomerField.JobCategory => JobCategory,
        CustomerField.DiscountRatio => DiscountRatio == 0 ? "" : DiscountRatio.ToString("0.####", System.Globalization.CultureInfo.InvariantCulture),
        _ => Notes
    };

    private Customer() { }

    public Customer(string customerName, Guid accountId)
    {
        CustomerName = NotBlank(customerName, CustomerName, 250);
        AccountId = NotEmpty(accountId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? customerName = null, string? notes = null, int? useFlag = null,
        DateTime? checkDate = null, int? security = null, int? type = null, decimal? discountRatio = null,
        int? defaultPrice = null, int? state = null, string? latinName = null, Guid? pictureId = null,
        string? barcode = null, int? glnFlag = null, bool? hide = null, Guid? contraDiscountAccountId = null,
        Guid? conditionalContraDiscountAccountId = null, Guid? addedValueAccountId = null, Guid? costCenterId = null,
        string? head = null)
    {
        Number = number ?? Number;
        CustomerName = NotBlank(customerName, CustomerName, 250);
        Notes = Limit(notes, Notes, 250);
        UseFlag = useFlag ?? UseFlag;
        CheckDate = checkDate ?? CheckDate;
        Security = security ?? Security;
        Type = type ?? Type;
        DiscountRatio = discountRatio ?? DiscountRatio;
        DefaultPrice = defaultPrice ?? DefaultPrice;
        State = state ?? State;
        LatinName = Limit(latinName, LatinName, 250);
        PictureId = pictureId ?? PictureId;
        Barcode = Limit(barcode, Barcode, 100);
        GlnFlag = glnFlag ?? GlnFlag;
        Hide = hide ?? Hide;
        ContraDiscountAccountId = contraDiscountAccountId ?? ContraDiscountAccountId;
        ConditionalContraDiscountAccountId = conditionalContraDiscountAccountId ?? ConditionalContraDiscountAccountId;
        AddedValueAccountId = addedValueAccountId ?? AddedValueAccountId;
        CostCenterId = costCenterId ?? CostCenterId;
        Head = Limit(head, Head, 250);
    }

    public void ChangeAccount(Guid accountId) => AccountId = NotEmpty(accountId);

    /// <summary>العنوان ووسائل الاتصال. يعدّل القيم الممررة فقط.</summary>
    public void SetContact(
        string? address = null, string? phone1 = null, string? phone2 = null, string? fax = null,
        string? telex = null, string? email = null, string? homePage = null, decimal? gpsX = null,
        decimal? gpsY = null, decimal? gpsZ = null, string? area = null, string? city = null, string? street = null,
        string? postBox = null, string? zipCode = null, string? mobile = null, string? pager = null,
        string? country = null)
    {
        Address = Limit(address, Address, 250);
        Phone1 = Limit(phone1, Phone1, 100);
        Phone2 = Limit(phone2, Phone2, 100);
        Fax = Limit(fax, Fax, 100);
        Telex = Limit(telex, Telex, 100);
        Email = Limit(email, Email, 250);
        HomePage = Limit(homePage, HomePage, 250);
        GpsX = gpsX ?? GpsX;
        GpsY = gpsY ?? GpsY;
        GpsZ = gpsZ ?? GpsZ;
        Area = Limit(area, Area, 100);
        City = Limit(city, City, 100);
        Street = Limit(street, Street, 100);
        PostBox = Limit(postBox, PostBox, 100);
        ZipCode = Limit(zipCode, ZipCode, 100);
        Mobile = Limit(mobile, Mobile, 100);
        Pager = Limit(pager, Pager, 100);
        Country = Limit(country, Country, 100);
    }

    /// <summary>البيانات الشخصية. يعدّل القيم الممررة فقط.</summary>
    public void SetPersonal(
        string? nationality = null, string? prefix = null, string? suffix = null, string? hobbies = null,
        string? gender = null, string? certificate = null, DateTime? dateOfBirth = null, string? job = null,
        string? jobCategory = null, string? userField1 = null, string? userField2 = null, string? userField3 = null,
        string? userField4 = null)
    {
        Nationality = Limit(nationality, Nationality, 250);
        Prefix = Limit(prefix, Prefix, 100);
        Suffix = Limit(suffix, Suffix, 100);
        Hobbies = Limit(hobbies, Hobbies, 100);
        Gender = Limit(gender, Gender, 100);
        Certificate = Limit(certificate, Certificate, 100);
        DateOfBirth = dateOfBirth ?? DateOfBirth;
        Job = Limit(job, Job, 100);
        JobCategory = Limit(jobCategory, JobCategory, 100);
        UserField1 = Limit(userField1, UserField1, 100);
        UserField2 = Limit(userField2, UserField2, 100);
        UserField3 = Limit(userField3, UserField3, 100);
        UserField4 = Limit(userField4, UserField4, 100);
    }
}
