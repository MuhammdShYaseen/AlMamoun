namespace AlMamoun.Domain.Exchange.Transfers;

/// <summary>مرسل أو مستلم. الجدول: TrnSenderReceiver000</summary>
public class TransferParty : AggregateRoot
{
    public int Number { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string MotherName { get; private set; } = string.Empty;
    public string FatherName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string IdentityNo { get; private set; } = string.Empty;
    public string IdentityType { get; private set; } = string.Empty;
    public DateTime IdentityDate { get; private set; } = NoDate;
    public string Phone1 { get; private set; } = string.Empty;
    public string Phone2 { get; private set; } = string.Empty;
    public string Fax { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string Country { get; private set; } = string.Empty;
    public Guid BranchId { get; private set; }  // BranchGUID
    public string Notes { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;  // EMail
    public Guid AccountId { get; private set; }  // AccountGUID
    public int Security { get; private set; }
    public long BranchMask { get; private set; }  // branchMask
    public decimal DiscountRatio { get; private set; }
    public int Type { get; private set; }
    public string Mobile { get; private set; } = string.Empty;
    public int WarnOnUse { get; private set; }
    public int BlockOnUse { get; private set; }
    public string UserName { get; private set; } = string.Empty;
    public string Password { get; private set; } = string.Empty;
    public Guid PictureId { get; private set; }  // PictureGUID
    public string Nationality { get; private set; } = string.Empty;  // Nation
    public DateTime DocumentExpiryDate { get; private set; } = NoDate;
    public string ActualName { get; private set; } = string.Empty;

    private TransferParty() { }

    public TransferParty(string name)
    {
        Name = NotBlank(name, Name, 100);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? name = null, string? motherName = null, string? fatherName = null,
        string? lastName = null, string? identityNo = null, string? identityType = null,
        DateTime? identityDate = null, string? phone1 = null, string? phone2 = null, string? fax = null,
        string? address = null, string? country = null, Guid? branchId = null, string? notes = null,
        string? email = null, Guid? accountId = null, int? security = null, long? branchMask = null,
        decimal? discountRatio = null, int? type = null, string? mobile = null, int? warnOnUse = null,
        int? blockOnUse = null, string? userName = null, string? password = null, Guid? pictureId = null,
        string? nationality = null, DateTime? documentExpiryDate = null, string? actualName = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 100);
        MotherName = Limit(motherName, MotherName, 100);
        FatherName = Limit(fatherName, FatherName, 100);
        LastName = Limit(lastName, LastName, 100);
        IdentityNo = Limit(identityNo, IdentityNo, 100);
        IdentityType = Limit(identityType, IdentityType, 100);
        IdentityDate = identityDate ?? IdentityDate;
        Phone1 = Limit(phone1, Phone1, 100);
        Phone2 = Limit(phone2, Phone2, 100);
        Fax = Limit(fax, Fax, 100);
        Address = Limit(address, Address, 100);
        Country = Limit(country, Country, 100);
        BranchId = branchId ?? BranchId;
        Notes = Limit(notes, Notes, 100);
        Email = Limit(email, Email, 100);
        AccountId = accountId ?? AccountId;
        Security = security ?? Security;
        BranchMask = branchMask ?? BranchMask;
        DiscountRatio = discountRatio ?? DiscountRatio;
        Type = type ?? Type;
        Mobile = Limit(mobile, Mobile, 100);
        WarnOnUse = warnOnUse ?? WarnOnUse;
        BlockOnUse = blockOnUse ?? BlockOnUse;
        UserName = Limit(userName, UserName, 250);
        Password = Limit(password, Password, 250);
        PictureId = pictureId ?? PictureId;
        Nationality = Limit(nationality, Nationality, 100);
        DocumentExpiryDate = documentExpiryDate ?? DocumentExpiryDate;
        ActualName = Limit(actualName, ActualName, 250);
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0455", Messages.TransferPartyInUse);
}
