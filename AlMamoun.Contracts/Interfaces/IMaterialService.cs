using AlMamoun.Contracts.DTOs.Materials;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>بطاقات المواد. الكمية والسعر الوسطي يغيّرهما ترحيل الفواتير فقط.</summary>
public interface IMaterialService
{
    /// <summary>بطاقة مادة كاملة مع أسعار بيعها الفعلية.</summary>
    Task<MaterialDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>قائمة المواد مرتبة حسب الرمز.</summary>
    Task<PagedResult<MaterialResponse>> GetListAsync(
        MaterialFilter? filter = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>المادة ووحدتها من الباركود، أو من كامل الرمز أو الاسم.</summary>
    Task<IReadOnlyList<MaterialMatch>> FindAsync(string value, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(MaterialRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, MaterialRequest request, CancellationToken ct = default);

    /// <summary>تعديل حقول كل المواد المختارة معاً، وإعادة توليد رموزها وأسمائها.</summary>
    Task<MaterialBulkResult> UpdateManyAsync(MaterialBulkRequest request, CancellationToken ct = default);

    /// <summary>نسخ حسابات مادة أخرى بدل حسابات المادة الحالية.</summary>
    Task CopyAccountsAsync(Guid id, Guid sourceId, CancellationToken ct = default);

    /// <summary>استبدال حساب بآخر في حسابات كل المواد والمجموعات. تعيد عدد السجلات المعدّلة.</summary>
    Task<int> ReplaceAccountAsync(Guid accountId, Guid newAccountId, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كانت المادة مستخدمة في فاتورة أو تصنيع أو عرض أو تركيب مادة أخرى.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
