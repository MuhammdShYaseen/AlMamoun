using AlMamoun.Kernel.Enums;

namespace AlMamoun.Infrastructure.DataChecks;

/// <summary>السجل الذي يُفحص، ومنه اسمه. x هو السجل في كل الشروط.</summary>
internal enum Subject { Account, CostCenter, Group, Material, Store, Currency, BillType, VoucherType, ChequeType, Bill, Entry, Cheque, Transfer, Row }

/// <summary>فحص وتصحيحه.</summary>
/// <param name="Where">شرط وجود المشكلة.</param>
/// <param name="Fix">أوامر التصحيح، أو null إذا كان القرار للمستخدم.</param>
/// <param name="From">جدول السجل إذا كان Subject هو Row.</param>
/// <param name="With">جدول محسوب يسبق الاستعلام، واسمه u.</param>
/// <param name="ChangesBalances">يلزم بعده إعادة حساب الأرصدة.</param>
internal sealed record DataCheckRule(
    DataCheck Check, Subject Subject, string Where, string? Fix = null, string From = "", string With = "", string Join = "", string? Stored = null, string? Expected = null,
    bool ChangesBalances = false)
{
    /// <summary>جدول شجرة: يُفحص بغير SQL. انظر DataCheckService.</summary>
    public string? Tree { get; init; }

    public bool CanFix => Fix is not null || Tree is not null || Check is DataCheck.EntryAccount or DataCheck.EntryCostCenter or DataCheck.EmptyValues;
}

/// <summary>
/// شروط الفحوص. المصدر: إجراءات prcCheckDB_*. تعمل على الجداول مباشرة، لأن السجل المعطوب لا يمكن تحميله في الدومين أحياناً.
/// القاعدة نفسها تمنع بعض ما يفحصه الأصل: تكرار أرقام المستندات وحسابات المواد.
/// </summary>
internal static class DataCheckRules
{
    /// <summary>فرق المجاميع في الفاتورة، كالأصل.</summary>
    private const string BillTolerance = "0.1";
    private const string EntryTolerance = "0.0009";
    private const string Base = "(SELECT TOP 1 [GUID] FROM my000 ORDER BY [Number])";

    private static readonly string[] BillTypeAccounts =
        ["DefBillAccGUID", "DefCashAccGUID", "DefDiscAccGUID", "DefExtraAccGUID", "DefVATAccGUID", "DefCostAccGUID", "DefStockAccGUID", "DefBonusAccGUID", "DefBonusContraAccGUID"];

    private static readonly string[] ChequeTypeAccounts =
    [
        "DefPayAccGUID", "DefRecAccGUID", "DefColAccGUID", "DefRecOrPayAccGUID", "DefUnderDisAccGUID", "DefComAccGUID", "DefChargAccGUID", "DefEndorseAccGUID", "DefDisAccGUID",
        "ExchangeRatesAccGUID"
    ];

    /// <summary>كل موضع يُعدّ استعمالاً للحساب. المصدر: prcCheckDB_ac_UseFlag والـ triggers التي تنتهي بـ useFlag.</summary>
    private static readonly (string Table, string[] Columns)[] AccountUses =
    [
        ("as000", ["AccGUID", "DepAccGUID", "AccuDepAccGUID"]), ("bt000", [.. BillTypeAccounts.Take(7)]), ("bu000", ["CustAccGUID", "MatAccGUID"]), ("ch000", ["AccountGUID", "Account2GUID"]),
        ("ci000", ["SonGUID"]), ("cu000", ["AccountGUID"]), ("di000", ["AccountGUID"]), ("en000", ["AccountGUID", "ContraAccGUID"]), ("et000", ["DefAccGUID"]),
        ("ma000", ["MatAccGUID", "CashAccGUID", "DiscAccGUID", "ExtraAccGUID", "VATAccGUID", "CostAccGUID", "StoreAccGUID"]),
        ("mn000", ["InAccountGUID", "OutAccountGUID", "InTempAccGUID", "OutTempAccGUID"]), ("nt000", ["DefPayAccGUID", "DefRecAccGUID", "DefColAccGUID"]), ("py000", ["AccountGUID"]),
        ("st000", ["AccountGUID"])
    ];

    private static readonly string Usage = "WITH u AS (SELECT a.g, COUNT(*) AS n FROM ("
        + string.Join(" UNION ALL ", AccountUses.SelectMany(t => t.Columns.Select(c => $"SELECT [{c}] AS g FROM [{t.Table}] WHERE [{c}] <> 0x0"))) + ") a GROUP BY a.g)";

