using AlMamoun.Domain.Exchange.Operations;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Exchange/Operations مع جداولها.

public class CashDepositConfiguration : IEntityTypeConfiguration<CashDeposit>
{
    public void Configure(EntityTypeBuilder<CashDeposit> builder)
    {
        builder.ToTable("TrnDeposit000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.BranchId, "BranchGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.TypeId, "TypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.EntryId, "EntryGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyAccountId, "CurrencyAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.OwnerUserId, "OwnerUserGuid", "uniqueidentifier", "0x00");

        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class CashDepositItemConfiguration : IEntityTypeConfiguration<CashDepositItem>
{
    public void Configure(EntityTypeBuilder<CashDepositItem> builder)
    {
        builder.ToTable("TrnDepositDetail000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Amount, "Amount", "float", "(0)");
        builder.Column(x => x.AccountId, "AccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
    }
}

public class CashierClosingConfiguration : IEntityTypeConfiguration<CashierClosing>
{
    public void Configure(EntityTypeBuilder<CashierClosing> builder)
    {
        builder.ToTable("TrnCloseCashier000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "bigint", "(0)");
        builder.Column(x => x.BranchId, "BranchGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.ExchangeTypeId, "ExchangeTypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.AccountId, "AccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.EntryId, "EntryGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Type, "Type", "bigint", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.Amount, "Amount", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.CostCenterId, "CostGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.UserId, "UserGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CenterId, "CenterGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.OwnerUserId, "OwnerUserGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsCenter, "IsCenter", "int", "(0)");

        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class CashierClosingItemConfiguration : IEntityTypeConfiguration<CashierClosingItem>
{
    public void Configure(EntityTypeBuilder<CashierClosingItem> builder)
    {
        builder.ToTable("TrnCloseCashierDetail000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Number, "Number", "bigint", "(0)");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyClassId, "CurrencyClassGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Balance, "Balance", "float", "(0)");
        builder.Column(x => x.Amount, "Amount", "float", "(0)");
        builder.Column(x => x.CurrencyAverage, "CurrencyAvg", "float", "(0)");
    }
}

public class ExchangeCustomerConfiguration : IEntityTypeConfiguration<ExchangeCustomer>
{
    public void Configure(EntityTypeBuilder<ExchangeCustomer> builder)
    {
        builder.ToTable("TrnCustomer000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.FatherName, "FatherName", "nvarchar(250)", "''");
        builder.Column(x => x.MotherName, "MotherName", "nvarchar(250)", "''");
        builder.Column(x => x.Nationality, "Nation", "nvarchar(250)", "''");
        builder.Column(x => x.BirthDate, "BirthDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.BirthPlace, "BirthPlace", "nvarchar(250)", "''");
        builder.Column(x => x.Phone, "Phone", "nvarchar(250)", "''");
        builder.Column(x => x.IdentityType, "IdentityType", "nvarchar(250)", "''");
        builder.Column(x => x.IdentityNo, "IdentityNo", "nvarchar(250)", "''");
        builder.Column(x => x.IdentityDate, "IdentityDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.IdentityPlace, "IdentityPlace", "nvarchar(250)", "''");
        builder.Column(x => x.Address, "Address", "nvarchar(250)", "''");
        builder.Column(x => x.LastName, "LastName", "nvarchar(250)", "''");
    }
}

public class ExchangeDenominationConfiguration : IEntityTypeConfiguration<ExchangeDenomination>
{
    public void Configure(EntityTypeBuilder<ExchangeDenomination> builder)
    {
        builder.ToTable("TrnExchangeCurrClass000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ClassId, "ClassGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Value, "Value", "float", "(0)");
        builder.Column(x => x.CurrencyId, "CurGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PayValue, "PayValue", "int", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
    }
}

public class ExchangeLimitConfiguration : IEntityTypeConfiguration<ExchangeLimit>
{
    public void Configure(EntityTypeBuilder<ExchangeLimit> builder)
    {
        builder.ToTable("ExchangeProcessConditions000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.FromDate, "FromDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.ToDate, "ToDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.ProcessCount, "ProcessCnt", "int", "(0)");
        builder.Column(x => x.LinkOption, "LinkOption", "int", "(0)");
        builder.Column(x => x.TotalAllowedAmounts, "TotalAllowedAmounts", "float", "(0)");
        builder.Column(x => x.MyId, "MyGuid", "uniqueidentifier", "0x00");
    }
}

public class ExchangeOperationConfiguration : IEntityTypeConfiguration<ExchangeOperation>
{
    public void Configure(EntityTypeBuilder<ExchangeOperation> builder)
    {
        builder.ToTable("TrnExchange000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CashAmount, "CashAmount", "float", "(0)");
        builder.Column(x => x.CashCurrency, "CashCurrency", "uniqueidentifier", "0x00");
        builder.Column(x => x.CashCurrencyRate, "CashCurrencyVal", "float", "(0)");
        builder.Column(x => x.CashAccount, "CashAcc", "uniqueidentifier", "0x00");
        builder.Column(x => x.PayAmount, "PayAmount", "float", "(0)");
        builder.Column(x => x.PayCurrency, "PayCurrency", "uniqueidentifier", "0x00");
        builder.Column(x => x.PayCurrencyRate, "PayCurrencyVal", "float", "(0)");
        builder.Column(x => x.PayAccount, "PayAcc", "uniqueidentifier", "0x00");
        builder.Column(x => x.Note, "Note", "nvarchar(250)", "''");
        builder.Column(x => x.BranchId, "BranchGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.TypeId, "TypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.EntryId, "EntryGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.VoucherId, "VoucherGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.RoundValue, "RoundValue", "float", "(0)");
        builder.Column(x => x.RoundDir, "RoundDir", "int", "(0)");
        builder.Column(x => x.CustomerType, "CustomerType", "int", "(0)");
        builder.Column(x => x.CashRoundAmount, "CashRoundAmount", "float", "(0)");
        builder.Column(x => x.PayRoundAmount, "PayRoundAmount", "float", "(0)");
        builder.Column(x => x.CashCurrencyBalance, "CashCurBalance", "float", "(0)");
        builder.Column(x => x.CashAverageValue, "CashAvgVal", "float", "(0)");
        builder.Column(x => x.PayCurrencyBalance, "PayCurBalance", "float", "(0)");
        builder.Column(x => x.PayAverageValue, "PayAvgVal", "float", "(0)");
        builder.Column(x => x.OpType, "OpType", "int", "(0)");
        builder.Column(x => x.RoundCurrency, "RoundCurrency", "uniqueidentifier", "0x00");
        builder.Column(x => x.RoundCurrencyRate, "RoundCurrencyVal", "float", "(0)");
        builder.Column(x => x.CustomerName, "CustomerName", "nvarchar(250)", "''");
        builder.Column(x => x.CustomerIdentityNo, "CutomerIdentityNo", "nvarchar(250)", "''");
        builder.Column(x => x.CashNote, "CashNote", "nvarchar(250)", "''");
        builder.Column(x => x.PayNote, "PayNote", "nvarchar(250)", "''");
        builder.Column(x => x.Simple, "bSimple", "bit", "(0)");
        builder.Column(x => x.EvaluationCurrency, "EvlCurrency", "uniqueidentifier", "0x00");
        builder.Column(x => x.EvaluationCurrencyRate, "EvlCurrencyVal", "float", "(0)");
        builder.Column(x => x.Reason, "Reason", "nvarchar(100)", "''");
        builder.Column(x => x.InternalNumber, "InternalNumber", "int", "(0)");
        builder.Column(x => x.CustomerId, "CustomerGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CommissionAmount, "CommissionAmount", "float", "(0)");
        builder.Column(x => x.CommissionRatio, "CommissionRatio", "float", "(0)");
        builder.Column(x => x.CommissionNet, "CommissionNet", "float", "(0)");
        builder.Column(x => x.CommissionCurrency, "CommissionCurrency", "uniqueidentifier", "0x00");
        builder.Column(x => x.CancelEntryId, "CancelEntryGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.UserId, "UserGuid", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.Number, "TrnExchange000_ndx_455");
        builder.HasIndex(x => x.TypeId, "TrnExchange000_ndx_456");
        builder.Children(x => x.Items, x => x.ExchangeId);
    }
}

public class ExchangeOperationItemConfiguration : IEntityTypeConfiguration<ExchangeOperationItem>
{
    public void Configure(EntityTypeBuilder<ExchangeOperationItem> builder)
    {
        builder.ToTable("TrnExchangeDetail000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.CurrencyId, "CurrencyGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ExchangeId, "ExchangeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.CurrencyAverage, "CurrencyAvg", "float", "(0)");
        builder.Column(x => x.Amount, "Amount", "float", "(0)");
        builder.Column(x => x.AccountId, "AccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.InternalNumber, "InternalNumber", "int", "(0)");
    }
}

public class ExchangeTypeConfiguration : IEntityTypeConfiguration<ExchangeType>
{
    public void Configure(EntityTypeBuilder<ExchangeType> builder)
    {
        builder.ToTable("TrnExchangeTypes000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.SortNumber, "SortNum", "int", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Abbreviation, "Abbrev", "nvarchar(100)", "''");
        builder.Column(x => x.LatinAbbreviation, "LatinAbbrev", "nvarchar(100)", "''");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.ProfitAccountId, "ProfitAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AffectProfit, "bAffectProfit", "bit", "(0)");
        builder.Column(x => x.CanChangeCashAccount, "bCanChangeCashAcc", "bit", "(0)");
        builder.Column(x => x.AutoPostEntry, "bAutoPostEntry", "bit", "(0)");
        builder.Column(x => x.CanChangeCurrencyRate, "bCanChangeCurrVal", "bit", "(0)");
        builder.Column(x => x.BranchMask, "BranchMask", "bigint", "(0)");
        builder.Column(x => x.CanChangeDate, "bCanChangeDate", "bit", "(0)");
        builder.Column(x => x.CostCenterId, "CostGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.PrintType, "PrintType", "uniqueidentifier", "0x00");
        builder.Column(x => x.ForceCurrencyClasses, "bForceCurClasses", "bit", "(0)");
        builder.Column(x => x.RoundAccountId, "RoundAccGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ExchangeAccount, "ExchangeAcc", "uniqueidentifier", "0x00");
        builder.Column(x => x.DiffAccount, "DiffAcc", "uniqueidentifier", "0x00");
        builder.Column(x => x.ReportType, "ReportType", "int", "(0)");
        builder.Column(x => x.AutoContraAccount, "bAutoContraAcc", "bit", "(0)");
        builder.Column(x => x.MenuName, "MenuName", "nvarchar(250)", "''");
        builder.Column(x => x.MenuLatinName, "MenuLatinName", "nvarchar(250)", "''");
        builder.Column(x => x.CanAddNegativeBalance, "bCanAddnegBalance", "bit", "(0)");
        builder.Column(x => x.GroupCurrencyAccountId, "GroupCurrencyAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BillFormType, "BillFormType", "int", "(0)");
        builder.Column(x => x.CashTerm, "CashTerm", "nvarchar(100)", "''");
        builder.Column(x => x.PayTerm, "PayTerm", "nvarchar(100)", "''");
        builder.Column(x => x.IncludeCurrencyValueRange, "bIncludeCurValRange", "bit", "(0)");
        builder.Column(x => x.ManagerGroupCurrencyAccountId, "MngerGroupCurrencyAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsManagerType, "bIsManagerType", "bit", "(0)");
        builder.Column(x => x.ActivateCommission, "bActivateCommission", "bit", "(0)");
        builder.Column(x => x.ModifyCommission, "bModifyCommission", "bit", "(0)");
    }
}

public class UserCashAccountConfiguration : IEntityTypeConfiguration<UserCashAccount>
{
    public void Configure(EntityTypeBuilder<UserCashAccount> builder)
    {
        builder.ToTable("TRNUSERCASH000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.UserId, "UserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AccountId, "AccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DefaultAccount, "DefAcc", "int", "(0)");
    }
}

public class UserCashCostCenterConfiguration : IEntityTypeConfiguration<UserCashCostCenter>
{
    public void Configure(EntityTypeBuilder<UserCashCostCenter> builder)
    {
        builder.ToTable("TRNUSERCASHCOST000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.UserId, "UserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CostCenterId, "CostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ExchangeTypeId, "ExchangeTypeGuid", "uniqueidentifier", "0x00");
    }
}

public class UserCashCountConfiguration : IEntityTypeConfiguration<UserCashCount>
{
    public void Configure(EntityTypeBuilder<UserCashCount> builder)
    {
        builder.ToTable("TrnUserBalanceByCatigory000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.UserId, "UserGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.ExchangeTypesId, "ExchangeTypesGuid", "uniqueidentifier", "0x00");

        builder.Children(x => x.Items, x => x.ParentId);
    }
}

public class UserCashCountItemConfiguration : IEntityTypeConfiguration<UserCashCountItem>
{
    public void Configure(EntityTypeBuilder<UserCashCountItem> builder)
    {
        builder.ToTable("TrnUserBalanceByCatigoryDetails000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "Guid", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyId, "CurrGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.DetailId, "DetailGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Number, "Number", "float", "(0)");
    }
}
