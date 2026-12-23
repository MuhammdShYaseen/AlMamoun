using AlMamoun.Domain.Exchange.Currencies;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Exchange/Currencies مع جداولها.

public class CurrencyAccountConfiguration : IEntityTypeConfiguration<CurrencyAccount>
{
    public void Configure(EntityTypeBuilder<CurrencyAccount> builder)
    {
        builder.ToTable("TrnCurrencyAccount000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AccountId, "AccountGUID", "uniqueidentifier", "0x00");
    }
}

public class CurrencyAccountGroupConfiguration : IEntityTypeConfiguration<CurrencyAccountGroup>
{
    public void Configure(EntityTypeBuilder<CurrencyAccountGroup> builder)
    {
        builder.ToTable("TrnGroupCurrencyAccount000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.AccountId, "AccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");
    }
}

public class CurrencyBalanceConfiguration : IEntityTypeConfiguration<CurrencyBalance>
{
    public void Configure(EntityTypeBuilder<CurrencyBalance> builder)
    {
        builder.ToTable("TrnCurrencyBalance000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Currency, "Currency", "uniqueidentifier", "0x00");
        builder.Column(x => x.Balance, "Balance", "float", "(0)");
        builder.Column(x => x.BalanceInCurrency, "CurBalance", "float", "(0)");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.ExchangeType, "ExchangeType", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Number, "Number", "int", "(0)");
    }
}

public class CurrencyCategoryConfiguration : IEntityTypeConfiguration<CurrencyCategory>
{
    public void Configure(EntityTypeBuilder<CurrencyCategory> builder)
    {
        builder.ToTable("TrnCurrencyCatigoriesDetails000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.Value, "Value", "float", "(0)");
    }
}

public class CurrencyCategorySetConfiguration : IEntityTypeConfiguration<CurrencyCategorySet>
{
    public void Configure(EntityTypeBuilder<CurrencyCategorySet> builder)
    {
        builder.ToTable("TrnCurrencyCatigories000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CurrencyId, "currGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsChecked, "IsChecked", "int", "(0)");
        builder.Column(x => x.Number, "Number", "int", "(0)");
    }
}

public class CurrencyConstantConfiguration : IEntityTypeConfiguration<CurrencyConstant>
{
    public void Configure(EntityTypeBuilder<CurrencyConstant> builder)
    {
        builder.ToTable("TrnCurrencyConstValue000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ConstantValue, "CurrencyConst", "float", "(0)");
        builder.Column(x => x.IsMultConst, "bIsMultConst", "bit", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
    }
}

public class CurrencyDenominationConfiguration : IEntityTypeConfiguration<CurrencyDenomination>
{
    public void Configure(EntityTypeBuilder<CurrencyDenomination> builder)
    {
        builder.ToTable("TrnCurrencyClass000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ClassName, "ClassName", "nvarchar(250)", "''");
        builder.Column(x => x.ClassValue, "ClassVal", "float", "(0)");
        builder.Column(x => x.Number, "Number", "int", "(0)");
    }
}

public class CurrencyFifoLayerConfiguration : IEntityTypeConfiguration<CurrencyFifoLayer>
{
    public void Configure(EntityTypeBuilder<CurrencyFifoLayer> builder)
    {
        builder.ToTable("TrnCurrencyFifo000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.Amount, "Amount", "float", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
    }
}

public class CurrencyRateRangeConfiguration : IEntityTypeConfiguration<CurrencyRateRange>
{
    public void Configure(EntityTypeBuilder<CurrencyRateRange> builder)
    {
        builder.ToTable("TrnCurrencyValRange000");
        builder.HasKey(x => x.CurrencyId).IsClustered(true);
        builder.Ignore(x => x.Id);

        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00", nullable: false);
        builder.Column(x => x.MaxCashValue, "MaxCashVal", "float", "(0)");
        builder.Column(x => x.MinPayValue, "MinPayVal", "float", "(0)");
    }
}

public class CurrencyRevaluationConfiguration : IEntityTypeConfiguration<CurrencyRevaluation>
{
    public void Configure(EntityTypeBuilder<CurrencyRevaluation> builder)
    {
        builder.ToTable("TrnAccountsEvl000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.BranchId, "BranchGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Note, "Note", "nvarchar(250)", "''");
        builder.Column(x => x.EntryId, "EntryGuid", "uniqueidentifier", "0x00");

        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class CurrencyRevaluationItemConfiguration : IEntityTypeConfiguration<CurrencyRevaluationItem>
{
    public void Configure(EntityTypeBuilder<CurrencyRevaluationItem> builder)
    {
        builder.ToTable("TrnAccountsEvlDetail000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.AccountId, "AccountGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Balance, "Balance", "float", "(0)");
        builder.Column(x => x.EquivalentBalance, "EquivilantBalance", "float", "(0)");
        builder.Column(x => x.AccountCurrencyRate, "AccCurrencyVal", "float", "(0)");
        builder.Column(x => x.EqBalanceInDiffCurrency, "EqBalInDiffCurr", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.EvaluatedValue, "EvaluatedVal", "float", "(0)");
        builder.Column(x => x.EqEvaluationBalance, "EqEvlBalance", "float", "(0)");
    }
}

public class CurrencyRoundingConfiguration : IEntityTypeConfiguration<CurrencyRounding>
{
    public void Configure(EntityTypeBuilder<CurrencyRounding> builder)
    {
        builder.ToTable("TrnRoundSetting000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Currency, "Currency", "uniqueidentifier", "0x00");
        builder.Column(x => x.RoundType, "RoundType", "int", "(0)");
        builder.Column(x => x.RoundLevel, "RoundLevel", "int", "(0)");
    }
}

public class CurrencySalesAccountConfiguration : IEntityTypeConfiguration<CurrencySalesAccount>
{
    public void Configure(EntityTypeBuilder<CurrencySalesAccount> builder)
    {
        builder.ToTable("TrnCurrencySellsAcc000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.SalesAccountId, "SellsAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.SalesCostAccountId, "SellsCostAccGUID", "uniqueidentifier", "0x00");
    }
}

public class ExchangeRateConfiguration : IEntityTypeConfiguration<ExchangeRate>
{
    public void Configure(EntityTypeBuilder<ExchangeRate> builder)
    {
        builder.ToTable("TrnMh000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.InCurrencyRate, "InCurrencyVal", "float", "(0)");
        builder.Column(x => x.OutCurrencyRate, "OutCurrencyVal", "float", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.BuyTransferValue, "BuyTransferVal", "float", "(0)");
        builder.Column(x => x.SellTransferValue, "SellTransferVal", "float", "(0)");
    }
}

public class ExchangeRateOrderConfiguration : IEntityTypeConfiguration<ExchangeRateOrder>
{
    public void Configure(EntityTypeBuilder<ExchangeRateOrder> builder)
    {
        builder.ToTable("TrnMhCurrencySort000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.SortNumber, "SortNum", "int", "(0)");
        builder.Column(x => x.MulConst, "bMulConst", "bit", "(0)");
    }
}

public class ExchangeTypeCurrencyAccountConfiguration : IEntityTypeConfiguration<ExchangeTypeCurrencyAccount>
{
    public void Configure(EntityTypeBuilder<ExchangeTypeCurrencyAccount> builder)
    {
        builder.ToTable("TrnCurrencyAcc000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.TypeId, "TypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AccountId, "AccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.SalesAccount, "SellsAcc", "uniqueidentifier", "0x00");
        builder.Column(x => x.SalesCostAccount, "SellsCostAcc", "uniqueidentifier", "0x00");
    }
}
