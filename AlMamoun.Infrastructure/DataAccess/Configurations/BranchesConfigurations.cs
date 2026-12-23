using AlMamoun.Domain.Branches;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Branches مع جداولها.

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("br000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Phone1, "Phone1", "nvarchar(100)", "''");
        builder.Column(x => x.Phone2, "Phone2", "nvarchar(100)", "''");
        builder.Column(x => x.Address, "Address", "nvarchar(250)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Prefix, "Prefix", "nvarchar(100)", "''");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Number, "br000_ndx_96");
        builder.HasIndex(x => x.Code, "br000_ndx_97");
        builder.HasIndex(x => x.Name, "br000_ndx_98");
        builder.HasIndex(x => x.LatinName, "br000_ndx_99");
    }
}

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("Department000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.ParentId, "ParentID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.BranchId, "BranchID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.PrinterId, "PrinterID", "int", "(0)");

        builder.HasIndex(x => x.Code, "Department000_ndx_198");
        builder.HasIndex(x => x.Name, "Department000_ndx_199");
        builder.HasIndex(x => x.LatinName, "Department000_ndx_200");
    }
}

public class DepartmentGroupConfiguration : IEntityTypeConfiguration<DepartmentGroup>
{
    public void Configure(EntityTypeBuilder<DepartmentGroup> builder)
    {
        builder.ToTable("DepartmentGroups000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.GroupId, "GroupID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ParentId, "ParentID", "uniqueidentifier", "0x00");
    }
}
