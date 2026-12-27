using AlMamoun.Domain.Billing.LettersOfCredit;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Billing/LettersOfCredit مع جداولها.

public class LetterOfCreditBillConfiguration : IEntityTypeConfiguration<LetterOfCreditBill>
{
    public void Configure(EntityTypeBuilder<LetterOfCreditBill> builder)
    {
        builder.ToTable("lbRel000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.BillId, "BillGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.LetterOfCreditBillTypeId, "LBTypeGUID", "uniqueidentifier", "0x00");
    }
}

public class LetterOfCreditBillTypeConfiguration : IEntityTypeConfiguration<LetterOfCreditBillType>
{
    public void Configure(EntityTypeBuilder<LetterOfCreditBillType> builder)
    {
        builder.ToTable("lbt000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.SortNumber, "SortNum", "int", "(0)");
        builder.Column(x => x.BillTypeId, "BillTypeGUID", "uniqueidentifier", "0x00");
        builder.Children(x => x.Fields, x => x.LetterOfCreditBillTypeId);
    }
}

public class LetterOfCreditFieldConfiguration : IEntityTypeConfiguration<LetterOfCreditField>
{
    public void Configure(EntityTypeBuilder<LetterOfCreditField> builder)
    {
        builder.ToTable("lbtf000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.LetterOfCreditBillTypeId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Method, "FieldId", "int", "(0)");
        builder.Column(x => x.Number, "Ord", "int", "(0)");
    }
}

public class LetterOfCreditValueConfiguration : IEntityTypeConfiguration<LetterOfCreditValue>
{
    public void Configure(EntityTypeBuilder<LetterOfCreditValue> builder)
    {
        builder.ToTable("lbf000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.BillId, "BillGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.LetterOfCreditFieldId, "LBtFieldGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Value, "Val", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
    }
}
