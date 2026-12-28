using AlMamoun.Application.Years;
using AlMamoun.Infrastructure.DataAccess.ContextDb;
using AlMamoun.Infrastructure.DatabaseBackup;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AlMamoun.Infrastructure.Years;

/// <summary>ينشئ قاعدة السنة الجديدة بجانب الحالية.</summary>
public sealed class YearFiles(SqlServerBackupService databases, IServiceScopeFactory scopes) : IYearFiles
{
    /// <summary>
    /// حركات القطاعات التي لم تُبنَ خدماتها بعد. كل قطاع يُبنى يضيف نقله إلى التدوير ويُزيل جدوله من هنا.
    /// </summary>
    private static readonly string[] Unsupported =
    [
        // التوزيع
        "DistPaid000", "DistVi000", "DistOrdersDetails000", "DistQuestAnswers000", "DistCommPointPeriods000",
        // الصرافة والحوالات
        "TrnBankTrans000", "TrnTransferBankOrder000", "TrnCurrencyFifo000", "TrnAccountsEvl000", "TrnDeposit000", "TrnCloseCashier000", "TrnExchange000",
        "TrnUserBalanceByCatigory000", "TrnStatement000", "TrnAgentVoucherPay000", "TrnTransferCompanyCard000", "TrnTransferVoucher000",
        // الأصول الثابتة
        "ax000", "dp000", "AssetPossessionsForm000", "AssetUtilizeContract000", "assetExclude000", "assTransferHeader000", "assTransferReportHeader000",
        // المشفى
        "hosCons000", "hosFDailyFollowing000", "hosConsumedMaster000", "hosGeneralTest000", "HosTreatmentPlan000", "hosAnalysisOrder000", "HosToDoAnalysis000",
        "hosPFile000", "hosRadioGraphyOrder000", "hosStay000", "hosReservation000", "hosFSurgery000",
        // التصنيع
        "DirectLaborAllocation000", "JobOrder000", "JocTrans000", "MN000", "expQtyRepHdr000", "MainProductionPlan000", "MNPS000", "ModifiedProductionPlan000",
        "ProductionPlan000",
        // نقاط البيع والمطاعم ومراكز الربحية
        "POSOrder000", "POSPayRecieveTable000", "ppr000", "POSPaymentsPackage000", "POSResetDrawer000", "PFCClosedDays000", "PFCPostedDays000", "PFCShipmentBill000",
        "RestOrder000", "RestDeletedOrders000", "RestEntry000", "RestResetDrawer000", "RestPeriod000"
    ];

    public async Task<IReadOnlyList<string>> FindUnsupportedAsync(CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AlMamounContext>();
        var checks = string.Join(" UNION ALL ", Unsupported.Select(t => $"SELECT N'{t}' AS [Value] WHERE EXISTS (SELECT 1 FROM [{t}])"));
        return await context.Database.SqlQueryRaw<string>(checks).ToListAsync(ct);
    }

    public Task<YearDocuments> CreateAsync(string database, YearKeep keep, Func<YearOpening, Task<YearDocuments>> fill, CancellationToken ct) =>
        databases.CopyAsync(database, async (connectionString, connection) =>
        {
            await YearCleaner.CleanAsync(connection, keep, ct);
            YearDocuments documents;
            await using (var scope = scopes.CreateAsyncScope())
            {
                // قبل أول استعمال للـ context، فتعمل كل خدمات هذا النطاق على القاعدة الجديدة
                scope.ServiceProvider.GetRequiredService<AlMamounContext>().Database.SetConnectionString(connectionString);
                documents = await fill(scope.ServiceProvider.GetRequiredService<YearOpening>());
            }
            await YearCleaner.RegisterAsync(connection, documents, ct);
            return documents;
        }, ct);
}
