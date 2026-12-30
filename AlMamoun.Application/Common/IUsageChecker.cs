namespace AlMamoun.Application.Common;

/// <summary>يعرف هل البطاقة مستخدمة في أي جدول آخر قبل حذفها. تنفذه طبقة الـ Infrastructure.</summary>
public interface IUsageChecker
{
    /// <summary>
    /// يبحث في كل معرّف يحتوي اسمه على آخر كلمة من اسم النوع، مثل Account للحساب و Group لمجموعة المواد، وفي نسب التوزيع الخاصة بالمستندات.
    /// لا يشمل أبناء البطاقة نفسها (ParentId).
    /// </summary>
    /// <param name="ignored">كيانات لا يمنع وجودها الحذف، مثل رصيد المادة في المستودع.</param>
    Task<bool> IsUsedAsync<TEntity>(Guid id, CancellationToken ct = default, params Type[] ignored)
        where TEntity : AggregateRoot;

    /// <summary>المستعمل من هذه البطاقات، بالشروط نفسها. استعلام واحد لكل عمود بدل استعلام لكل بطاقة.</summary>
    Task<HashSet<Guid>> FindUsedAsync<TEntity>(IReadOnlyCollection<Guid> ids, CancellationToken ct = default, params Type[] ignored)
        where TEntity : AggregateRoot;
}
