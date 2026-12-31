namespace AlMamoun.Contracts.DTOs.Security;

/// <summary>
/// صلاحيات مستخدم أو دور. الدرجة من 0 إلى 3: يصل إلى السجل إذا كانت سريته لا تزيد عليها، و0 ممنوع.
/// و‎-1 موروثة من أدواره، و‎-2 ممنوعة ولو سمحت بها أدواره.
/// </summary>
/// <param name="IsAdmin">المدير له كل الصلاحيات، ولا أثر لما يُعيَّن له.</param>
public sealed record UserPermissions(Guid Id, string Name, bool IsAdmin, IReadOnlyList<PermissionRow> Rows);

/// <param name="SubId">النمط أو الفرع، أو Guid.Empty إذا كانت الصلاحية واحدة للكل.</param>
public sealed record PermissionRow(PermissionSubject Subject, string Name, Guid SubId, string SubName, IReadOnlyList<PermissionCell> Cells);

/// <param name="Level">المعيّن له مباشرة، أو null إذا لم يُعيَّن شيء.</param>
/// <param name="Effective">الدرجة التي يعمل بها فعلاً، بعد أدواره.</param>
/// <param name="MaxLevel">أعلى درجة مقبولة: 3، أو 2 للفرع (1 قراءة و2 كتابة)، أو 1 لما هو مسموح أو ممنوع.</param>
public sealed record PermissionCell(PermissionOperation Operation, string Name, int? Level, int Effective, int MaxLevel);

public sealed record PermissionItem
{
    public PermissionSubject Subject { get; init; }
    public Guid SubId { get; init; }
    public PermissionOperation Operation { get; init; }
    public int Level { get; init; }
}

/// <param name="Items">ما درجته أكبر من صفر. فارغة للمدير، لأن له كل شيء.</param>
public sealed record MyPermissions(bool IsAdmin, IReadOnlyList<PermissionItem> Items);
