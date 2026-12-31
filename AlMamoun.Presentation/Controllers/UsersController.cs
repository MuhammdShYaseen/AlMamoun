using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>المستخدمون. للمدير وحده.</summary>
[ApiController, AdminOnly]
[Route("api/users")]
public sealed class UsersController(IUserService service) : ControllerBase
{
    /// <summary>كل المستخدمين، أو من لهم دور، أو من لا كلمة مرور لهم بعد.</summary>
    [HttpGet]
    public Task<IReadOnlyList<UserResponse>> GetAll([FromQuery] UserFilter filter, CancellationToken ct) => service.GetAllAsync(filter, ct);

    /// <summary>بطاقة مستخدم واحد.</summary>
    [HttpGet("{id:guid}")]
    public Task<UserDetails> Get(Guid id, CancellationToken ct) => service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد. عيّن بعدها كلمة المرور.</summary>
    [HttpPost]
    public Task<Guid> Create(UserRequest request, CancellationToken ct) => service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, UserRequest request, CancellationToken ct) => service.UpdateAsync(id, request, ct);

    /// <summary>كلمة مرور أولى، أو بديلة عن المنسية. تنتهي جلسات المستخدم.</summary>
    [HttpPut("{id:guid}/password")]
    public Task SetPassword(Guid id, SetPasswordRequest request, CancellationToken ct) => service.SetPasswordAsync(id, request, ct);

    /// <summary>إيقاف: لا يدخل، وتنتهي جلساته فوراً.</summary>
    [HttpPost("{id:guid}/stop")]
    public Task Stop(Guid id, CancellationToken ct) => service.StopAsync(id, ct);

    /// <summary>إعادة مستخدم موقوف، أو فتح مقفل بسبب المحاولات الخاطئة.</summary>
    [HttpPost("{id:guid}/resume")]
    public Task Resume(Guid id, CancellationToken ct) => service.ResumeAsync(id, ct);

    /// <summary>نسخ الصلاحيات والأدوار من مستخدم آخر، ومعها السقوف والحسابات المفضلة عند الطلب.</summary>
    [HttpPost("{id:guid}/copy")]
    public Task Copy(Guid id, CopyUserRequest request, CancellationToken ct) => service.CopyAsync(id, request, ct);

    /// <summary>حذف. يُرفض إذا كانت له عمليات مسجّلة باسمه: أوقفه بدلاً من ذلك.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) => service.DeleteAsync(id, ct);
}
