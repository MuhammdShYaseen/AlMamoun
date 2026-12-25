using AlMamoun.Kernel.Enums;

namespace AlMamoun.Infrastructure.CustomFields;

/// <summary>
/// أوامر إنشاء جداول قيم الحقول الإضافية، بالأسماء والأنواع نفسها التي ينشئها البرنامج الأصلي حتى يفتحها.
/// تستعملها خدمة الحقول وملف نقل البيانات.
/// </summary>
internal static class CustomFieldSql
{
    public const string Id = "Guid";
    public const string OwnerId = "Orginal_Guid";
    public const string OwnerTable = "Orginal_Table";

    public static string Quote(string name) => $"[{name.Replace("]", "]]")}]";

    public static string Text(string value) => $"N'{value.Replace("'", "''")}'";

    /// <summary>قيود جدول القيم. المصدر: trg_CFGroup000_Insert.</summary>
    public static string TableConstraints(string table) =>
        $"CONSTRAINT {Quote($"PK_{table}")} PRIMARY KEY CLUSTERED ({Quote(Id)})";

    public static string IdDefault(string table) => $"CONSTRAINT {Quote($"DF_{table}_Guid")} DEFAULT (newid())";

    // المصدر: trg_CFlds000_Insert
    public static string ColumnType(CustomFieldType type) => type switch
    {
        CustomFieldType.Integer or CustomFieldType.YesNo => "int",
        CustomFieldType.Decimal or CustomFieldType.Amount => "float",
        CustomFieldType.Date => "datetime",
        _ => "nvarchar(255)"
    };

    public static string TriggerName(string ownerTable) => $"trg_CF{ownerTable}_Delete";

    /// <summary>يحذف القيم مع صاحبها في البرنامج الأصلي. المصدر: trg_CFMapping_Insert. يجب أن يكون وحده في دفعته.</summary>
    public static string CreateTrigger(string table, string ownerTable) => $"""
        CREATE TRIGGER [dbo].{Quote(TriggerName(ownerTable))} ON [dbo].{Quote(ownerTable)} FOR DELETE
        AS
        SET NOCOUNT ON;
        DELETE v FROM [dbo].{Quote(table)} v JOIN deleted d ON d.[GUID] = v.{Quote(OwnerId)};
        """;
}
