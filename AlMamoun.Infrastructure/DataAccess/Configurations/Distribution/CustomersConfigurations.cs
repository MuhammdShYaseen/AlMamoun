using AlMamoun.Domain.Distribution.Customers;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Distribution/Customers مع جداولها.

public class CustomerClassConfiguration : IEntityTypeConfiguration<CustomerClass>
{
    public void Configure(EntityTypeBuilder<CustomerClass> builder)
    {
        builder.ToTable("DistCustClasses000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
    }
}

public class CustomerClassificationConfiguration : IEntityTypeConfiguration<CustomerClassification>
{
    public void Configure(EntityTypeBuilder<CustomerClassification> builder)
    {
        builder.ToTable("DistCC000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CustomerId, "CustGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialTemplateId, "MatTemplateGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerClassId, "CustClassGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerStateId, "CustStateGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialShowId, "MatShowGuid", "uniqueidentifier", "0x00");
    }
}

public class CustomerConsignmentStoreConfiguration : IEntityTypeConfiguration<CustomerConsignmentStore>
{
    public void Configure(EntityTypeBuilder<CustomerConsignmentStore> builder)
    {
        builder.ToTable("DistCuSt000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CustomerAccountId, "CustAccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.StoreId, "StoreGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.BillTypeId, "BtGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenterId, "CoGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.PriceFromDate, "PriceFromDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.PriceToDate, "PriceToDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Commission, "Commission", "float", "(0)");
    }
}

public class CustomerCoverageUpdateConfiguration : IEntityTypeConfiguration<CustomerCoverageUpdate>
{
    public void Configure(EntityTypeBuilder<CustomerCoverageUpdate> builder)
    {
        builder.ToTable("DistCoverageUpdate000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.DistributorId, "DistGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerId, "CustGuid", "uniqueidentifier", "0x00");
    }
}

public class CustomerStateConfiguration : IEntityTypeConfiguration<CustomerState>
{
    public void Configure(EntityTypeBuilder<CustomerState> builder)
    {
        builder.ToTable("DistCustStates000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
    }
}

public class CustomerTypeDiscountConfiguration : IEntityTypeConfiguration<CustomerTypeDiscount>
{
    public void Configure(EntityTypeBuilder<CustomerTypeDiscount> builder)
    {
        builder.ToTable("DistCtd000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DiscountId, "DiscountGUID", "uniqueidentifier", "0x00");
    }
}

public class CustomerUpdateRequestConfiguration : IEntityTypeConfiguration<CustomerUpdateRequest>
{
    public void Configure(EntityTypeBuilder<CustomerUpdateRequest> builder)
    {
        builder.ToTable("DistCustUpdates000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.DistributorId, "DistGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerId, "CustGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Barcode, "Barcode", "nvarchar(250)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Area, "Area", "nvarchar(250)", "''");
        builder.Column(x => x.Street, "Street", "nvarchar(250)", "''");
        builder.Column(x => x.Phone, "Phone", "nvarchar(30)", "''");
        builder.Column(x => x.Mobile, "Mobile", "nvarchar(30)", "''");
        builder.Column(x => x.PersonalName, "PersonalName", "nvarchar(250)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.CustomerTypeId, "CustTypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.TradeChannelId, "TradeChannelGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Contracted, "Contracted", "int", "(0)");
        builder.Column(x => x.New, "New", "int", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.GpsX, "GPSX", "float", "(0)");
        builder.Column(x => x.GpsY, "GPSY", "float", "(0)");
    }
}

public class DistributionCustomerConfiguration : IEntityTypeConfiguration<DistributionCustomer>
{
    public void Configure(EntityTypeBuilder<DistributionCustomer> builder)
    {
        builder.ToTable("DistCe000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CustomerId, "CustomerGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.TradeChannelId, "TradeChannelGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerTypeId, "CustomerTypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.State, "State", "int", "(0)");
        builder.Column(x => x.Contract, "Contract", "nvarchar(250)", "''");
        builder.Column(x => x.Contracted, "Contracted", "int", "(0)");
        builder.Column(x => x.OrderInRoute, "OrderInRoute", "int", "(0)");
        builder.Column(x => x.ContractDate, "ContractDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.StoreId, "StoreGuid", "uniqueidentifier", "0x00");
    }
}

public class DistributionCustomerTypeConfiguration : IEntityTypeConfiguration<DistributionCustomerType>
{
    public void Configure(EntityTypeBuilder<DistributionCustomerType> builder)
    {
        builder.ToTable("DistCt000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.PossibilityItemDiscount, "PossibilityItemDisc", "int", "(0)");
        builder.Column(x => x.PayTypeCashOnly, "PayTypeCashOnly", "bit", "(0)");
    }
}

public class TradeChannelConfiguration : IEntityTypeConfiguration<TradeChannel>
{
    public void Configure(EntityTypeBuilder<TradeChannel> builder)
    {
        builder.ToTable("DistTCh000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
    }
}
