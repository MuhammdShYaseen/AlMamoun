namespace AlMamoun.Domain.Settings;

/// <summary>نمط داخل مجموعة أنماط. الجدول: TypesGroupRepSrcs000. المصدر: repTypesTree.</summary>
/// <remarks>
/// لا يوجد عمود معرّف للسطر في هذا الجدول: Id غير مخزّن فيه. وإذا حُذف النمط يبقى سطره دون أثر، ولا يظهر في المجموعة.
/// </remarks>
public class TypeGroupItem : AggregateRoot
{
    public Guid GroupId { get; private set; }  // Guid

    // الاسم لا يحوي كلمة Type عمداً: وجود النمط في مجموعة لا يعدّه IUsageChecker استعمالاً يمنع حذفه
    public Guid MemberId { get; private set; }  // TypeGuid

    public TypeGroupItemKind Kind { get; private set; }  // Type

    private TypeGroupItem() { }

    public TypeGroupItem(Guid groupId, Guid memberId, TypeGroupItemKind kind)
    {
        GroupId = NotEmpty(groupId);
        MemberId = NotEmpty(memberId);
        Kind = kind;
    }
}
