using AlMamoun.Domain.ProfitCenters;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد ProfitCenters مع جداولها.

public class MainProfitCenterConfiguration : IEntityTypeConfiguration<MainProfitCenter>
{
    public void Configure(EntityTypeBuilder<MainProfitCenter> builder)
    {
        builder.ToTable("MainProfitCenter000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
    }
}

public class ProfitCenterClosedDayConfiguration : IEntityTypeConfiguration<ProfitCenterClosedDay>
{
    public void Configure(EntityTypeBuilder<ProfitCenterClosedDay> builder)
    {
        builder.ToTable("PFCClosedDays000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.IsPosted, "IsPosted", "int", "(0)");
        builder.Column(x => x.EntryId, "EntryGUID", "uniqueidentifier", "0x00");
    }
}

public class ProfitCenterConnectionConfiguration : IEntityTypeConfiguration<ProfitCenterConnection>
{
    public void Configure(EntityTypeBuilder<ProfitCenterConnection> builder)
    {
        builder.ToTable("PFCConnection000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ServerAddress, "ServerAddress", "nvarchar(500)", "''");
        builder.Column(x => x.DatabaseName, "DatabaseName", "nvarchar(250)", "''");
        builder.Column(x => x.AuthType, "AuthType", "int", "(0)");
        builder.Column(x => x.UserName, "UserName", "nvarchar(250)", "''");
        builder.Column(x => x.UserPassword, "UserPassword", "nvarchar(250)", "''");
        builder.Column(x => x.AmUserName, "AmUserName", "nvarchar(250)", "''");
        builder.Column(x => x.AmUserPassword, "AmUserPassword", "nvarchar(250)", "''");
    }
}

public class ProfitCenterDocumentTypeConfiguration : IEntityTypeConfiguration<ProfitCenterDocumentType>
{
    public void Configure(EntityTypeBuilder<ProfitCenterDocumentType> builder)
    {
        builder.ToTable("SubProfitCenterBill_EN_Type000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.TypeId, "TypeGuid", "uniqueidentifier", "0x00");
    }
}

public class ProfitCenterGroupConfiguration : IEntityTypeConfiguration<ProfitCenterGroup>
{
    public void Configure(EntityTypeBuilder<ProfitCenterGroup> builder)
    {
        builder.ToTable("PFCRelatedGroups000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.GroupId, "GroupGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ProfitCenterId, "PFCGuid", "uniqueidentifier", "0x00");
    }
}

public class ProfitCenterLinkConfiguration : IEntityTypeConfiguration<ProfitCenterLink>
{
    public void Configure(EntityTypeBuilder<ProfitCenterLink> builder)
    {
        builder.ToTable("PFCCentersList000");
        builder.HasKey(x => new { x.Id, x.CenterId }).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CenterId, "CenterGuid", "uniqueidentifier", "0x00", nullable: false);
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
    }
}

public class ProfitCenterPostedDayConfiguration : IEntityTypeConfiguration<ProfitCenterPostedDay>
{
    public void Configure(EntityTypeBuilder<ProfitCenterPostedDay> builder)
    {
        builder.ToTable("PFCPostedDays000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ProfitCenterId, "PFCGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.EntryId, "EntryGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.SalesBillId, "SalesBillGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ReturnBillId, "ReturnBillGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrentBalance, "CurrentBal", "float", "(0)");
        builder.Column(x => x.CashBalance, "CashBal", "float", "(0)");
        builder.Column(x => x.DebitorsBalance, "DebitorsBal", "float", "(0)");
        builder.Column(x => x.SaleGoodsBalance, "SaleGoodsBal", "float", "(0)");
        builder.Column(x => x.CreditorsBalance, "CreditorsBal", "float", "(0)");
    }
}

public class ProfitCenterShipmentConfiguration : IEntityTypeConfiguration<ProfitCenterShipment>
{
    public void Configure(EntityTypeBuilder<ProfitCenterShipment> builder)
    {
        builder.ToTable("PFCShipmentBill000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.ProfitCenterId, "ProfitCenterGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ShipmentStoreId, "ShipmentStoreGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.GoodsOfSaleAccountId, "GoodsOfSaleAccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrentAccountId, "CurrentAccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CenterStoreId, "CenterStoreGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.TransId, "TransGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.EntryId, "EntryGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.GoodsOnRoadStoreId, "GORStoreGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.DeliveryDate, "DeliveryDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.DeliveryTransId, "DeliveryTransGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.AssociatedBillId, "AssociatedBillGuid", "uniqueidentifier", "0x00");
    }
}

public class SubProfitCenterConfiguration : IEntityTypeConfiguration<SubProfitCenter>
{
    public void Configure(EntityTypeBuilder<SubProfitCenter> builder)
    {
        builder.ToTable("SubProfitCenter000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Price, "Price", "int", "(0)");
        builder.Column(x => x.StoreId, "StoreGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.MainCurrentAccountId, "MainCurrentAccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.SubCurrentAccountName, "SubCurrentAccName", "nvarchar(250)", "''");
        builder.Column(x => x.MainGoodsOfSaleAccountId, "MainGoodsOfSaleAccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.SubGoodsOfSaleAccountName, "SubGoodsOfSaleAccName", "nvarchar(250)", "''");
        builder.Column(x => x.MainCashAccountId, "MainCashAccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.SubCashAccountName, "SubCashAccName", "nvarchar(250)", "''");
        builder.Column(x => x.MainDebitorsAccountId, "MainDebitorsAccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.SubDebitorsAccountName, "SubDebitorsAccName", "nvarchar(250)", "''");
        builder.Column(x => x.MainExpensesVoucherAccountId, "MainExpensesVoucherAccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.SubExpensesVoucherAccountName, "SubExpensesVoucherAccName", "nvarchar(250)", "''");
        builder.Column(x => x.MainExpensesAccountId, "MainExpensesAccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.SubCurrentAccountId, "SubCurrentAccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MainCreditorsAccountId, "MainCreditorsAccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.SubCreditorsAccountName, "SubCreditorsAccName", "nvarchar(250)", "''");
        builder.Column(x => x.GoodsOnRoadStoreId, "GORStoreGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.DirectPurchasingTypeId, "DirectPurchasingTypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.DirectReturnPurchasingTypeId, "DirectReturnPurchasingTypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MediatorAccountId, "MediatorAccountGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsDirectPurchasingEnabled, "IsDirectPurchasingEnabled", "tinyint", "(0)");
        builder.Column(x => x.DirectPurchasingEnablingFlag, "DirectPurchasingEnablingFlag", "tinyint", "(0)");
    }
}
