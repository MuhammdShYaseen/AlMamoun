using AlMamoun.Domain.Customers;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Customers مع جداولها.

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("cu000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.CustomerName, "CustomerName", "nvarchar(250)", "''");
        builder.Column(x => x.Nationality, "Nationality", "nvarchar(250)", "''");
        builder.Column(x => x.Address, "Address", "nvarchar(250)", "''");
        builder.Column(x => x.Phone1, "Phone1", "nvarchar(100)", "''");
        builder.Column(x => x.Phone2, "Phone2", "nvarchar(100)", "''");
        builder.Column(x => x.Fax, "FAX", "nvarchar(100)", "''");
        builder.Column(x => x.Telex, "TELEX", "nvarchar(100)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.UseFlag, "UseFlag", "float", "(0)");
        builder.Column(x => x.CheckDate, "CheckDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.DiscountRatio, "DiscRatio", "float", "(0)");
        builder.Column(x => x.DefaultPrice, "DefPrice", "int", "0x80");
        builder.Column(x => x.State, "State", "int", "(0)");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Email, "EMail", "nvarchar(250)", "''");
        builder.Column(x => x.HomePage, "HomePage", "nvarchar(250)", "''");
        builder.Column(x => x.Prefix, "Prefix", "nvarchar(100)", "''");
        builder.Column(x => x.Suffix, "Suffix", "nvarchar(100)", "''");
        builder.Column(x => x.GpsX, "GPSX", "float", "(0)");
        builder.Column(x => x.GpsY, "GPSY", "float", "(0)");
        builder.Column(x => x.GpsZ, "GPSZ", "float", "(0)");
        builder.Column(x => x.Area, "Area", "nvarchar(100)", "''");
        builder.Column(x => x.City, "City", "nvarchar(100)", "''");
        builder.Column(x => x.Street, "Street", "nvarchar(100)", "''");
        builder.Column(x => x.PostBox, "POBox", "nvarchar(100)", "''");
        builder.Column(x => x.ZipCode, "ZipCode", "nvarchar(100)", "''");
        builder.Column(x => x.Mobile, "Mobile", "nvarchar(100)", "''");
        builder.Column(x => x.Pager, "Pager", "nvarchar(100)", "''");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Country, "Country", "nvarchar(100)", "''");
        builder.Column(x => x.Hobbies, "Hoppies", "nvarchar(100)", "''");
        builder.Column(x => x.Gender, "Gender", "nvarchar(100)", "''");
        builder.Column(x => x.Certificate, "Certificate", "nvarchar(100)", "''");
        builder.Column(x => x.DateOfBirth, "DateOfBirth", "datetime", "'1/1/1980'");
        builder.Column(x => x.Job, "Job", "nvarchar(100)", "''");
        builder.Column(x => x.JobCategory, "JobCategory", "nvarchar(100)", "''");
        builder.Column(x => x.UserField1, "UserFld1", "nvarchar(100)", "''");
        builder.Column(x => x.UserField2, "UserFld2", "nvarchar(100)", "''");
        builder.Column(x => x.UserField3, "UserFld3", "nvarchar(100)", "''");
        builder.Column(x => x.UserField4, "UserFld4", "nvarchar(100)", "''");
        builder.Column(x => x.PictureId, "PictureGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AccountId, "AccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Barcode, "BarCode", "nvarchar(100)", "''");
        builder.Column(x => x.GlnFlag, "GLNFlag", "int", "(0)");
        builder.Column(x => x.Hide, "bHide", "bit", "(0)");
        builder.Column(x => x.ContraDiscountAccountId, "ContraDiscAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ConditionalContraDiscountAccountId, "ConditionalContraDiscAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AddedValueAccountId, "AddedValueAccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenterId, "CostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Head, "Head", "nvarchar(250)", "''");

        builder.HasIndex(x => x.Number, "cu000_ndx_32");
        builder.HasIndex(x => x.CustomerName, "cu000_ndx_33");
        builder.HasIndex(x => x.AccountId, "cu000_ndx_34");
    }
}