    private const string ChildCount = """
        ((SELECT COUNT(*) FROM ac000 c WHERE c.[ParentGUID] = x.[GUID]) + (SELECT COUNT(*) FROM ac000 c WHERE c.[FinalGUID] = x.[GUID])
            + (SELECT COUNT(*) FROM ci000 c WHERE c.[ParentGUID] = x.[GUID]))
        """;

    /// <summary>كمية القلم بوحدته، كما في BillItem.QuantityInUnit.</summary>
    private const string QuantityInUnit = """
        CASE WHEN i.[Qty] = 0 THEN 0
            WHEN i.[Unity] = 2 THEN CASE WHEN m.[Unit2FactFlag] <> 0 THEN CASE i.[Qty2] WHEN 0 THEN 1 ELSE i.[Qty2] END ELSE i.[Qty] / CASE m.[Unit2Fact] WHEN 0 THEN 1 ELSE m.[Unit2Fact] END END
            WHEN i.[Unity] = 3 THEN CASE WHEN m.[Unit3FactFlag] <> 0 THEN CASE i.[Qty3] WHEN 0 THEN 1 ELSE i.[Qty3] END ELSE i.[Qty] / CASE m.[Unit3Fact] WHEN 0 THEN 1 ELSE m.[Unit3Fact] END END
            ELSE i.[Qty] END
        """;

    /// <summary>مجاميع أقلام كل فاتورة وحسوماتها، تُحسب مرة واحدة لكل الفواتير.</summary>
    private const string BillSums = $"""
        LEFT JOIN (SELECT i.[ParentGUID], SUM(i.[Price] * {QuantityInUnit}) AS Total, SUM(i.[Discount]) AS Discount, SUM(i.[BonusDisc]) AS BonusDisc, SUM(i.[Extra]) AS Extra,
                SUM(i.[VAT]) AS VAT FROM bi000 i LEFT JOIN mt000 m ON m.[GUID] = i.[MatGUID] GROUP BY i.[ParentGUID]) si ON si.[ParentGUID] = x.[GUID]
            LEFT JOIN (SELECT [ParentGUID], SUM([Discount]) AS Discount, SUM([Extra]) AS Extra FROM di000 GROUP BY [ParentGUID]) sd ON sd.[ParentGUID] = x.[GUID]
        """;
    private const string ItemsTotal = "ISNULL(si.[Total], 0)";
    private static readonly string Discounts = $"({ItemSum("Discount")} + {ItemSum("BonusDisc")} + {AdjustmentSum("Discount")})";
    private static readonly string Extras = $"({ItemSum("Extra")} + {AdjustmentSum("Extra")})";
    private static readonly string WrongTotals = $"""
        (ABS(x.[Total] - {ItemsTotal}) > {BillTolerance} OR ABS(x.[TotalDisc] - {Discounts}) > {BillTolerance} OR ABS(x.[TotalExtra] - {Extras}) > {BillTolerance}
            OR ABS(x.[ItemsDisc] - {ItemSum("Discount")}) > {BillTolerance} OR ABS(x.[BonusDisc] - {ItemSum("BonusDisc")}) > {BillTolerance}
            OR ABS(x.[ItemsExtra] - {ItemSum("Extra")}) > {BillTolerance} OR ABS(x.[VAT] - {ItemSum("VAT")}) > {BillTolerance})
        """;

    /// <summary>أنواع قيود الأوراق المالية: ما في القاعدة وما أضافه المأمون.</summary>
    private static readonly string ChequeSources = string.Join(", ", Enum.GetValues<JournalEntrySourceType>()
        .Where(t => t.ToString().StartsWith(nameof(JournalEntrySourceType.Cheque), StringComparison.Ordinal)).Select(t => (int)t).Concat([8, 10, 11]).Distinct().Order());

    /// <summary>من BillSums.</summary>
    private static string ItemSum(string column) => $"ISNULL(si.[{column}], 0)";
    private static string AdjustmentSum(string column) => $"ISNULL(sd.[{column}], 0)";
    private static string LineSum(string column) => $"ISNULL((SELECT SUM(n.[{column}]) FROM en000 n WHERE n.[ParentGUID] = x.[GUID]), 0)";

    private static string NotIn(string table, string value) => $"NOT EXISTS (SELECT 1 FROM [{table}] f WHERE f.[GUID] = {value})";

    /// <summary>عمود يشير إلى بطاقة غير موجودة. الفارغ مقبول.</summary>
    private static string Missing(string column, string table) => $"(x.[{column}] <> 0x0 AND {NotIn(table, $"x.[{column}]")})";

