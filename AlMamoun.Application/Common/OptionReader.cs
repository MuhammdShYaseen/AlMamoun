using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Common;

/// <summary>أسماء الخيارات كما هي مخزّنة في القاعدة.</summary>
internal static class OptionNames
{
    /// <summary>منع تكرار الباركود بين المواد</summary>
    public const string MaterialBarcodeIsUnique = "AmnCfg_MatUniqueBarcode";
    /// <summary>السماح بتكرار اسم المادة</summary>
    public const string MaterialNameCanRepeat = "AmnCfg_CanDuplicateMatName";
}

internal static class OptionReader
{
    /// <summary>هل الخيار مفعّل؟ الخيار غير الموجود غير مفعّل. المصدر: fnOption_GetInt.</summary>
    public static Task<bool> IsOnAsync(this IRepository<Option> options, string name, CancellationToken ct) =>
        options.Query().AnyAsync(o => o.Name == name && o.Value == "1", ct);
}
