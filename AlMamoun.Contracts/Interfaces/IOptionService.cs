using AlMamoun.Contracts.DTOs.Settings;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>خيارات البرنامج: للملف كله، أو لمستخدم، أو لجهاز.</summary>
public interface IOptionService
{
    /// <summary>خيارات الملف التي تغيّر عمل البرنامج.</summary>
    Task<FileSettingsResponse> GetSettingsAsync(CancellationToken ct = default);

    /// <summary>تعديل خيارات الملف. الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateSettingsAsync(FileSettingsRequest request, CancellationToken ct = default);

    /// <summary>كل الخيارات المخزّنة لصاحبها.</summary>
    /// <param name="prefix">بداية اسم الخيار.</param>
    Task<IReadOnlyList<OptionResponse>> GetListAsync(OptionOwner owner, string? prefix = null, CancellationToken ct = default);

    /// <summary>خيار واحد. إذا لم يكن للمستخدم أو الجهاز قيمة خاصة يعطي قيمة الملف.</summary>
    Task<OptionResponse> GetAsync(OptionOwner owner, string name, CancellationToken ct = default);

    /// <summary>إضافة خيارات أو تعديلها. خيارات الملف التي في settings تُعدّل من هناك.</summary>
    Task SetAsync(OptionOwner owner, IReadOnlyList<OptionRequest> options, CancellationToken ct = default);

    /// <summary>حذف خيار، أو كل الخيارات التي يبدأ اسمها بالنص المرسل.</summary>
    /// <returns>عدد الخيارات المحذوفة.</returns>
    Task<int> DeleteAsync(OptionOwner owner, string name, bool isPrefix = false, CancellationToken ct = default);
}
