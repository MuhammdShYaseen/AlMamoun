using AlMamoun.Domain.Hospital.Laboratory;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Hospital/Laboratory مع جداولها.

public class AnalysisConfiguration : IEntityTypeConfiguration<Analysis>
{
    public void Configure(EntityTypeBuilder<Analysis> builder)
    {
        builder.ToTable("hosAnalysis000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(100)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(100)", "''");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Type, "type", "int", "(0)");
        builder.Column(x => x.Price, "Price", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(100)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.ExternalPrice, "ExternalPrice", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");

        builder.HasIndex(x => x.Number, "hosAnalysis000_ndx_403");
        builder.HasIndex(x => x.Code, "hosAnalysis000_ndx_404");
        builder.HasIndex(x => x.Name, "hosAnalysis000_ndx_405");
    }
}

public class AnalysisCategoryConfiguration : IEntityTypeConfiguration<AnalysisCategory>
{
    public void Configure(EntityTypeBuilder<AnalysisCategory> builder)
    {
        builder.ToTable("hosAnaCat000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(100)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(100)", "''");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Type, "type", "int", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");

        builder.HasIndex(x => x.Number, "hosAnaCat000_ndx_421");
        builder.HasIndex(x => x.Code, "hosAnaCat000_ndx_422");
    }
}

public class AnalysisItemConfiguration : IEntityTypeConfiguration<AnalysisItem>
{
    public void Configure(EntityTypeBuilder<AnalysisItem> builder)
    {
        builder.ToTable("hosAnalysisItems000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(100)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(100)", "''");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Type, "type", "int", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Unit, "Unit", "nvarchar(100)", "''");
        builder.Column(x => x.LookUpId, "LookUpGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaxNormalValue, "MaxNormalValue", "nvarchar(100)", "''");
        builder.Column(x => x.MinNormalValue, "MinNormalValue", "nvarchar(100)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");

        builder.HasIndex(x => x.Number, "hosAnalysisItems000_ndx_406");
        builder.HasIndex(x => x.Code, "hosAnalysisItems000_ndx_407");
        builder.HasIndex(x => x.Name, "hosAnalysisItems000_ndx_408");
    }
}

public class AnalysisLookupValueConfiguration : IEntityTypeConfiguration<AnalysisLookupValue>
{
    public void Configure(EntityTypeBuilder<AnalysisLookupValue> builder)
    {
        builder.ToTable("HosAnalysisLookUpValues000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Value, "Value", "nvarchar(100)", "''");
    }
}

public class AnalysisNormalRangeConfiguration : IEntityTypeConfiguration<AnalysisNormalRange>
{
    public void Configure(EntityTypeBuilder<AnalysisNormalRange> builder)
    {
        builder.ToTable("HosAnaDet000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Gender, "Gender", "int", "(0)");
        builder.Column(x => x.FromAge, "FromAge", "float", "(0)");
        builder.Column(x => x.ToAge, "ToAge", "float", "(0)");
        builder.Column(x => x.OtherCondition, "OtherCond", "nvarchar(100)", "''");
        builder.Column(x => x.NormalFrom, "NormalFrom", "nvarchar(100)", "''");
        builder.Column(x => x.NormalTo, "NormalTo", "nvarchar(100)", "''");
        builder.Column(x => x.Unit, "Unit", "nvarchar(100)", "''");
    }
}

public class AnalysisOrderConfiguration : IEntityTypeConfiguration<AnalysisOrder>
{
    public void Configure(EntityTypeBuilder<AnalysisOrder> builder)
    {
        builder.ToTable("hosAnalysisOrder000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.FileId, "FileGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PatientId, "PatientGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AccountId, "AccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Status, "Status", "int", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.PayId, "PayGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Total, "Total", "float", "(0)");
        builder.Column(x => x.BillId, "BillGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.BranchId, "Branch", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Number, "hosAnalysisOrder000_ndx_409");
        builder.HasIndex(x => x.Code, "hosAnalysisOrder000_ndx_410");
        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class AnalysisOrderItemConfiguration : IEntityTypeConfiguration<AnalysisOrderItem>
{
    public void Configure(EntityTypeBuilder<AnalysisOrderItem> builder)
    {
        builder.ToTable("hosAnalysisOrderDetail000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.AnalysisId, "AnalysisGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Result, "Result", "nvarchar(100)", "''");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MainAnalysis, "MainAnalysis", "uniqueidentifier", "0x00");
        builder.Column(x => x.State, "State", "nvarchar(100)", "''");

        builder.HasIndex(x => x.Number, "hosAnalysisOrderDetail000_ndx_411");
    }
}

public class AnalysisResultConfiguration : IEntityTypeConfiguration<AnalysisResult>
{
    public void Configure(EntityTypeBuilder<AnalysisResult> builder)
    {
        builder.ToTable("HosAnalysisResults000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.AnalysisOrderId, "AnalysisOrderGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ItemId, "ItemGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Result, "Result", "nvarchar(100)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
    }
}

public class PendingAnalysisConfiguration : IEntityTypeConfiguration<PendingAnalysis>
{
    public void Configure(EntityTypeBuilder<PendingAnalysis> builder)
    {
        builder.ToTable("HosToDoAnalysis000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.AnalysisId, "AnalysisGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AnalysisOrderId, "AnalysisOrderGUID", "uniqueidentifier", "0x00");
    }
}
