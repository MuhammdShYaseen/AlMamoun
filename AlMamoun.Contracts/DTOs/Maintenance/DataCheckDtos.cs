namespace AlMamoun.Contracts.DTOs.Maintenance;

/// <param name="CanFix">له تصحيح آلي. وإلا فالقرار للمستخدم.</param>
public sealed record DataCheckResponse(DataCheck Check, string Name, DataCheckGroup Group, string GroupName, bool CanFix);

/// <summary>سجل فيه المشكلة.</summary>
/// <param name="Id">البطاقة أو المستند. Guid.Empty لما لا سجل له.</param>
/// <param name="Name">الرمز والاسم، أو نمط المستند ورقمه.</param>
/// <param name="Stored">القيمة المخزّنة، إذا كانت المشكلة رقماً.</param>
/// <param name="Expected">القيمة الصحيحة.</param>
public sealed record DataProblem(Guid Id, string Name, decimal? Stored, decimal? Expected);

/// <param name="Count">كل السجلات، ولو زادت على ما في Problems.</param>
public sealed record DataCheckResult(DataCheck Check, string Name, DataCheckGroup Group, bool CanFix, int Count, IReadOnlyList<DataProblem> Problems);

public sealed record DataFixRequest
{
    /// <summary>الفحوص التي تُصحّح مشاكلها. خذ نسخة احتياطية قبلها، فلا يمكن التراجع عنها.</summary>
    public required IReadOnlyList<DataCheck> Checks { get; init; }
}

/// <param name="Found">ما وُجد قبل التصحيح.</param>
/// <param name="Left">ما بقي بعده، ويلزمه قرار المستخدم.</param>
public sealed record DataFixResult(DataCheck Check, string Name, int Found, int Left);

/// <summary>أرقام ناقصة متتالية في مستندات نمط واحد وفرع واحد.</summary>
/// <param name="TypeId">Guid.Empty للقيود.</param>
public sealed record MissingNumbers(Guid TypeId, string TypeName, Guid BranchId, string BranchName, int From, int To)
{
    public int Count => To - From + 1;
}
