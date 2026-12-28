using AlMamoun.Domain.Orders;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Orders مع جداولها.

public class MaterialEvaluationConfiguration : IEntityTypeConfiguration<MaterialEvaluation>
{
    public void Configure(EntityTypeBuilder<MaterialEvaluation> builder)
    {
        builder.ToTable("EVM000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.SupplierCustomerId, "SupplierGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.SupplierName, "SupplierName", "nvarchar(255)", "''");
        builder.Column(x => x.MaterialId, "MatGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialName, "MatName", "nvarchar(255)", "''");
        builder.Column(x => x.SampleType, "SampleType", "nvarchar(255)", "''");
        builder.Column(x => x.OrderDept, "OrderDept", "nvarchar(255)", "''");
        builder.Column(x => x.DeliverDate, "DileverDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.EvaluationDate, "EvalSampleDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Security, "Security", "int", "(0)");

        builder.HasIndex(x => x.SupplierCustomerId, "EVM000_ndx_243");
        builder.HasIndex(x => x.MaterialId, "EVM000_ndx_244");
        builder.Children(x => x.Tests, x => x.EvaluationId);
    }
}

public class MaterialEvaluationTestConfiguration : IEntityTypeConfiguration<MaterialEvaluationTest>
{
    public void Configure(EntityTypeBuilder<MaterialEvaluationTest> builder)
    {
        builder.ToTable("EVMI000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.EvaluationId, "EvmGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.SampleNumber, "SampleNumber", "nvarchar(255)", "''");
        builder.Column(x => x.TestType, "TestType", "nvarchar(255)", "''");
        builder.Column(x => x.TestResult, "TestResult", "nvarchar(255)", "''");
        builder.Column(x => x.AcceptedState, "AcceptedState", "nvarchar(255)", "''");
        builder.Column(x => x.Remarks, "Remarks", "nvarchar(255)", "''");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();

        builder.HasIndex(x => x.EvaluationId, "EVMI000_ndx_245");
    }
}

public class OrderAlternativeUserConfiguration : IEntityTypeConfiguration<OrderAlternativeUser>
{
    public void Configure(EntityTypeBuilder<OrderAlternativeUser> builder)
    {
        builder.ToTable("OrderAlternativeUsers000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.UserId, "UserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AlternativeUserId, "AlternativeUserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsActive, "IsActive", "bit", "(0)");
        builder.Column(x => x.IsLimitedActive, "IsLimitedActive", "bit", "(0)");
        builder.Column(x => x.StartDate, "StartDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.ExpireDate, "ExpireDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Kind, "Type", "int", "(0)");
        builder.Column(x => x.IsAllAvailableTypes, "IsAllAvailableTypes", "bit", "(0)");

        builder.Children(x => x.Types, x => x.ParentId);
    }
}

public class OrderAlternativeUserTypeConfiguration : IEntityTypeConfiguration<OrderAlternativeUserType>
{
    public void Configure(EntityTypeBuilder<OrderAlternativeUserType> builder)
    {
        builder.ToTable("OrderAlternativeUserTypes000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.OrderTypeId, "OrderTypeGUID", "uniqueidentifier", "0x00");
    }
}

public class OrderApprovalDecisionConfiguration : IEntityTypeConfiguration<OrderApprovalDecision>
{
    public void Configure(EntityTypeBuilder<OrderApprovalDecision> builder)
    {
        builder.ToTable("OrderApprovalStates000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.ParentId, "ParentGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.UserId, "UserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.AlternativeCardId, "AlternativeUserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.IsApproved, "IsApproved", "bit", "(0)");
        builder.Column(x => x.OperationTime, "OperationTime", "datetime", "'1/1/1980'");
        builder.Column(x => x.ComputerName, "ComputerName", "nvarchar(500)", "''");
    }
}

public class OrderApproverConfiguration : IEntityTypeConfiguration<OrderApprover>
{
    public void Configure(EntityTypeBuilder<OrderApprover> builder)
    {
        builder.ToTable("OrderApprovals000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.OrderId, "OrderGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.UserId, "UserGuid", "uniqueidentifier", "0x00");
    }
}

public class OrderDocumentConfiguration : IEntityTypeConfiguration<OrderDocument>
{
    public void Configure(EntityTypeBuilder<OrderDocument> builder)
    {
        builder.ToTable("ORDOC000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");
    }
}

public class OrderDocumentAchievementConfiguration : IEntityTypeConfiguration<OrderDocumentAchievement>
{
    public void Configure(EntityTypeBuilder<OrderDocumentAchievement> builder)
    {
        builder.ToTable("DOCACH000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.TypeId, "TypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.OrderId, "OrderGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.DocumentId, "DocGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Achieved, "Achieved", "int", "(0)");
        builder.Column(x => x.Path, "Path", "nvarchar(250)", "''");

        builder.HasIndex(x => x.TypeId, "DOCACH000_ndx_248");
        builder.HasIndex(x => x.OrderId, "DOCACH000_ndx_249");
        builder.HasIndex(x => x.DocumentId, "DOCACH000_ndx_250");
    }
}

public class OrderInfoConfiguration : IEntityTypeConfiguration<OrderInfo>
{
    public void Configure(EntityTypeBuilder<OrderInfo> builder)
    {
        builder.ToTable("ORADDINFO000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.OrderId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ShippingCondition, "ORDERSHIPCONDITION", "nvarchar(250)", "''");
        builder.Column(x => x.SuggestedArrivalDate, "SADATE", "datetime", "'1/1/1980'");
        builder.Column(x => x.SuggestedDeliveryDate, "SDDATE", "datetime", "'1/1/1980'");
        builder.Column(x => x.ApprovalDate, "SPDATE", "datetime", "'1/1/1980'");
        builder.Column(x => x.SuggestedShippingDate, "SSDATE", "datetime", "'1/1/1980'");
        builder.Column(x => x.AgreedArrivalDate, "AADATE", "datetime", "'1/1/1980'");
        builder.Column(x => x.AgreedDeliveryDate, "ADDATE", "datetime", "'1/1/1980'");
        builder.Column(x => x.ExpectedDeliveryDate, "APDATE", "datetime", "'1/1/1980'");
        builder.Column(x => x.AgreedShippingDate, "ASDATE", "datetime", "'1/1/1980'");
        builder.Column(x => x.Finished, "Finished", "int", "(0)");
        builder.Column(x => x.CancelledFlag, "Add1", "nvarchar(250)", "''");
        builder.Column(x => x.Add2, "Add2", "nvarchar(250)", "''");
        builder.Column(x => x.Add3, "Add3", "nvarchar(250)", "''");
        builder.Column(x => x.Add4, "Add4", "nvarchar(250)", "''");
        builder.Column(x => x.PaymentRule, "PTType", "int", "(0)");
        builder.Column(x => x.PaymentDateField, "PTOrderDate", "int", "(0)");
        builder.Column(x => x.PaymentDate, "PTDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.PaymentDays, "PTDaysCount", "int", "(0)");
        builder.Column(x => x.ShippingType, "ShippingType", "nvarchar(250)", "''");
        builder.Column(x => x.ShippingCompany, "ShippingCompany", "nvarchar(250)", "''");
        builder.Column(x => x.DeliveryConditions, "DeliveryConditions", "nvarchar(250)", "''");
        builder.Column(x => x.ArrivalPosition, "ArrivalPosition", "nvarchar(250)", "''");
        builder.Column(x => x.Bank, "Bank", "nvarchar(250)", "''");
        builder.Column(x => x.AccountNumber, "AccountNumber", "nvarchar(250)", "''");
        builder.Column(x => x.CreditNumber, "CreditNumber", "nvarchar(250)", "''");
        builder.Column(x => x.ExpectedDate, "ExpectedDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.FinishDate, "FDATE", "datetime", "'1/1/1980'");

        builder.HasIndex(x => x.OrderId, "ORADDINFO000_ndx_234");
    }
}

public class OrderItemMovementConfiguration : IEntityTypeConfiguration<OrderItemMovement>
{
    public void Configure(EntityTypeBuilder<OrderItemMovement> builder)
    {
        builder.ToTable("ori000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.OrderItemId, "POIGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Quantity, "Qty", "float", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.OrderId, "POGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.BillId, "BuGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.OrderStateId, "TypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.BonusPostedQuantity, "BonusPostedQty", "float", "(0)");
        builder.Column(x => x.IsRecycled, "bIsRecycled", "bit", "(0)");

        builder.HasIndex(x => x.OrderId, "ori000_ndx_221");
        builder.HasIndex(x => x.OrderItemId, "ori000_ndx_222");
        builder.HasIndex(x => x.Number, "ori000_ndx_223");
        builder.HasIndex(x => x.Date, "ori000_ndx_224");
        builder.HasIndex(x => x.Type, "ori000_ndx_225");
        builder.HasIndex(x => x.OrderStateId, "ori000_ndx_226");
    }
}

public class OrderManagerApprovalConfiguration : IEntityTypeConfiguration<OrderManagerApproval>
{
    public void Configure(EntityTypeBuilder<OrderManagerApproval> builder)
    {
        builder.ToTable("MGRAPP000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.UserId, "UserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.OrderId, "OrderGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ApprovalDate, "ApprovalDate", "datetime", "'1/1/1980'");

        builder.HasIndex(x => x.UserId, "MGRAPP000_ndx_253");
        builder.HasIndex(x => x.OrderId, "MGRAPP000_ndx_254");
        builder.HasIndex(x => x.ApprovalDate, "MGRAPP000_ndx_255");
    }
}

public class OrderPaymentConfiguration : IEntityTypeConfiguration<OrderPayment>
{
    public void Configure(EntityTypeBuilder<OrderPayment> builder)
    {
        builder.ToTable("OrderPayments000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.OrderId, "BillGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.PayDate, "PayDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Value, "Value", "float", "(0)");
        builder.Column(x => x.Percentage, "Percentage", "float", "(0)");

        builder.HasIndex(x => x.OrderId, "OrderPayments000_ndx_256");
        builder.HasIndex(x => x.Number, "OrderPayments000_ndx_257");
    }
}

public class OrderRelationConfiguration : IEntityTypeConfiguration<OrderRelation>
{
    public void Configure(EntityTypeBuilder<OrderRelation> builder)
    {
        builder.ToTable("ORREL000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.OrderId, "ORGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ParentOrderId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ParentOrderTypeId, "OrParentTypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.OrderNumber, "ORNumber", "int", "(0)");
        builder.Column(x => x.ParentOrderNumber, "ORParentNumber", "int", "(0)");

        builder.HasIndex(x => x.OrderId, "ORREL000_ndx_231");
        builder.HasIndex(x => x.ParentOrderId, "ORREL000_ndx_232");
        builder.HasIndex(x => x.ParentOrderTypeId, "ORREL000_ndx_233");
    }
}

public class OrderScheduleConfiguration : IEntityTypeConfiguration<OrderSchedule>
{
    public void Configure(EntityTypeBuilder<OrderSchedule> builder)
    {
        builder.ToTable("OrderTimeSchedule000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.OrderId, "OrderGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.OrderTypeId, "OrderTypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CalculationOption, "CalcOption", "int", "(0)");

        builder.Children(x => x.Items, x => x.ScheduleId);
    }
}

public class OrderScheduleItemConfiguration : IEntityTypeConfiguration<OrderScheduleItem>
{
    public void Configure(EntityTypeBuilder<OrderScheduleItem> builder)
    {
        builder.ToTable("OrderTimeScheduleItems000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ScheduleId, "OTSParent", "uniqueidentifier", "0x00");
        builder.Column(x => x.Order, "Order", "int", "(0)");
        builder.Column(x => x.StateId, "StateGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.StartDate, "StartDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.EndDate, "EndDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.VacationDays, "VacationDays", "int", "(0)");
        builder.Column(x => x.WorkDays, "ResultDays", "int", "(0)");
    }
}

public class OrderStateConfiguration : IEntityTypeConfiguration<OrderState>
{
    public void Configure(EntityTypeBuilder<OrderState> builder)
    {
        builder.ToTable("oit000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Direction, "Type", "int", "(0)");
        builder.Column(x => x.Sequence, "PostQty", "int", "(0)");
        builder.Column(x => x.Operation, "Operation", "int", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.GeneratedTypeId, "BillGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CountsAsCompleted, "QtyStageCompleted", "bit", "(0)");
        builder.Column(x => x.IsGeneratedTypeFixed, "FixedDefaultBillType", "bit", "(0)");
        builder.Column(x => x.BillTypeCode, "BillType", "int", "(0)");

        builder.HasIndex(x => x.Number, "oit000_ndx_227");
    }
}

public class OrderStateDelayConfiguration : IEntityTypeConfiguration<OrderStateDelay>
{
    public void Configure(EntityTypeBuilder<OrderStateDelay> builder)
    {
        builder.ToTable("OrdersStatesDelays000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.OrderId, "OrderGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.UserId, "UserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.StateId, "StateGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DelayDays, "DelayDays", "int", "(0)");
        builder.Column(x => x.MaterialId, "MaterialGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.DelayQuantity, "DelayQuantity", "float", "(0)");
        builder.Column(x => x.DateCreated, "DateCreated", "datetime", "'1/1/1980'");
        builder.Column(x => x.WasKnown, "IsUpdated", "bit", "(0)");
        builder.Column(x => x.IsPartiallyPassed, "PartiallyPosted", "bit", "(0)");
        builder.Column(x => x.IsNeverPassed, "NeverPostedFrom", "bit", "(0)");
    }
}

public class OrderTypeApproverConfiguration : IEntityTypeConfiguration<OrderTypeApprover>
{
    public void Configure(EntityTypeBuilder<OrderTypeApprover> builder)
    {
        builder.ToTable("USRAPP000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.OrderTypeId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.UserId, "UserGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Order, "Order", "int", "(0)");

        builder.HasIndex(x => x.OrderTypeId, "USRAPP000_ndx_251");
        builder.HasIndex(x => x.UserId, "USRAPP000_ndx_252");
    }
}

public class OrderTypeDocumentConfiguration : IEntityTypeConfiguration<OrderTypeDocument>
{
    public void Configure(EntityTypeBuilder<OrderTypeDocument> builder)
    {
        builder.ToTable("ORDOCVS000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.TypeId, "TypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.DocumentId, "DocGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Selected, "Selected", "int", "(0)");

        builder.HasIndex(x => x.TypeId, "ORDOCVS000_ndx_246");
        builder.HasIndex(x => x.DocumentId, "ORDOCVS000_ndx_247");
    }
}

public class OrderTypeMessageRecipientConfiguration : IEntityTypeConfiguration<OrderTypeMessageRecipient>
{
    public void Configure(EntityTypeBuilder<OrderTypeMessageRecipient> builder)
    {
        builder.ToTable("OMSG000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.OrderTypeId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ReceiverId, "ReciverGUID", "uniqueidentifier", "0x00");

        builder.HasIndex(x => x.OrderTypeId, "OMSG000_ndx_237");
        builder.HasIndex(x => x.ReceiverId, "OMSG000_ndx_238");
    }
}

public class OrderTypeStateConfiguration : IEntityTypeConfiguration<OrderTypeState>
{
    public void Configure(EntityTypeBuilder<OrderTypeState> builder)
    {
        builder.ToTable("OITVS000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.OrderStateId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.OrderTypeId, "OTGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Selected, "Selected", "bit", "(0)");
        builder.Column(x => x.SubStateNumber, "SubSNumber", "int", "(0)");
        builder.Column(x => x.Note, "Note", "nvarchar(250)", "''");
        builder.Column(x => x.StateOrder, "StateOrder", "int", "(0)");

        builder.HasIndex(x => x.OrderStateId, "OITVS000_ndx_235");
        builder.HasIndex(x => x.OrderTypeId, "OITVS000_ndx_236");
    }
}

public class PurchasePlanConfiguration : IEntityTypeConfiguration<PurchasePlan>
{
    public void Configure(EntityTypeBuilder<PurchasePlan> builder)
    {
        builder.ToTable("ppo000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Code, "OrderNum", "nvarchar(250)", "''");
        builder.Column(x => x.SupplierCustomerId, "Supplier", "uniqueidentifier", "0x00");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.CurrencyId, "CurrencyGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.CurrencyRate, "CurrencyVal", "float", "(0)");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
        builder.Column(x => x.PurchaseOrderId, "POGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.OrderTypeId, "TypeGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.Security, "Security", "int", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.OnlyShortage, "IsNotAvailableQuantity", "bit", "(0)");

        builder.HasIndex(x => x.OrderTypeId, "ppo000_ndx_212");
        builder.HasIndex(x => x.Number, "ppo000_ndx_213");
        builder.HasIndex(x => x.Code, "ppo000_ndx_214");
        builder.HasIndex(x => x.SupplierCustomerId, "ppo000_ndx_215");
        builder.HasIndex(x => x.PurchaseOrderId, "ppo000_ndx_216");
        builder.Children(x => x.Items, x => x.PurchasePlanId);
    }
}

public class PurchasePlanItemConfiguration : IEntityTypeConfiguration<PurchasePlanItem>
{
    public void Configure(EntityTypeBuilder<PurchasePlanItem> builder)
    {
        builder.ToTable("ppi000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.PurchasePlanId, "PPOGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.SalesOrderId, "SOGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.OrderItemId, "SOIGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.MaterialId, "MatGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Type, "Type", "int", "(0)");
        builder.Column(x => x.Quantity, "Quantity", "float", "(0)");
        builder.Column(x => x.IsQuantityNotCalculated, "IsQuantityNotCalculated", "int", "(0)");
        builder.Column(x => x.PreparationDate, "PreparationDate", "datetime", "'1/1/1980'");

        builder.HasIndex(x => x.PurchasePlanId, "ppi000_ndx_217");
        builder.HasIndex(x => x.SalesOrderId, "ppi000_ndx_218");
        builder.HasIndex(x => x.OrderItemId, "ppi000_ndx_219");
        builder.HasIndex(x => x.MaterialId, "ppi000_ndx_220");
    }
}

public class SupplierEvaluationConfiguration : IEntityTypeConfiguration<SupplierEvaluation>
{
    public void Configure(EntityTypeBuilder<SupplierEvaluation> builder)
    {
        builder.ToTable("EVS000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.SupplierCustomerId, "SupplierGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.SupplierName, "SupplierName", "nvarchar(250)", "''");
        builder.Column(x => x.OrderTypeId, "POTypeGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.OrderTypeName, "POTypeName", "nvarchar(250)", "''");
        builder.Column(x => x.OrderNumber, "PONumber", "int", "(0)");
        builder.Column(x => x.Date, "Date", "datetime", "'1/1/1980'");
        builder.Column(x => x.Remarks, "Remarks", "nvarchar(1000)", "''");
        builder.Column(x => x.Security, "Security", "int", "(0)");

        builder.HasIndex(x => x.SupplierCustomerId, "EVS000_ndx_239");
        builder.HasIndex(x => x.OrderTypeId, "EVS000_ndx_240");
        builder.Children(x => x.Items, x => x.EvaluationId);
    }
}

public class SupplierEvaluationCriterionConfiguration : IEntityTypeConfiguration<SupplierEvaluationCriterion>
{
    public void Configure(EntityTypeBuilder<SupplierEvaluationCriterion> builder)
    {
        builder.ToTable("EVC000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Number, "Number", "int", "(0)");
        builder.Column(x => x.Name, "Name", "nvarchar(250)", "''");
        builder.Column(x => x.LatinName, "LatinName", "nvarchar(250)", "''");
        builder.Column(x => x.Importance, "Importance", "int", "(0)");
        builder.Column(x => x.LowDegree, "LowDegree", "int", "(0)");
        builder.Column(x => x.Selected, "Selected", "int", "(0)");
        builder.Column(x => x.Security, "Security", "int", "(0)");
    }
}

public class SupplierEvaluationItemConfiguration : IEntityTypeConfiguration<SupplierEvaluationItem>
{
    public void Configure(EntityTypeBuilder<SupplierEvaluationItem> builder)
    {
        builder.ToTable("EVSI000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.EvaluationId, "EvsGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.CriterionId, "EvcGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Degree, "Degree", "int", "(0)");
        builder.Column(x => x.Remarks, "Remarks", "nvarchar(255)", "''");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();

        builder.HasIndex(x => x.EvaluationId, "EVSI000_ndx_241");
        builder.HasIndex(x => x.CriterionId, "EVSI000_ndx_242");
    }
}