public class LoyaltyCustomerConfiguration : IEntityTypeConfiguration<LoyaltyCustomer>
{
    public void Configure(EntityTypeBuilder<LoyaltyCustomer> builder)
    {
        builder.ToTable("SCCustomers000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.FirstName, "FirstName", "nvarchar(250)", "''");
        builder.Column(x => x.MidName, "MidName", "nvarchar(250)", "''");
        builder.Column(x => x.LastName, "LastName", "nvarchar(250)", "''");
        builder.Column(x => x.LatinFirstName, "LatinFirstName", "nvarchar(250)", "''");
        builder.Column(x => x.LatinMidName, "LatinMidName", "nvarchar(250)", "''");
        builder.Column(x => x.LatinLastName, "LatinLastName", "nvarchar(250)", "''");
        builder.Column(x => x.NationalIdentityNumber, "NationalIdentityNumber", "nvarchar(250)", "''");
        builder.Column(x => x.SubscriptionCode, "subscriptionCode", "nvarchar(250)", "''");
        builder.Column(x => x.BestTime, "BestTime", "datetime", "'1/1/1980'");
        builder.Column(x => x.Residence, "Residence", "nvarchar(250)", "''");
        builder.Column(x => x.Address, "Address", "nvarchar(250)", "''");
        builder.Column(x => x.City, "City", "nvarchar(250)", "''");
        builder.Column(x => x.State, "State", "nvarchar(250)", "''");
        builder.Column(x => x.Email, "Email", "nvarchar(250)", "''");
        builder.Column(x => x.PostalAddress, "PostalAddress", "nvarchar(250)", "''");
        builder.Column(x => x.OfferedBranch, "OfferedBransh", "uniqueidentifier", "0x00");
        builder.Column(x => x.DealtWithBranch, "DealtWithBranch", "uniqueidentifier", "0x00");
        builder.Column(x => x.FormReceiptDate, "FormReceiptDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.FormSubmitDate, "FormSubmitDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Profession, "Profession", "nvarchar(250)", "''");
        builder.Column(x => x.Phone1, "Phone1", "nvarchar(250)", "''");
        builder.Column(x => x.Phone2, "Phone2", "nvarchar(250)", "''");
        builder.Column(x => x.Note, "Note", "nvarchar(250)", "''");
        builder.Column(x => x.Hobbies, "Hobbies", "nvarchar(250)", "''");
        builder.Column(x => x.BirthDate, "BirthDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Interests, "Interests", "nvarchar(250)", "''");
        builder.Column(x => x.CustomerSupplier, "CustomerSupplier", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "float", "(0)");

        builder.HasIndex(x => x.Id, "SCCustomers000_ndx_211");
    }
}

public class LoyaltyPointTransactionConfiguration : IEntityTypeConfiguration<LoyaltyPointTransaction>
{
    public void Configure(EntityTypeBuilder<LoyaltyPointTransaction> builder)
    {
        builder.ToTable("SCPointes000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CustomerNumber, "CustomerNumber", "int", "(0)");
        builder.Column(x => x.PutPoint, "PutPoint", "float", "(0)");
        builder.Column(x => x.GetPoint, "GetPoint", "float", "(0)");
        builder.Column(x => x.CardId, "CardID", "int", "(0)");
        builder.Column(x => x.DateOfPointes, "DateOfPointes", "datetime", "'1/1/1980'");
        builder.Column(x => x.Branch, "Branch", "uniqueidentifier", "0x00");
        builder.Column(x => x.BillNumber, "BillNumber", "float", "(0)");
        builder.Column(x => x.Note, "Note", "nvarchar(250)", "''");
    }
}

public class LoyaltyPurchaseConfiguration : IEntityTypeConfiguration<LoyaltyPurchase>
{
    public void Configure(EntityTypeBuilder<LoyaltyPurchase> builder)
    {
        builder.ToTable("SCPurchases000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CustomerNumber, "CustomerNumber", "int", "(0)");
        builder.Column(x => x.TotalBuy, "TotalBuy", "float", "(0)");
        builder.Column(x => x.CardId, "CardID", "int", "(0)");
        builder.Column(x => x.DateOfBuy, "DateOfBuy", "datetime", "'1/1/1980'");
        builder.Column(x => x.Branch, "Branch", "uniqueidentifier", "0x00");
        builder.Column(x => x.BillNumber, "BillNumber", "float", "(0)");
        builder.Column(x => x.OrderId, "OrderID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Points, "Points", "int", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
    }
}
