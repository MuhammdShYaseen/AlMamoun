using AlMamoun.Domain.Distribution.Distributors;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Distribution/Distributors مع جداولها.

public class DistributionHierarchyConfiguration : IEntityTypeConfiguration<DistributionHierarchy>
{
    public void Configure(EntityTypeBuilder<DistributionHierarchy> builder)
    {
        builder.ToTable("DistHi000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.TypeId, "TypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.BranchMask, "branchMask", "bigint", "(0)");
    }
}

public class DistributionHierarchyTypeConfiguration : IEntityTypeConfiguration<DistributionHierarchyType>
{
    public void Configure(EntityTypeBuilder<DistributionHierarchyType> builder)
    {
        builder.ToTable("DistHt000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
    }
}

public class DistributionSalesmanConfiguration : IEntityTypeConfiguration<DistributionSalesman>
{
    public void Configure(EntityTypeBuilder<DistributionSalesman> builder)
    {
        builder.ToTable("DistSalesman000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.CostCenterId, "CostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AccountId, "AccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.TypeId, "TypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchMask, "branchMask", "bigint", "(0)");
    }
}

public class DistributionVanConfiguration : IEntityTypeConfiguration<DistributionVan>
{
    public void Configure(EntityTypeBuilder<DistributionVan> builder)
    {
        builder.ToTable("DistVan000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Capacity, "Capacity", "float", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.BranchMask, "branchMask", "bigint", "(0)");
    }
}

public class DistributorConfiguration : IEntityTypeConfiguration<Distributor>
{
    public void Configure(EntityTypeBuilder<Distributor> builder)
    {
        builder.ToTable("Distributor000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.HierarchyId, "HierarchyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.VanId, "VanGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.StoreId, "StoreGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.PalmUserName, "PalmUserName", "nvarchar(250)", "''");
        builder.Column(x => x.MaterialGroupId, "MatGroupGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerAccountId, "CustAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AccountId, "AccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ExportStoreId, "ExportStoreGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ExportCostId, "ExportCostGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialSortField, "MatSortFld", "nvarchar(250)", "''");
        builder.Column(x => x.CustomerSortField, "CustSortFld", "nvarchar(250)", "''");
        builder.Column(x => x.LedgerStartDate, "GLStartDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.LedgerEndDate, "GLEndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.LedgerStartDateFlag, "GLStartDateFlag", "int", "(0)");
        builder.Column(x => x.ExportAccountFlag, "ExportAccFlag", "int", "(0)");
        builder.Column(x => x.ExportStoreFlag, "ExportStoreFlag", "int", "(0)");
        builder.Column(x => x.ExportCostsFlag, "ExportCostsFlag", "int", "(0)");
        builder.Column(x => x.MaterialConditionNumber, "MatCondId", "int", "(0)");
        builder.Column(x => x.CustomerConditionNumber, "CustCondId", "int", "(0)");
        builder.Column(x => x.ExportSerialNumberFlag, "ExportSerialNumFlag", "int", "(0)");
        builder.Column(x => x.ExportEmptyMaterialFlag, "ExportEmptyMaterialFlag", "int", "(0)");
        builder.Column(x => x.License, "License", "nvarchar(250)", "''");
        builder.Column(x => x.PrimSalesmanId, "PrimSalesmanGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AssisSalesmanId, "AssisSalesmanGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DriverAccountId, "DriverAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.TypeId, "TypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrentSalesman, "CurrSaleMan", "int", "(0)");
        builder.Column(x => x.VisitPerDay, "VisitPerDay", "int", "(0)");
        builder.Column(x => x.ItemDiscountType, "ItemDiscType", "int", "(0)");
        builder.Column(x => x.CustomersAccountId, "CustomersAccGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AutoPostBill, "AutoPostBill", "bit", "(0)");
        builder.Column(x => x.AutoGenerateBillEntry, "AutoGenBillEntry", "bit", "(0)");
        builder.Column(x => x.AccessByBarcode, "AccessByBarcode", "bit", "(0)");
        builder.Column(x => x.NoOvertakeMaxDebit, "NoOvertakeMaxDebit", "bit", "(0)");
        builder.Column(x => x.CustomerBalanceByJobCost, "CustBalanceByJobCost", "bit", "(0)");
        builder.Column(x => x.OutNegative, "OutNegative", "bit", "(0)");
        builder.Column(x => x.CanChangePrice, "CanChangePrice", "bit", "(0)");
        builder.Column(x => x.ShowTodayRoute, "ShowTodayRoute", "bit", "(0)");
        builder.Column(x => x.UseCustomerLastPrice, "UseCustLastPrice", "bit", "(0)");
        builder.Column(x => x.ExportAllCustomerDetailFlag, "ExportAllCustDetailFlag", "bit", "(0)");
        builder.Column(x => x.CustomerBarcodeHasValidate, "CustBarcodeHasValidate", "bit", "(0)");
        builder.Column(x => x.DefaultPayType, "DefaultPayType", "int", "(0)");
        builder.Column(x => x.DistributorPassword, "DistributorPassword", "nvarchar(250)", "''");
        builder.Column(x => x.SupervisorPassword, "SupervisorPassword", "nvarchar(250)", "''");
        builder.Column(x => x.BranchMask, "branchMask", "bigint", "(0)");
        builder.Column(x => x.CanChangeCustomerBarcode, "CanChangeCustBarcode", "bit", "(0)");
        builder.Column(x => x.PrintPrice, "PrintPrice", "int", "(0)");
        builder.Column(x => x.ExportOffers, "ExportOffers", "bit", "(0)");
        builder.Column(x => x.CheckBillOffers, "CheckBillOffers", "bit", "(0)");
        builder.Column(x => x.CanAddBonus, "CanAddBonus", "bit", "(0)");
        builder.Column(x => x.AddMaterialByBarcode, "AddMatByBarcode", "bit", "(0)");
        builder.Column(x => x.CanUpdateOffer, "CanUpdateOffer", "bit", "(0)");
        builder.Column(x => x.ExportAfterZeroAccount, "ExportAfterZeroAcc", "bit", "(0)");
        builder.Column(x => x.CanAddCustomer, "CanAddCustomer", "bit", "(0)");
        builder.Column(x => x.ChangeCustomerCard, "ChangeCustCard", "bit", "(0)");
        builder.Column(x => x.IsSync, "IsSync", "bit", "(0)");
        builder.Column(x => x.MaterialConditionId, "MatCondGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CustomerConditionId, "CustCondGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DeviceType, "DeviceType", "int", "(0)");
        builder.Column(x => x.ExportCustomerAccount, "ExportCustAcc", "bit", "(0)");
        builder.Column(x => x.AccessByRfid, "AccessByRFID", "bit", "(0)");
        builder.Column(x => x.IgnoreNoDetailsVisits, "IgnoreNoDetailsVisits", "bit", "(0)");
        builder.Column(x => x.ExportCustomerAccountDays, "ExportCustAccDays", "bit", "(0)");
        builder.Column(x => x.ExportCustomerAccountDaysNumber, "ExportCustAccDaysNumber", "int", "(0)");
        builder.Column(x => x.ExportDetailedCustomerAccount, "ExportDetailedCustAcc", "bit", "(0)");
        builder.Column(x => x.ExportCustomerInRouteOnly, "ExportCustInRouteOnly", "bit", "(0)");
        builder.Column(x => x.OutRouteVisitsNumber, "OutRouteVisitsNumber", "int", "(0)");
        builder.Column(x => x.CanUpdateBill, "CanUpdateBill", "bit", "(0)");
        builder.Column(x => x.CanDeleteBill, "CanDeleteBill", "bit", "(0)");
        builder.Column(x => x.EndVisitByBarcode, "EndVisitByBarcode", "bit", "(0)");
        builder.Column(x => x.UseStockOfCustomer, "UseStockOfCust", "int", "(0)");
        builder.Column(x => x.UseShelfShare, "UseShelfShare", "int", "(0)");
        builder.Column(x => x.UseActivity, "UseActivity", "int", "(0)");
        builder.Column(x => x.UseCustomerTarget, "UseCustTarget", "int", "(0)");
        builder.Column(x => x.ShowCustomerInfo, "ShowCustInfo", "int", "(0)");
        builder.Column(x => x.ShowQuestionnaire, "ShowQuestionnaire", "int", "(0)");
        builder.Column(x => x.ShowBills, "ShowBills", "int", "(0)");
        builder.Column(x => x.ShowEntries, "ShowEntries", "int", "(0)");
        builder.Column(x => x.ShowRequiredMaterials, "ShowRequiredMaterials", "int", "(0)");
        builder.Column(x => x.SpecifyOrder, "SpecifyOrder", "bit", "(0)");
        builder.Column(x => x.LastBillNumber, "LastBuNumber", "int", "(0)");
        builder.Column(x => x.LastEnNumber, "LastEnNumber", "int", "(0)");
        builder.Column(x => x.UploadPassword, "UploadPassword", "nvarchar(250)", "''");
        builder.Column(x => x.ResetDaily, "ResetDaily", "int", "(0)");
        builder.Column(x => x.UseCustomerPrice, "UseCustomerPrice", "int", "(0)");
        builder.Column(x => x.HideEmptyMaterialInEntryBills, "HideEmptyMatInEntryBills", "bit", "(0)");
        builder.Column(x => x.CanUseGprs, "CanUseGPRS", "bit", "(0)");
        builder.Column(x => x.VerificationStore, "VerificationStore", "uniqueidentifier", "0x00");
        builder.Column(x => x.GprsTransferTypeId, "GPRSTransferType", "uniqueidentifier", "0x00");
        builder.Column(x => x.UploadBranch, "UploadBranch", "uniqueidentifier", "0x00");
        builder.Column(x => x.AverageVisitPeriod, "AverageVisitPeriod", "float", "(0)");
        builder.Column(x => x.ShowNearbyCustomersOnly, "ShowNearbyCustomersOnly", "bit", "(0)");
        builder.Column(x => x.NewCustomerDefaultPrice, "NewCustomerDefaultPrice", "int", "(0)");
        builder.Column(x => x.CanUseExpenses, "CanUseExpenses", "int", "(0)");
        builder.Column(x => x.UserId, "UserGuid", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.License, "Distributor000_Key_0").IsUnique().HasFilter(null);
    }
}

public class DistributorAssignmentConfiguration : IEntityTypeConfiguration<DistributorAssignment>
{
    public void Configure(EntityTypeBuilder<DistributorAssignment> builder)
    {
        builder.ToTable("DistDd000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.DistributorId, "DistributorGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ObjectType, "ObjectType", "int", "(0)");
        builder.Column(x => x.ObjectId, "ObjectGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ObjectNumber, "ObjectNumber", "int", "(0)");
    }
}

public class DistributorExpenseConfiguration : IEntityTypeConfiguration<DistributorExpense>
{
    public void Configure(EntityTypeBuilder<DistributorExpense> builder)
    {
        builder.ToTable("DistExpenses000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Code, "Code", "nvarchar(100)", "''");
        builder.Column(x => x.AccountId, "AccountGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.EntryTypeId, "EntryTypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");
    }
}

public class DistributorLocationConfiguration : IEntityTypeConfiguration<DistributorLocation>
{
    public void Configure(EntityTypeBuilder<DistributorLocation> builder)
    {
        builder.ToTable("DistLocationLog000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.DistributorId, "DistributorGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Lat, "Lat", "float", "(0)");
        builder.Column(x => x.Lon, "Lon", "float", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
    }
}

public class DistributorSettlementConfiguration : IEntityTypeConfiguration<DistributorSettlement>
{
    public void Configure(EntityTypeBuilder<DistributorSettlement> builder)
    {
        builder.ToTable("DistPaid000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.DistributorId, "DistGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.NetLoadValue, "NetLoadValue", "float", "(0)");
        builder.Column(x => x.BonusValue, "BonusValue", "float", "(0)");
        builder.Column(x => x.DiscountValue, "DiscountValue", "float", "(0)");
        builder.Column(x => x.DebtsGranted, "DebtsGranted", "float", "(0)");
        builder.Column(x => x.DebtsCollected, "DebtsCollected", "float", "(0)");
        builder.Column(x => x.AccountPaidId, "AccPaidGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.EntryId, "EntryGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.EntryNumber, "EntryNumber", "int", "(0)");
        builder.Column(x => x.ClosePaidState, "ClosePaidState", "bit", "(0)");
        builder.Column(x => x.SalesmanId, "SalesManGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.SalesmanStoreId, "SalesManStoreGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.EntryTypeId, "EntryTypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.BranchId, "BranchGuid", "uniqueidentifier", "0x00");
    }
}
