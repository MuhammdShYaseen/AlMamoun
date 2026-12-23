namespace AlMamoun.Application.Common;

/// <summary>ناتج عملية حُفظت.</summary>
/// <param name="Warnings">تنبيهات لا تمنع الحفظ، مثل تجاوز سقف الحساب أو رصيد مادة سالب.</param>
public sealed record SaveResult(Guid Id, int Number, IReadOnlyList<DomainWarning> Warnings);

/// <summary>صفحة من قائمة.</summary>
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize);
