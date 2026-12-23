namespace AlMamoun.Contracts.DTOs.Maintenance;

/// <summary>بطاقة رصيدها المخزن لا يساوي مجموع أسطر القيود المرحّلة عليها وعلى أبنائها.</summary>
public sealed record BalanceDifference(
    Guid Id, string Code, string Name, decimal StoredDebit, decimal StoredCredit, decimal CorrectDebit, decimal CorrectCredit)
{
    public decimal StoredBalance => StoredDebit - StoredCredit;
    public decimal CorrectBalance => CorrectDebit - CorrectCredit;
}

/// <summary>قائمتان فارغتان تعنيان أن كل الأرصدة صحيحة.</summary>
public sealed record BalanceCheck(IReadOnlyList<BalanceDifference> Accounts, IReadOnlyList<BalanceDifference> CostCenters);