    /// <summary>حساب لا يصلح لنمط: غير موجود، أو له فروع.</summary>
    private static string BadAccount(string column) => $"({Missing(column, "ac000")} OR EXISTS (SELECT 1 FROM ac000 c WHERE x.[{column}] <> 0x0 AND c.[ParentGUID] = x.[{column}]))";

    private static string Clear(string table, IEnumerable<(string Column, string Bad)> columns) =>
        string.Join(";\n", columns.Select(c => $"UPDATE x SET [{c.Column}] = 0x0 FROM [{table}] x WHERE {c.Bad}"));

    private static string Any(IEnumerable<string> conditions) => string.Join(" OR ", conditions);

    private static string ItemsHave(string condition) => $"EXISTS (SELECT 1 FROM bi000 i LEFT JOIN mt000 m ON m.[GUID] = i.[MatGUID] WHERE i.[ParentGUID] = x.[GUID] AND ({condition}))";

    private static string LinesHave(string condition) => $"EXISTS (SELECT 1 FROM en000 n WHERE n.[ParentGUID] = x.[GUID] AND ({condition}))";

    private static string CardCurrency => $"({NotIn("my000", "x.[CurrencyGUID]")} OR (x.[CurrencyGUID] = {Base} AND x.[CurrencyVal] <> 1))";

    private static string FixCardCurrency(string table) => $"UPDATE x SET [CurrencyGUID] = {Base}, [CurrencyVal] = 1 FROM [{table}] x WHERE {CardCurrency}";

    /// <summary>ما في البطاقة أو السطر من عملة مفقودة أو سعر صفر، أو سعر للعملة الأساسية ليس 1.</summary>
    private static string BadMoney(string row) => $"{NotIn("my000", $"{row}.[CurrencyGUID]")} OR {row}.[CurrencyVal] = 0 OR ({row}.[CurrencyGUID] = {Base} AND {row}.[CurrencyVal] <> 1)";

    /// <summary>المبالغ مخزّنة بالعملة الأساسية، فلا تتغير.</summary>
    private static string FixMoney(string table) => $"""
        UPDATE x SET [CurrencyGUID] = {Base}, [CurrencyVal] = 1 FROM [{table}] x WHERE {NotIn("my000", "x.[CurrencyGUID]")};
        UPDATE x SET [CurrencyVal] = 1 FROM [{table}] x WHERE x.[CurrencyVal] = 0 OR (x.[CurrencyGUID] = {Base} AND x.[CurrencyVal] <> 1)
        """;

    private static string EntryDocument(string table) => $"EXISTS (SELECT 1 FROM er000 r JOIN [{table}] s ON s.[GUID] = r.[ParentGUID] WHERE r.[EntryGUID] = x.[GUID])";

    private static string SetEntryType(string table) => $"""
        UPDATE x SET [TypeGUID] = s.[TypeGUID] FROM ce000 x JOIN er000 r ON r.[EntryGUID] = x.[GUID] JOIN [{table}] s ON s.[GUID] = r.[ParentGUID] WHERE x.[TypeGUID] = 0x0
        """;

    private static string MissingSource(string types, string table, string column = "GUID") =>
        $"(r.[ParentType] IN ({types}) AND NOT EXISTS (SELECT 1 FROM [{table}] s WHERE s.[{column}] = r.[ParentGUID]))";

    private const string BranchBit = "POWER(CAST(2 AS bigint), CAST(b.[Number] AS int) - 1)";
    private const string HiddenAccount = $"b.[Number] BETWEEN 1 AND 63 AND a.[branchMask] & {BranchBit} = 0";

    private static string OtherBill(string line, string parent) => $"""
        EXISTS (SELECT 1 FROM en000 n JOIN er000 r ON r.[EntryGUID] = n.[ParentGUID] JOIN bu000 b ON b.[GUID] = r.[ParentGUID] WHERE n.[GUID] = x.[{line}] AND b.[GUID] <> x.[{parent}])
        """;

    private static string FixOtherBill(string line, string parent) => $"""
        UPDATE x SET [{parent}] = b.[GUID] FROM bp000 x JOIN en000 n ON n.[GUID] = x.[{line}] JOIN er000 r ON r.[EntryGUID] = n.[ParentGUID] JOIN bu000 b ON b.[GUID] = r.[ParentGUID]
        WHERE x.[{parent}] <> 0x0 AND x.[{parent}] <> b.[GUID]
        """;

