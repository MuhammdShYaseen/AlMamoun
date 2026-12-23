using AlMamoun.Domain.Exchange.Setup;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Exchange/Setup مع جداولها.

public class ExchangeCenterConfiguration : IEntityTypeConfiguration<ExchangeCenter>
{
    public void Configure(EntityTypeBuilder<ExchangeCenter> builder)
    {
        builder.ToTable("TrnCenter000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.CostCenterId, "CostGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.AccountId, "AccountGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchId, "BranchGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CompanyId, "CompanyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Phone, "Phone", "nvarchar(250)", "''");
        builder.Column(x => x.Fax, "Fax", "nvarchar(250)", "''");
        builder.Column(x => x.Email, "EMail", "nvarchar(250)", "''");
        builder.Column(x => x.Address, "Address", "nvarchar(250)", "''");
        builder.Column(x => x.ManagementCurrencyAccountId, "ManagementCurrencyAccountGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CenterCurrencyAccountId, "CurrencyAccountGuidCenter", "uniqueidentifier", "0x00");
    }
}

public class ExchangeUserSettingsConfiguration : IEntityTypeConfiguration<ExchangeUserSettings>
{
    public void Configure(EntityTypeBuilder<ExchangeUserSettings> builder)
    {
        builder.ToTable("TrnUserConfig000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.UserId, "UserGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.TransferBranchId, "TrnBranchGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ExchangeTypeId, "ExchangeTypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.GroupCurrencyAccountId, "GroupCurrencyAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenterId, "CostGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.TransferPassword, "TransferPassword", "nvarchar(250)", "''");
        builder.Column(x => x.FirstDate, "FirstDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.LastDate, "LastDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.SecretCodeOpenVIn, "bSecretCodeOpenVIn", "bit", "(0)");
        builder.Column(x => x.SecretCodeOpenVOut, "bSecretCodeOpenVOut", "bit", "(0)");
        builder.Column(x => x.SecretCodeSenderApp, "bSecretCodeSenderApp", "bit", "(0)");
        builder.Column(x => x.SecretCodeSaveStoreIn, "bSecretCodeSaveStIn", "bit", "(0)");
        builder.Column(x => x.SecretCodePrintStoreIn, "bSecretCodePrintStIn", "bit", "(0)");
        builder.Column(x => x.SecretCodeGenerateStoreIn, "bSecretCodeGenStIn", "bit", "(0)");
        builder.Column(x => x.SecretCodeModStoreIn, "bSecretCodeModStIn", "bit", "(0)");
        builder.Column(x => x.SecretCodeSaveStoreOut, "bSecretCodeSaveStOut", "bit", "(0)");
        builder.Column(x => x.SecretCodeModStoreOut, "bSecretCodeModStOut", "bit", "(0)");
        builder.Column(x => x.SecretCodePrintStoreOut, "bSecretCodePrintStOut", "bit", "(0)");
        builder.Column(x => x.SecretCodeGenerateStoreOut, "bSecretCodeGenStOut", "bit", "(0)");
        builder.Column(x => x.CenterId, "CenterGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.FieldTransferNumber, "FldTRANSNUMBER", "int", "(0)");
        builder.Column(x => x.FieldTransferCode, "FldTRANSCODE", "int", "(0)");
        builder.Column(x => x.FieldReceiver, "FldRECEIVER", "int", "(0)");
        builder.Column(x => x.FieldTransferDate, "FldTRANSDATE", "int", "(0)");
        builder.Column(x => x.FieldSourceBranch, "FldBRANCHSEND", "int", "(0)");
        builder.Column(x => x.FieldDestinationBranch, "FldBRANCHSENDTO", "int", "(0)");
        builder.Column(x => x.FieldTransferState, "FldTRANSFERSTATE", "int", "(0)");
        builder.Column(x => x.FieldMustCashedAmount, "FldMUSTCASHEDAMOUNT", "int", "(0)");
        builder.Column(x => x.FieldCashCurrency, "FldCASHCURRENCY", "int", "(0)");
        builder.Column(x => x.FieldMustPaidAmount, "FldMUSTPAIDAMOUNT", "int", "(0)");
        builder.Column(x => x.FieldPayCurrencyName, "FldPAYCURRENCYNAME", "int", "(0)");
        builder.Column(x => x.FieldAmount, "FldAMOUNT", "int", "(0)");
        builder.Column(x => x.FieldCashCurrencyRate, "FldCASHCURRENCYVAL", "int", "(0)");
        builder.Column(x => x.FieldTransferredAmount, "FldTRANSFEREDAMNT", "int", "(0)");
        builder.Column(x => x.FieldTransferCurrency, "FldTRANSFERCURRENCY", "int", "(0)");
        builder.Column(x => x.FieldTransferCurrencyRate, "FldTRANSFERVAL", "int", "(0)");
        builder.Column(x => x.FieldPayCurrencyRate, "FldPAYCURRENCYVAL", "int", "(0)");
        builder.Column(x => x.FieldReceiver2, "FldRECEIVER2", "int", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.CurrentAccountId, "CurrentAccountGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.RoundAccountId, "RoundAccountGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.HideFromSearch, "HideFromSearch", "bit", "(0)");
    }
}

public class IdentityDocumentTypeConfiguration : IEntityTypeConfiguration<IdentityDocumentType>
{
    public void Configure(EntityTypeBuilder<IdentityDocumentType> builder)
    {
        builder.ToTable("TrDocType000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
    }
}

public class TransferBranchConfiguration : IEntityTypeConfiguration<TransferBranch>
{
    public void Configure(EntityTypeBuilder<TransferBranch> builder)
    {
        builder.ToTable("TrnBranch000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AmeenBranchId, "AmnBranchGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchAccountId, "BranchAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CashAccountId, "CashAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.TotalWagesAccountId, "TotalWagesAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.WagesAccountId, "WagesAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchStoreId, "BranchStoreGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.BranchChief, "BranchChief", "nvarchar(250)", "''");
        builder.Column(x => x.BranchChiefAccountId, "BranchChiefAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Company, "Company", "nvarchar(250)", "''");
        builder.Column(x => x.State, "State", "nvarchar(250)", "''");
        builder.Column(x => x.City, "City", "nvarchar(250)", "''");
        builder.Column(x => x.Address, "Address", "nvarchar(250)", "''");
        builder.Column(x => x.Phone1, "Phon1", "nvarchar(250)", "''");
        builder.Column(x => x.Phone2, "Phon2", "nvarchar(250)", "''");
        builder.Column(x => x.Fax, "Fax", "nvarchar(250)", "''");
        builder.Column(x => x.Email, "EMail", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.BranchMask, "BranchMask", "bigint", "(0)");
        builder.Column(x => x.DiscountAccount, "DiscountAcc", "uniqueidentifier", "0x00");
        builder.Column(x => x.ExtraAccount, "ExtraAcc", "uniqueidentifier", "0x00");
        builder.Column(x => x.ReturnAccount, "ReturnAcc", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenterId, "CostGuid", "uniqueidentifier", "0x00");
    }
}

public class TransferBranchLinkConfiguration : IEntityTypeConfiguration<TransferBranchLink>
{
    public void Configure(EntityTypeBuilder<TransferBranchLink> builder)
    {
        builder.ToTable("TrnBranchsConfig000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.SourceId, "SourceGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DestinationId, "DestinationGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.WagesTypeId, "WagesTypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.RatioTypeId, "RatioTypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AccountId, "AccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.WagesAccountId, "WagesAccountGUID", "uniqueidentifier", "0x00");
    }
}

public class TransferCashAccountsConfiguration : IEntityTypeConfiguration<TransferCashAccounts>
{
    public void Configure(EntityTypeBuilder<TransferCashAccounts> builder)
    {
        builder.ToTable("TrnReceiptPayAccounts000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.ReceiptAccounts, "ReceiptAccounts", "uniqueidentifier", "0x00");
        builder.Column(x => x.PayAccounts, "PayAccounts", "uniqueidentifier", "0x00");
    }
}

public class TransferCompanyConfiguration : IEntityTypeConfiguration<TransferCompany>
{
    public void Configure(EntityTypeBuilder<TransferCompany> builder)
    {
        builder.ToTable("TrnCompany000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.Phone, "Phone", "nvarchar(250)", "''");
        builder.Column(x => x.Fax, "Fax", "nvarchar(250)", "''");
        builder.Column(x => x.Email, "EMail", "nvarchar(250)", "''");
    }
}

public class TransferCompanyDestinationConfiguration : IEntityTypeConfiguration<TransferCompanyDestination>
{
    public void Configure(EntityTypeBuilder<TransferCompanyDestination> builder)
    {
        builder.ToTable("TrnCompanyDestination000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Code, "Code", "nvarchar(250)", "''");
    }
}

public class TransferDestinationConfiguration : IEntityTypeConfiguration<TransferDestination>
{
    public void Configure(EntityTypeBuilder<TransferDestination> builder)
    {
        builder.ToTable("TrnDestination000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.State, "State", "nvarchar(250)", "''");
        builder.Column(x => x.City, "City", "nvarchar(250)", "''");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
    }
}

public class TransferNumberFormatConfiguration : IEntityTypeConfiguration<TransferNumberFormat>
{
    public void Configure(EntityTypeBuilder<TransferNumberFormat> builder)
    {
        builder.ToTable("TrnAutoNumber000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.FieldName, "FldName", "nvarchar(100)", "''");
        builder.Column(x => x.FieldOrder, "FldOrder", "int", "(0)");
        builder.Column(x => x.CustomValue, "CustomValue", "nvarchar(100)", "''");
        builder.Column(x => x.Separator, "Separator", "nvarchar(100)", "''");
        builder.Column(x => x.DigitsCount, "DigitsCnt", "int", "(0)");
        builder.Column(x => x.StartNumber, "StartNumber", "nvarchar(100)", "''");
    }
}

public class TransferNumberSequenceConfiguration : IEntityTypeConfiguration<TransferNumberSequence>
{
    public void Configure(EntityTypeBuilder<TransferNumberSequence> builder)
    {
        builder.ToTable("TrnGenerator000");
        builder.HasKey(x => new { x.SourceBranchId, x.DestinationBranchId, x.Type }).IsClustered(true);
        builder.Ignore(x => x.Id);

        builder.Column(x => x.Type, "Type", "int", "(0)", nullable: false);
        builder.Column(x => x.LastNumber, "Number", "nvarchar(100)", "''");
        builder.Column(x => x.SourceBranchId, "SourceBranchGUID", "uniqueidentifier", "0x00", nullable: false);
        builder.Column(x => x.DestinationBranchId, "DestBranchGUID", "uniqueidentifier", "0x00", nullable: false);
    }
}

public class TransferOfficeConfiguration : IEntityTypeConfiguration<TransferOffice>
{
    public void Configure(EntityTypeBuilder<TransferOffice> builder)
    {
        builder.ToTable("TrnOffice000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.AccountId, "AccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.WagesAccountId, "WagesAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Company, "Company", "nvarchar(250)", "''");
        builder.Column(x => x.City, "City", "nvarchar(250)", "''");
        builder.Column(x => x.State, "State", "nvarchar(250)", "''");
        builder.Column(x => x.Phone1, "Phon1", "nvarchar(250)", "''");
        builder.Column(x => x.Phone2, "Phon2", "nvarchar(250)", "''");
        builder.Column(x => x.Fax, "Fax", "nvarchar(250)", "''");
        builder.Column(x => x.Email, "EMail", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.BranchMask, "BranchMask", "bigint", "(0)");
        builder.Column(x => x.Local, "bLocal", "bit", "(0)");
        builder.Column(x => x.CostCenterId, "CostGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
    }
}

public class TransferParticipantConfiguration : IEntityTypeConfiguration<TransferParticipant>
{
    public void Configure(EntityTypeBuilder<TransferParticipant> builder)
    {
        builder.ToTable("TrnParticipator000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.AccountId, "AccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Level, "Level", "nvarchar(250)", "''");
        builder.Column(x => x.Nationality, "Nation", "nvarchar(250)", "''");
        builder.Column(x => x.Stay, "Stay", "nvarchar(250)", "''");
        builder.Column(x => x.CompanyIn, "CompanyIn", "nvarchar(250)", "''");
        builder.Column(x => x.CompanyOut, "CompanyOut", "nvarchar(250)", "''");
        builder.Column(x => x.OfficeIn, "OfficeIn", "nvarchar(250)", "''");
        builder.Column(x => x.OfficeOut, "OfficeOut", "nvarchar(250)", "''");
        builder.Column(x => x.Banks, "Banks", "nvarchar(250)", "''");
        builder.Column(x => x.OtherCompanyIn, "OtherCompanyIn", "nvarchar(250)", "''");
        builder.Column(x => x.OtherCompanyOut, "OtherCompanyOut", "nvarchar(250)", "''");
        builder.Column(x => x.ParticipateLevel, "ParticipateLevel", "nvarchar(250)", "''");
        builder.Column(x => x.ParticipateRate, "ParticipateRate", "float", "(0)");
        builder.Column(x => x.ParticipateValue, "ParticipateVal", "float", "(0)");
    }
}
