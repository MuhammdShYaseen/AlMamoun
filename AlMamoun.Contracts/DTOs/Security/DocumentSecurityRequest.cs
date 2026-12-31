using System.ComponentModel.DataAnnotations;

namespace AlMamoun.Contracts.DTOs.Security;

/// <summary>تغيير سرية مستندات نمط واحد في مدة.</summary>
public sealed record DocumentSecurityRequest
{
    public required Guid TypeId { get; init; }
    public required DateTime From { get; init; }
    public required DateTime To { get; init; }
    /// <summary>من 1 إلى 3.</summary>
    [Range(1, 3)] public required int Security { get; init; }
    /// <summary>ومعها القيود المولّدة منها.</summary>
    public bool IncludesEntries { get; init; } = true;
}
