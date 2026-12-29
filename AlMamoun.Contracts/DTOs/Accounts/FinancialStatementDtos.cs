namespace AlMamoun.Contracts.DTOs.Accounts;

/// <summary>سطر في إحدى القوائم المالية تُصنّف فيه الحسابات.</summary>
/// <param name="Number">القيمة التي توضع في IncomeType في بطاقة الحساب.</param>
/// <param name="CashFlowActivity">أين يظهر السطر في قائمة التدفقات النقدية.</param>
public sealed record StatementLineResponse(int Number, string Name, FinancialStatement Statement, CashFlowActivity CashFlowActivity);

/// <summary>في التعديل: ما لا يُرسل يبقى كما هو.</summary>
public sealed record StatementSectionRequest
{
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>إذا لم يُرسل في الإضافة فهو الرقم التالي.</summary>
    public int? Number { get; init; }
    /// <summary>رقم المجموعة التي يُرتّب بها البند.</summary>
    public int? Group { get; init; }
    public bool? IsCash { get; init; }
}

/// <param name="AccountCount">عدد الحسابات التي فيه.</param>
public sealed record StatementSectionResponse(Guid Id, int Number, int Group, string Name, string LatinName, bool IsCash, int AccountCount);

/// <summary>حساب ينقل التصحيح مبلغه بين أنشطة التدفقات النقدية، ومعه ما تحته.</summary>
public sealed record CorrectiveAccountRequest(Guid AccountId, CorrectiveEffect OperatingEffect, CorrectiveDestination Destination);

public sealed record CorrectiveAccountResponse(
    Guid AccountId, string AccountCode, string AccountName, CorrectiveEffect OperatingEffect, CorrectiveDestination Destination);

/// <summary>حساب لن يظهر رصيده في القوائم المالية.</summary>
public sealed record UnclassifiedAccount(
    Guid Id, string Code, string Name, Guid FinalAccountId, string FinalAccountName, int IncomeType, decimal Balance, UnclassifiedReason Reason);
