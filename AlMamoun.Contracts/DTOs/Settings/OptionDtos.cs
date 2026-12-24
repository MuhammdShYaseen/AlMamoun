using System.ComponentModel.DataAnnotations;

namespace AlMamoun.Contracts.DTOs.Settings;

/// <summary>صاحب الخيارات المطلوبة.</summary>
public sealed record OptionOwner
{
    public OptionArea Area { get; init; }
    public OptionScope Scope { get; init; }
    /// <summary>مطلوب عندما يكون Scope هو User.</summary>
    public Guid? UserId { get; init; }
    /// <summary>اسم الجهاز. مطلوب عندما يكون Scope هو Computer.</summary>
    public string? Computer { get; init; }
}

public sealed record OptionRequest([Required] string Name, [Required(AllowEmptyStrings = true)] string Value);

/// <param name="Value">null إذا كان الخيار كلمة مرور، لأنها لا تُعرض.</param>
/// <param name="ChangedAt">آخر تعديل. غير مسجّل في خيارات نقاط البيع.</param>
public sealed record OptionResponse(string Name, string? Value, DateTime? ChangedAt);
