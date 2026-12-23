using AlMamoun.Domain.Distribution.Visits;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Distribution/Visits مع جداولها.

public class ActiveLineConfiguration : IEntityTypeConfiguration<ActiveLine>
{
    public void Configure(EntityTypeBuilder<ActiveLine> builder)
    {
        builder.ToTable("DistActiveLines000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CostCenterId, "CostGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.StoreId, "StoreGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Price, "Price", "float", "(0)");
        builder.Column(x => x.AddPrice, "AddPrice", "float", "(0)");
        builder.Column(x => x.ActiveDate, "ActiveDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.PaidState, "PaidState", "int", "(0)");
        builder.Column(x => x.ContractState, "ContractState", "int", "(0)");
    }
}

public class CustomerVisitConfiguration : IEntityTypeConfiguration<CustomerVisit>
{
    public void Configure(EntityTypeBuilder<CustomerVisit> builder)
    {
        builder.ToTable("DistVi000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.TripId, "TripGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerId, "CustomerGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.StartTime, "StartTime", "datetime", "'1/1/1980'");
        builder.Column(x => x.FinishTime, "FinishTime", "datetime", "'1/1/1980'");
        builder.Column(x => x.State, "State", "int", "(0)");
        builder.Column(x => x.EntryStockOfCustomer, "EntryStockOfCust", "int", "(0)");
        builder.Column(x => x.EntryVisibility, "EntryVisibility", "int", "(0)");
        builder.Column(x => x.UseCustomerBarcode, "UseCustBarcode", "bit", "(0)");
        builder.Column(x => x.UseCustomerGps, "UseCustGPS", "bit", "(0)");
    }
}

public class DistributionRouteConfiguration : IEntityTypeConfiguration<DistributionRoute>
{
    public void Configure(EntityTypeBuilder<DistributionRoute> builder)
    {
        builder.ToTable("DistDistributionLines000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.DistributorId, "DistGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerId, "CustGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Route1, "Route1", "int", "(0)");
        builder.Column(x => x.Route2, "Route2", "int", "(0)");
        builder.Column(x => x.Route3, "Route3", "int", "(0)");
        builder.Column(x => x.Route4, "Route4", "int", "(0)");
        builder.Column(x => x.Route1Time, "Route1Time", "datetime", "'1/1/1980'");
        builder.Column(x => x.Route2Time, "Route2Time", "datetime", "'1/1/1980'");
        builder.Column(x => x.Route3Time, "Route3Time", "datetime", "'1/1/1980'");
        builder.Column(x => x.Route4Time, "Route4Time", "datetime", "'1/1/1980'");
    }
}

public class DistributionTripConfiguration : IEntityTypeConfiguration<DistributionTrip>
{
    public void Configure(EntityTypeBuilder<DistributionTrip> builder)
    {
        builder.ToTable("DistTr000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.DistributorId, "DistributorGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.VanId, "VanGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.VisitReq, "VisitReq", "int", "(0)");
        builder.Column(x => x.State, "State", "int", "(0)");
    }
}

public class MaterialShowingMethodConfiguration : IEntityTypeConfiguration<MaterialShowingMethod>
{
    public void Configure(EntityTypeBuilder<MaterialShowingMethod> builder)
    {
        builder.ToTable("DistMatShowingMethods000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
    }
}

public class MaterialTemplateConfiguration : IEntityTypeConfiguration<MaterialTemplate>
{
    public void Configure(EntityTypeBuilder<MaterialTemplate> builder)
    {
        builder.ToTable("DistMatTemplates000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.GroupId, "GroupGuid", "uniqueidentifier", "0x00");
    }
}

public class RequiredMaterialItemConfiguration : IEntityTypeConfiguration<RequiredMaterialItem>
{
    public void Configure(EntityTypeBuilder<RequiredMaterialItem> builder)
    {
        builder.ToTable("DistReqMatsDetails000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MaterialGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Quantity, "Quantity", "int", "(0)");
        builder.Column(x => x.Unit, "Unity", "int", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
    }
}

public class RequiredMaterialsListConfiguration : IEntityTypeConfiguration<RequiredMaterialsList>
{
    public void Configure(EntityTypeBuilder<RequiredMaterialsList> builder)
    {
        builder.ToTable("DistRequiredMaterials000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CustomerClassId, "CustClassGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.StartDate, "StartDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.EndDate, "EndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.CustomerTypeId, "CustomerTypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialTemplateId, "MaterialTemplateGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.TradeChannelId, "TradeChannelGUID", "uniqueidentifier", "0x00");

        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class VisitCustomerStockConfiguration : IEntityTypeConfiguration<VisitCustomerStock>
{
    public void Configure(EntityTypeBuilder<VisitCustomerStock> builder)
    {
        builder.ToTable("DistCm000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.CustomerId, "CustomerGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.Target, "Target", "float", "(0)");
        builder.Column(x => x.VisitId, "VisitGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
        builder.Column(x => x.Unit, "Unity", "int", "(0)");
    }
}

public class VisitDetailConfiguration : IEntityTypeConfiguration<VisitDetail>
{
    public void Configure(EntityTypeBuilder<VisitDetail> builder)
    {
        builder.ToTable("DistVd000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.VisitId, "VistGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.ObjectId, "ObjectGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Flag, "Flag", "int", "(0)");
        builder.Column(x => x.CustomerNotes, "CustNotes", "nvarchar(100)", "''");
        builder.Column(x => x.DistributorNotes, "DistNotes", "nvarchar(100)", "''");
    }
}

public class VisitLookupConfiguration : IEntityTypeConfiguration<VisitLookup>
{
    public void Configure(EntityTypeBuilder<VisitLookup> builder)
    {
        builder.ToTable("DistLookup000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Used, "Used", "bit", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
    }
}

public class VisitShelfVisibilityConfiguration : IEntityTypeConfiguration<VisitShelfVisibility>
{
    public void Configure(EntityTypeBuilder<VisitShelfVisibility> builder)
    {
        builder.ToTable("DistCg000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CustomerId, "CustomerGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.GroupId, "GroupGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Visibility, "Visibility", "float", "(0)");
        builder.Column(x => x.CompanyId, "CompanyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.VisitId, "VisitGUID", "uniqueidentifier", "0x00");
    }
}

public class WorkingDayConfiguration : IEntityTypeConfiguration<WorkingDay>
{
    public void Configure(EntityTypeBuilder<WorkingDay> builder)
    {
        builder.ToTable("DISTCalendar000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.State, "State", "int", "(0)");
    }
}
