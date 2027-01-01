using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>خيارات البرنامج: للملف كله، أو لمستخدم، أو لجهاز.</summary>
[ApiController, Screen]
[Route("api/options")]
public sealed class OptionsController(IOptionService service) : ControllerBase
{
    /// <summary>خيارات الملف التي تغيّر عمل البرنامج.</summary>
    [HttpGet("settings")]
    public Task<FileSettingsResponse> GetSettings(CancellationToken ct) =>
        service.GetSettingsAsync(ct);

    /// <summary>تعديل خيارات الملف. الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("settings"), Screen(PermissionSubject.Settings, PermissionOperation.Modify)]
    public Task UpdateSettings(FileSettingsRequest request, CancellationToken ct) =>
        service.UpdateSettingsAsync(request, ct);

    /// <summary>كل الخيارات المخزّنة لصاحبها.</summary>
    [HttpGet]
    public Task<IReadOnlyList<OptionResponse>> GetList([FromQuery] OptionOwner owner, string? prefix, CancellationToken ct) =>
        service.GetListAsync(owner, prefix, ct);

    /// <summary>خيار واحد. إذا لم يكن للمستخدم أو الجهاز قيمة خاصة يعطي قيمة الملف.</summary>
    [HttpGet("{name}")]
    public Task<OptionResponse> Get([FromQuery] OptionOwner owner, string name, CancellationToken ct) =>
        service.GetAsync(owner, name, ct);

    /// <summary>إضافة خيارات أو تعديلها. خيارات الملف التي في settings تُعدّل من هناك.</summary>
    [HttpPut]
    public Task Set([FromQuery] OptionOwner owner, IReadOnlyList<OptionRequest> options, CancellationToken ct) =>
        service.SetAsync(owner, options, ct);

    /// <summary>حذف خيار، أو كل الخيارات التي يبدأ اسمها بالنص المرسل. يعيد عددها.</summary>
    [HttpDelete("{name}")]
    public Task<int> Delete([FromQuery] OptionOwner owner, string name, bool isPrefix = false, CancellationToken ct = default) =>
        service.DeleteAsync(owner, name, isPrefix, ct);
}
