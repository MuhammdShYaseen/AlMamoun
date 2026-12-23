namespace AlMamoun.Application.Common;

/// <summary>يعرف هل البطاقة مستخدمة في أي جدول آخر قبل حذفها. تنفذه طبقة الـ Infrastructure.</summary>
public interface IUsageChecker
{
    /// <summary>
    /// يبحث في كل خاصية يحتوي اسمها على آخر كلمة من اسم النوع وتنتهي بـ Id، مثل Account للحساب و Group لمجموعة المواد.
    /// لا يشمل أبناء البطاقة نفسها (ParentId).
    /// </summary>
    /// <param name="ignored">كيانات لا يمنع وجودها الحذف، مثل رصيد المادة في المستودع.</param>
    Task<bool> IsUsedAsync<TEntity>(Guid id, CancellationToken ct = default, params Type[] ignored)
        where TEntity : AggregateRoot;
}
