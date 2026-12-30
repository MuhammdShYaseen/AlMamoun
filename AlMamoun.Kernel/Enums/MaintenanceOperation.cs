namespace AlMamoun.Kernel.Enums;

/// <summary>العملية في سجل الصيانة. الأرقام دون 1000 من إجراءات الأصل، وفيها أرقام لا تذكرها القاعدة فتُعرض برقمها. وما فوقها خاص بالمأمون.</summary>
public enum MaintenanceOperation
{
    ReindexDatabase = 1,
    RenumberBills = 2,
    RebuildStock = 3,
    RebuildBalances = 7,
    GenerateRates = 9,
    RepriceBills = 15,
    Renumber = 16,
    CollectBills = 17,
    CarryMaterialAges = 19,
    FixData = 1000,
    RegenerateEntries = 1001,
    MoveMovements = 1002,
    DeleteCards = 1003,
    ChangeCodes = 1004,
    DeleteLogs = 1005
}
