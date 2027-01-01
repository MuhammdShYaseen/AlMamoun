using AlMamoun.Contracts.DTOs.Printing;
using AlMamoun.Kernel.Enums;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>إعدادات الصفحة لكل مستخدم: الهوامش والطابعة والخطوط ورأس الصفحة وذيلها.</summary>
public interface IPrintStyleService
{
    /// <summary>إعدادات المستخدم الحالي مع المشتركة، أو إعدادات مستخدم آخر.</summary>
    Task<IReadOnlyList<PrintStyleSummary>> GetListAsync(Guid? userId = null, CancellationToken ct = default);

    /// <summary>من عنده إعدادات بهذا الاسم.</summary>
    Task<IReadOnlyList<PrintStyleOwner>> GetOwnersAsync(string name, CancellationToken ct = default);

    /// <summary>سجل واحد كاملاً.</summary>
    Task<PrintStyleDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(PrintStyleRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, PrintStyleRequest request, CancellationToken ct = default);

    /// <summary>حذف.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>حذف إعدادات كل المستخدمين. تعيد عددها.</summary>
    Task<int> DeleteAllAsync(CancellationToken ct = default);

    /// <summary>نسخ محتواها إلى إعدادات أخرى لصاحبها، أو إلى إعداداته كلها. الأسماء تبقى.</summary>
    Task<int> CopyToStylesAsync(Guid id, Guid? targetId = null, CancellationToken ct = default);

    /// <summary>نسخها إلى مستخدم أو إلى الجميع أو إلى المشتركة. ما عندهم بالاسم نفسه يُستبدل.</summary>
    Task<int> CopyToUsersAsync(Guid id, PrintStyleCopyRequest request, CancellationToken ct = default);
}