    public static readonly IReadOnlyList<DataCheckRule> All =
    [
        // ── الحسابات ومراكز الكلفة ───────────────────────────────────────────
        new(DataCheck.AccountTree, Subject.Account, "", ChangesBalances: true) { Tree = "ac000" },
        new(DataCheck.AccountParentType, Subject.Account,
            "EXISTS (SELECT 1 FROM ac000 p WHERE p.[GUID] = x.[ParentGUID] AND ((x.[Type] = 1 AND p.[Type] = 2) OR (x.[Type] = 2 AND p.[Type] = 1)))"),
        new(DataCheck.AccountType, Subject.Account, "x.[Type] NOT IN (1, 2, 4, 8)"),
        new(DataCheck.AccountFinal, Subject.Account, Missing("FinalGUID", "ac000"), Clear("ac000", [("FinalGUID", Missing("FinalGUID", "ac000"))])),
        Orphans(DataCheck.AccountItems, "ci000", $"{NotIn("ac000", "x.[ParentGUID]")} OR {NotIn("ac000", "x.[SonGUID]")}"),
        new(DataCheck.AccountChildren, Subject.Account, $"x.[NSons] <> {ChildCount}", $"UPDATE x SET [NSons] = {ChildCount} FROM ac000 x WHERE x.[NSons] <> {ChildCount}",
            Stored: "x.[NSons]", Expected: ChildCount),
        new(DataCheck.AccountCurrency, Subject.Account, CardCurrency, FixCardCurrency("ac000")),
        // ما يظهر فيه الفرع يظهر فيه أبوه، مستوى بعد مستوى
        new(DataCheck.AccountBranches, Subject.Account, "EXISTS (SELECT 1 FROM ac000 p WHERE p.[GUID] = x.[ParentGUID] AND x.[branchMask] & ~p.[branchMask] <> 0)", """
            WHILE EXISTS (SELECT 1 FROM ac000 p JOIN ac000 c ON c.[ParentGUID] = p.[GUID] WHERE c.[branchMask] & ~p.[branchMask] <> 0)
                UPDATE p SET [branchMask] = p.[branchMask] | c.[branchMask] FROM ac000 p JOIN ac000 c ON c.[ParentGUID] = p.[GUID] WHERE c.[branchMask] & ~p.[branchMask] <> 0
            """),
        // عدّاد يحتاجه البرنامج الأصلي وحده. الحذف هنا يفحص الاستعمال الفعلي، فالعدّاد يتأخر عنه دائماً
        new(DataCheck.AccountUsage, Subject.Account, "x.[UseFlag] <> ISNULL(u.n, 0)",
            $"{Usage} UPDATE x SET [UseFlag] = ISNULL(u.n, 0) FROM ac000 x LEFT JOIN u ON u.g = x.[GUID] WHERE x.[UseFlag] <> ISNULL(u.n, 0)",
            With: Usage, Join: "LEFT JOIN u ON u.g = x.[GUID]", Stored: "x.[UseFlag]", Expected: "ISNULL(u.n, 0)"),
        new(DataCheck.CostCenterTree, Subject.CostCenter, "", ChangesBalances: true) { Tree = "co000" },
        Orphans(DataCheck.CostCenterItems, "CostItem000", $"{NotIn("co000", "x.[ParentGUID]")} OR {NotIn("co000", "x.[SonGUID]")}"),

        // ── المواد والمستودعات والعملات ──────────────────────────────────────
        new(DataCheck.MaterialGroupTree, Subject.Group, "") { Tree = "gr000" },
        new(DataCheck.MaterialUnits, Subject.Material, """
            (x.[Unity] = '' AND (x.[Unit2] <> '' OR x.[Unit3] <> '')) OR (x.[Unit2] = '' AND x.[Unit3] <> '')
            OR (x.[Unit2] <> '' AND x.[Unit2FactFlag] = 0 AND x.[Unit2Fact] = 0) OR (x.[Unit3] <> '' AND x.[Unit3FactFlag] = 0 AND x.[Unit3Fact] = 0)
            OR (x.[Unit2] = '' AND x.[Unit2Fact] <> 0) OR (x.[Unit3] = '' AND x.[Unit3Fact] <> 0)
            OR (x.[DefUnit] = 2 AND x.[Unit2] = '') OR (x.[DefUnit] = 3 AND x.[Unit3] = '') OR x.[DefUnit] NOT IN (1, 2, 3)
            OR (x.[Unity] <> '' AND x.[Unity] IN (x.[Unit2], x.[Unit3])) OR (x.[Unit2] <> '' AND x.[Unit2] = x.[Unit3])
            """, "UPDATE mt000 SET [DefUnit] = 1 WHERE [DefUnit] NOT IN (1, 2, 3)"),
        new(DataCheck.MaterialSerials, Subject.Material, "x.[SNFlag] = 0 AND (x.[ForceInSN] <> 0 OR x.[ForceOutSN] <> 0)", """
            UPDATE mt000 SET [SNFlag] = CASE [Type] WHEN 2 THEN 1 ELSE 0 END, [ForceInSN] = CASE [Type] WHEN 2 THEN 1 ELSE 0 END, [ForceOutSN] = CASE [Type] WHEN 2 THEN 1 ELSE 0 END
            WHERE [SNFlag] = 0 AND ([ForceInSN] <> 0 OR [ForceOutSN] <> 0)
            """),
        new(DataCheck.MaterialPriceType, Subject.Material, "x.[PriceType] NOT IN (15, 120, 121, 122, 128)", "UPDATE mt000 SET [PriceType] = 15 WHERE [PriceType] NOT IN (15, 120, 121, 122, 128)"),
        new(DataCheck.MaterialCurrency, Subject.Material, CardCurrency, FixCardCurrency("mt000")),
        new(DataCheck.MaterialCodes, Subject.Material, "EXISTS (SELECT 1 FROM mt000 o WHERE o.[Code] = x.[Code] AND o.[GUID] <> x.[GUID])"),
        new(DataCheck.StoreTree, Subject.Store, "") { Tree = "st000" },
        new(DataCheck.BaseCurrency, Subject.Currency, "(SELECT COUNT(*) FROM my000 WHERE [CurrencyVal] = 1) <> 1 AND (x.[CurrencyVal] = 1 OR x.[Number] = 1)"),

        // ── الأنماط ──────────────────────────────────────────────────────────
        new(DataCheck.BillTypeStore, Subject.BillType, Missing("DefStoreGUID", "st000"), Clear("bt000", [("DefStoreGUID", Missing("DefStoreGUID", "st000"))])),
        new(DataCheck.BillTypeAccounts, Subject.BillType, Any(BillTypeAccounts.Select(BadAccount)), Clear("bt000", BillTypeAccounts.Select(c => (c, BadAccount(c))))),
        new(DataCheck.VoucherTypeAccount, Subject.VoucherType, $"{NotIn("ac000", "x.[DefAccGUID]")} AND (x.[FldDebit] = 0 OR x.[FldCredit] = 0)"),
        new(DataCheck.ChequeTypeAccounts, Subject.ChequeType,
            Any(ChequeTypeAccounts.Select(c => Missing(c, "ac000")).Concat([Missing("CostGUID", "co000"), Missing("DefaultCostcenter", "co000")])),
            Clear("nt000", ChequeTypeAccounts.Select(c => (c, Missing(c, "ac000"))).Concat([("CostGUID", Missing("CostGUID", "co000")), ("DefaultCostcenter", Missing("DefaultCostcenter", "co000"))]))),

        // ── الفواتير ─────────────────────────────────────────────────────────
        new(DataCheck.BillCustomer, Subject.Bill, Missing("CustGUID", "cu000"), Clear("bu000", [("CustGUID", Missing("CustGUID", "cu000"))])),
        // حساب بطاقة الزبون إذا كان موجوداً، والأصل يفرغه دائماً
        new(DataCheck.BillCustomerAccount, Subject.Bill, Missing("CustAccGUID", "ac000"), $"""
            UPDATE x SET [CustAccGUID] = ISNULL((SELECT c.[AccountGUID] FROM cu000 c JOIN ac000 a ON a.[GUID] = c.[AccountGUID] WHERE c.[GUID] = x.[CustGUID]), 0x0)
            FROM bu000 x WHERE {Missing("CustAccGUID", "ac000")}
            """),
        new(DataCheck.BillStore, Subject.Bill, Missing("StoreGUID", "st000"), $"""
            UPDATE x SET [StoreGUID] = ISNULL((SELECT s.[GUID] FROM bt000 b JOIN st000 s ON s.[GUID] = b.[DefStoreGUID] WHERE b.[GUID] = x.[TypeGUID]), (SELECT TOP 1 [GUID] FROM st000 ORDER BY [Number]))
            FROM bu000 x WHERE {Missing("StoreGUID", "st000")} AND EXISTS (SELECT 1 FROM st000)
            """),
        // الأصل يشترط مستودعاً في كل قلم، ولو كان مستودع الفاتورة
        new(DataCheck.BillItemStore, Subject.Bill, $"EXISTS (SELECT 1 FROM st000 s WHERE s.[GUID] = x.[StoreGUID]) AND {ItemsHave(NotIn("st000", "i.[StoreGUID]"))}", $"""
            UPDATE i SET [StoreGUID] = x.[StoreGUID] FROM bi000 i JOIN bu000 x ON x.[GUID] = i.[ParentGUID] JOIN st000 s ON s.[GUID] = x.[StoreGUID] WHERE {NotIn("st000", "i.[StoreGUID]")}
            """),
        new(DataCheck.BillItemMaterial, Subject.Bill, ItemsHave("m.[GUID] IS NULL")),
        // الأصل يجعل الكمية 1، وهي كمية مخترعة
        new(DataCheck.BillItemQuantity, Subject.Bill, ItemsHave("i.[Qty] < 0 OR i.[Qty] > 1E16")),
        new(DataCheck.BillItemUnits, Subject.Bill, ItemsHave("""
            (i.[Unity] = 2 AND (m.[Unit2] = '' OR (m.[Unit2FactFlag] <> 0 AND i.[Qty2] = 0 AND i.[Qty] <> 0)))
            OR (i.[Unity] = 3 AND (m.[Unit3] = '' OR (m.[Unit3FactFlag] <> 0 AND i.[Qty3] = 0 AND i.[Qty] <> 0)))
            """)),
        new(DataCheck.BillCurrency, Subject.Bill, $"{BadMoney("x")} OR {ItemsHave($"{NotIn("my000", "i.[CurrencyGUID]")} OR i.[CurrencyVal] = 0")}", $"""
            {FixMoney("bu000")};
            UPDATE i SET [CurrencyGUID] = x.[CurrencyGUID], [CurrencyVal] = x.[CurrencyVal] FROM bi000 i JOIN bu000 x ON x.[GUID] = i.[ParentGUID]
            WHERE {NotIn("my000", "i.[CurrencyGUID]")} OR i.[CurrencyVal] = 0
            """),
        new(DataCheck.BillTotals, Subject.Bill, WrongTotals, $"""
            UPDATE x SET [Total] = {ItemsTotal}, [TotalDisc] = {Discounts}, [TotalExtra] = {Extras}, [ItemsDisc] = {ItemSum("Discount")}, [BonusDisc] = {ItemSum("BonusDisc")},
                [ItemsExtra] = {ItemSum("Extra")}, [VAT] = {ItemSum("VAT")}
            FROM bu000 x {BillSums} WHERE {WrongTotals}
            """, Join: BillSums, Stored: "x.[Total] - x.[TotalDisc] + x.[TotalExtra] + x.[VAT]", Expected: $"{ItemsTotal} - {Discounts} + {Extras} + {ItemSum("VAT")}"),
        new(DataCheck.BillWithoutEntry, Subject.Bill, """
            x.[IsPosted] <> 0 AND x.[Total] <> 0 AND t.[bAutoEntry] <> 0 AND t.[bNoEntry] = 0 AND t.[Type] NOT IN (5, 6)
            AND NOT EXISTS (SELECT 1 FROM er000 r JOIN ce000 c ON c.[GUID] = r.[EntryGUID] WHERE r.[ParentGUID] = x.[GUID])
            """),
        new(DataCheck.BillWithoutItems, Subject.Bill, "x.[IsPosted] <> 0 AND NOT EXISTS (SELECT 1 FROM bi000 i WHERE i.[ParentGUID] = x.[GUID])",
            "UPDATE x SET [IsPosted] = 0 FROM bu000 x WHERE x.[IsPosted] <> 0 AND NOT EXISTS (SELECT 1 FROM bi000 i WHERE i.[ParentGUID] = x.[GUID])"),
        new(DataCheck.OrphanBillItems, Subject.Row, NotIn("bu000", "x.[ParentGUID]"),
            $"DELETE x FROM bi000 x WHERE {NotIn("bu000", "x.[ParentGUID]")}; DELETE x FROM di000 x WHERE {NotIn("bu000", "x.[ParentGUID]")}",
            From: "(SELECT [GUID], [ParentGUID] FROM bi000 UNION ALL SELECT [GUID], [ParentGUID] FROM di000)"),
        // حذف المناقلة من شاشتها يفك ترحيل الباقية، والأصل يحذفها من الجدول فتبقى كمياتها
        new(DataCheck.TransferBills, Subject.Transfer, $"{NotIn("bu000", "x.[OutBillGUID]")} OR {NotIn("bu000", "x.[InBillGUID]")}"),
        new(DataCheck.BillPayments, Subject.Row, $"""
            (x.[ParentDebitGUID] <> 0x0 AND ({NotIn("bu000", "x.[ParentDebitGUID]")} OR {OtherBill("DebtGUID", "ParentDebitGUID")}))
            OR (x.[ParentPayGUID] <> 0x0 AND ({NotIn("bu000", "x.[ParentPayGUID]")} OR {OtherBill("PayGUID", "ParentPayGUID")}))
            """, $"""
            {FixOtherBill("DebtGUID", "ParentDebitGUID")};
            {FixOtherBill("PayGUID", "ParentPayGUID")};
            DELETE x FROM bp000 x WHERE {Missing("ParentDebitGUID", "bu000")} OR {Missing("ParentPayGUID", "bu000")}
            """, From: "bp000"),

        // ── القيود ───────────────────────────────────────────────────────────
        new(DataCheck.EntryType, Subject.Entry, $"x.[TypeGUID] = 0x0 AND ({EntryDocument("bu000")} OR {EntryDocument("ch000")} OR {EntryDocument("py000")})",
            $"{SetEntryType("bu000")};\n{SetEntryType("ch000")};\n{SetEntryType("py000")}"),
        new(DataCheck.EntryCurrency, Subject.Entry, $"{BadMoney("x")} OR {LinesHave(BadMoney("n"))}", $"{FixMoney("ce000")};\n{FixMoney("en000")}"),
        new(DataCheck.EntryForeignRate, Subject.Entry, LinesHave($"n.[CurrencyVal] = 1 AND n.[CurrencyGUID] <> {Base}")),
        new(DataCheck.EntryTotals, Subject.Entry, $"ABS(x.[Debit] - {LineSum("Debit")}) > {EntryTolerance} OR ABS(x.[Credit] - {LineSum("Credit")}) > {EntryTolerance}", $"""
            UPDATE x SET [Debit] = {LineSum("Debit")}, [Credit] = {LineSum("Credit")} FROM ce000 x
            WHERE ABS(x.[Debit] - {LineSum("Debit")}) > {EntryTolerance} OR ABS(x.[Credit] - {LineSum("Credit")}) > {EntryTolerance}
            """, Stored: "x.[Debit]", Expected: LineSum("Debit")),
        new(DataCheck.EntryUnbalanced, Subject.Entry, $"ABS({LineSum("Debit")} - {LineSum("Credit")}) > {EntryTolerance}", Stored: LineSum("Debit"), Expected: LineSum("Credit")),
        new(DataCheck.EntryAccount, Subject.Entry, LinesHave(NotIn("ac000", "n.[AccountGUID]")), ChangesBalances: true),
        new(DataCheck.EntryParentAccount, Subject.Entry,
            LinesHave("EXISTS (SELECT 1 FROM ac000 a WHERE a.[GUID] = n.[AccountGUID] AND (a.[Type] <> 1 OR EXISTS (SELECT 1 FROM ac000 c WHERE c.[ParentGUID] = a.[GUID])))")),
        new(DataCheck.EntryContraAccount, Subject.Entry, LinesHave($"n.[ContraAccGUID] <> 0x0 AND {NotIn("ac000", "n.[ContraAccGUID]")}"),
            Clear("en000", [("ContraAccGUID", Missing("ContraAccGUID", "ac000"))])),
        new(DataCheck.EntryCostCenter, Subject.Entry, LinesHave($"n.[CostGUID] <> 0x0 AND {NotIn("co000", "n.[CostGUID]")}"), ChangesBalances: true),
        new(DataCheck.EntryWithoutLines, Subject.Entry, "NOT EXISTS (SELECT 1 FROM en000 n WHERE n.[ParentGUID] = x.[GUID])", """
            DELETE r FROM er000 r JOIN ce000 x ON x.[GUID] = r.[EntryGUID] WHERE NOT EXISTS (SELECT 1 FROM en000 n WHERE n.[ParentGUID] = x.[GUID]);
            DELETE x FROM ce000 x WHERE NOT EXISTS (SELECT 1 FROM en000 n WHERE n.[ParentGUID] = x.[GUID])
            """),
        Orphans(DataCheck.OrphanEntryLines, "en000", NotIn("ce000", "x.[ParentGUID]")),
        new(DataCheck.EntryRepeatedSource, Subject.Entry, "(SELECT COUNT(*) FROM er000 r WHERE r.[EntryGUID] = x.[GUID]) > 1"),
        new(DataCheck.DocumentRepeatedEntry, Subject.Entry, """
            EXISTS (SELECT 1 FROM er000 r JOIN er000 o ON o.[ParentGUID] = r.[ParentGUID] AND o.[ParentType] = r.[ParentType] AND o.[EntryGUID] <> r.[EntryGUID]
                WHERE r.[EntryGUID] = x.[GUID] AND r.[ParentType] IN (2, 4, 5))
            """),
        new(DataCheck.EntryMissingSource, Subject.Entry, $"""
            EXISTS (SELECT 1 FROM er000 r WHERE r.[EntryGUID] = x.[GUID] AND ({MissingSource("2, 3", "bu000")} OR {MissingSource("4", "py000")} OR {MissingSource(ChequeSources, "ch000")}
                OR {MissingSource("200, 201", "ppr000")} OR {MissingSource("202, 301, 302, 304", "hosPFile000")} OR {MissingSource("303", "hosStay000")}
                OR {MissingSource("300", "hosGeneralTest000")} OR {MissingSource("100", "ax000")} OR {MissingSource("101", "dp000", "EntryGUID")}
                OR {MissingSource("500, 501, 502", "TrnTransferVoucher000")} OR {MissingSource("510", "TrnStatement000")}))
            """),
        Orphans(DataCheck.OrphanEntrySources, "er000", NotIn("ce000", "x.[EntryGUID]")),
        new(DataCheck.EntryBranches, Subject.Entry,
            $"EXISTS (SELECT 1 FROM en000 n JOIN ac000 a ON a.[GUID] = n.[AccountGUID] JOIN br000 b ON b.[GUID] = x.[Branch] WHERE n.[ParentGUID] = x.[GUID] AND {HiddenAccount})", $"""
            WHILE EXISTS (SELECT 1 FROM ce000 x JOIN en000 n ON n.[ParentGUID] = x.[GUID] JOIN ac000 a ON a.[GUID] = n.[AccountGUID] JOIN br000 b ON b.[GUID] = x.[Branch] WHERE {HiddenAccount})
                UPDATE a SET [branchMask] = a.[branchMask] | {BranchBit}
                FROM ac000 a JOIN en000 n ON n.[AccountGUID] = a.[GUID] JOIN ce000 x ON x.[GUID] = n.[ParentGUID] JOIN br000 b ON b.[GUID] = x.[Branch] WHERE {HiddenAccount}
            """),

        // ── الباقي ───────────────────────────────────────────────────────────
        new(DataCheck.ChequeAccount, Subject.Cheque, NotIn("ac000", "x.[AccountGUID]")),
        new(DataCheck.EmptyValues, Subject.Row, "")
    ];

