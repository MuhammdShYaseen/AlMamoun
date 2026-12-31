namespace AlMamoun.Application.Security;

/// <summary>أسماء العمليات كما يراها المستخدم. في الفواتير وحدها المرحّل وغير المرحّل صلاحيتان.</summary>
internal static class PermissionNames
{
    public static string Of(PermissionSubject subject, PermissionOperation operation) =>
        (subject is PermissionSubject.Bill or PermissionSubject.AssemblyBill, operation) switch
        {
            (true, PermissionOperation.Browse) => Messages.BillPermissionBrowse,
            (true, PermissionOperation.Modify) => Messages.BillPermissionModify,
            (true, PermissionOperation.Delete) => Messages.BillPermissionDelete,
            // رؤية الأرصدة والأسعار تُحفظ برقم الإدخال
            (_, PermissionOperation.Enter) when subject is PermissionSubject.MaterialBalance or PermissionSubject.AccountBalance
                or PermissionSubject.MaterialLastPrice or PermissionSubject.AveragePrice => PermissionOperation.Browse.ToText(),
            _ => operation.ToText()
        };
}
