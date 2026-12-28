using System.Data.Common;
using AlMamoun.Infrastructure.DatabaseBackup;

namespace AlMamoun.Infrastructure.Years;

/// <summary>قطاعات لا يعرف التدوير والدمج كيف ينقلان حركاتها، فيُرفض الملف الذي فيه شيء منها بدل أن تضيع بصمت.</summary>
internal static class UnsupportedSectors
{
    /// <summary>
    /// حركات القطاعات التي لم تُبنَ خدماتها بعد. كل قطاع يُبنى يضيف نقله إلى التدوير ويُزيل جدوله من هنا.
    /// </summary>
    private static readonly string[] Tables =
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

    /// <summary>الجداول التي فيها حركات من هذه القطاعات.</summary>
    /// <param name="database">قاعدة على السيرفر نفسه.</param>
    public static async Task<List<string>> FindAsync(DbConnection connection, string database, CancellationToken ct)
    {
        var name = DatabasePreparation.Quote(database);
        var existing = (await connection.RowsAsync($"SELECT name FROM {name}.sys.tables", ct)).Select(r => (string)r["name"]!).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var checks = Tables.Where(existing.Contains).Select(t => $"SELECT N'{t}' AS name WHERE EXISTS (SELECT 1 FROM {name}.dbo.[{t}])").ToList();
        return checks.Count == 0 ? [] : (await connection.RowsAsync(string.Join(" UNION ALL ", checks), ct)).ConvertAll(r => (string)r["name"]!);
    }
}