    private static DataCheckRule Orphans(DataCheck check, string table, string where) => new(check, Subject.Row, where, $"DELETE x FROM [{table}] x WHERE {where}", From: $"[{table}]");

    /// <summary>جدول السجل وأعمدة اسمه.</summary>
    public static (string From, string Code, string Name, string LatinName, string Number) SourceOf(DataCheckRule rule) => rule.Subject switch
    {
        Subject.Account => Card("ac000"),
        Subject.CostCenter => Card("co000"),
        Subject.Group => Card("gr000"),
        Subject.Material => Card("mt000"),
        Subject.Store => Card("st000"),
        Subject.Currency => Card("my000"),
        Subject.BillType => ("bt000 x", "''", "x.[Name]", "x.[LatinName]", "NULL"),
        Subject.VoucherType => ("et000 x", "''", "x.[Name]", "x.[LatinName]", "NULL"),
        Subject.ChequeType => ("nt000 x", "''", "x.[Name]", "x.[LatinName]", "NULL"),
        Subject.Bill => ("bu000 x LEFT JOIN bt000 t ON t.[GUID] = x.[TypeGUID]", "''", "t.[Name]", "t.[LatinName]", "x.[Number]"),
        Subject.Cheque => ("ch000 x LEFT JOIN nt000 t ON t.[GUID] = x.[TypeGUID]", "''", "t.[Name]", "t.[LatinName]", "x.[Number]"),
        Subject.Entry => ("ce000 x", "''", "NULL", "NULL", "x.[Number]"),
        Subject.Transfer => ("ts000 x LEFT JOIN bu000 b ON b.[GUID] IN (x.[OutBillGUID], x.[InBillGUID]) LEFT JOIN bt000 t ON t.[GUID] = b.[TypeGUID]", "''", "t.[Name]", "t.[LatinName]", "b.[Number]"),
        _ => ($"{rule.From} x", "''", "NULL", "NULL", "NULL")
    };

    private static (string, string, string, string, string) Card(string table) => ($"[{table}] x", "x.[Code]", "x.[Name]", "x.[LatinName]", "NULL");
}
