namespace AlMamoun.Contracts.DTOs.DatabaseBackup;

public sealed record BackupRequest
{
    /// <summary>ملاحظات تميز النسخة، وتُحفظ داخل الملف. حتى 255 حرفاً.</summary>
    public string? Notes { get; init; }
}

public sealed record RestoreRequest
{
    /// <summary>تأكيد صريح: الاستعادة تحذف كل ما أُدخل بعد تاريخ النسخة.</summary>
    public bool Confirm { get; init; }
    /// <summary>ينشئ نسخة من البيانات الحالية قبل الاستعادة.</summary>
    public bool BackupFirst { get; init; } = true;
}

/// <summary>نسخة محفوظة في مجلد النسخ. المعلومات مقروءة من داخل الملف.</summary>
/// <param name="ServerVersion">إصدار SQL Server الذي أنشأ النسخة. لا تُستعاد إلا على الإصدار نفسه أو أحدث.</param>
/// <param name="CanRestore">هل يمكن استعادتها على هذا السيرفر؟</param>
public sealed record BackupInfo(
    string FileName, long SizeBytes, DateTime Date, string DatabaseName, string ServerName, string ServerVersion,
    string Notes, bool CanRestore);

/// <param name="PreviousDataBackup">النسخة التي أُخذت من البيانات السابقة، أو null إذا لم تُؤخذ.</param>
/// <param name="FilledNulls">عدد السجلات التي كانت فيها قيم NULL واستُبدلت بالقيمة الافتراضية للعمود.</param>
public sealed record RestoreResult(string RestoredFrom, string? PreviousDataBackup, int FilledNulls);
