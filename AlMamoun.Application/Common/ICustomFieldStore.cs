using AlMamoun.Domain.Settings.CustomFields;

namespace AlMamoun.Application.Common;

/// <summary>
/// جداول قيم الحقول الإضافية: جدول لكل مجموعة وعمود لكل حقل. تُنشأ أثناء التشغيل، فلا يعرفها نموذج EF.
/// تعمل كلها داخل الـ transaction المفتوحة. تنفذه طبقة الـ Infrastructure.
/// </summary>
public interface ICustomFieldStore
{
    // ── الجداول والأعمدة ─────────────────────────────────────────────────────

    Task CreateTableAsync(string table, CancellationToken ct);

    Task DropTableAsync(string table, CancellationToken ct);

    /// <param name="initial">قيمة الحقل في السجلات الموجودة.</param>
    Task AddColumnAsync(string table, CustomField field, object? initial, CancellationToken ct);

    Task DropColumnAsync(string table, CustomField field, CancellationToken ct);

    /// <summary>ينشئ في القاعدة trigger يحذف القيم مع صاحبها. يعمل في البرنامج الأصلي فقط، وهنا يبقى معطلاً كغيره.</summary>
    Task LinkAsync(string table, string ownerTable, CancellationToken ct);

    /// <summary>يحذف الـ trigger، وتبقى القيم.</summary>
    Task UnlinkAsync(string ownerTable, CancellationToken ct);

    /// <summary>يعدّل أعمدة الحقول الإضافية في تصاميم طباعة الفاتورة بعد تغيّر ترتيبها.</summary>
    /// <param name="moves">من الترتيب القديم إلى الجديد. null تعني أن الحقل لم يعد في الفاتورة.</param>
    Task MoveBillColumnsAsync(IReadOnlyDictionary<int, int?> moves, CancellationToken ct);

    /// <summary>رقم كل عمود في الشروط المحفوظة.</summary>
    Task<IReadOnlyDictionary<string, int>> GetConditionNumbersAsync(string table, CancellationToken ct);

    // ── القيم ────────────────────────────────────────────────────────────────

    /// <summary>قيم سجل واحد باسم العمود، أو قاموس فارغ إذا لم تُحفظ له قيم.</summary>
    Task<IReadOnlyDictionary<string, object?>> GetAsync(string table, Guid ownerId, CancellationToken ct);

    /// <summary>يحفظ الأعمدة المرسلة فقط، ويضيف سجل القيم إذا لم يكن موجوداً.</summary>
    Task SaveAsync(string table, string ownerTable, Guid ownerId, IReadOnlyDictionary<string, object?> values, CancellationToken ct);

    Task DeleteAsync(string table, Guid ownerId, CancellationToken ct);

    /// <summary>هل في الحقل أي قيمة غير فارغة؟</summary>
    Task<bool> HasValuesAsync(string table, CustomField field, CancellationToken ct);

    /// <summary>هل القيمة مستعملة في سجل آخر من الجدول نفسه، كمادة أخرى؟</summary>
    Task<bool> IsValueUsedAsync(string table, string ownerTable, CustomField field, object value, Guid exceptOwnerId, CancellationToken ct);

    Task<bool> HasRepeatedValuesAsync(string table, CustomField field, CancellationToken ct);

    /// <summary>معرّفات السجلات التي يحقق حقلها المقارنة، كاستعلام يدخل ضمن استعلام آخر.</summary>
    IQueryable<Guid> FindOwners(string table, CustomField field, ConditionOperator @operator, string value);
}
