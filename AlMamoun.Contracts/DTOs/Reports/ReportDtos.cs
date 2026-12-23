namespace AlMamoun.Contracts.DTOs.Reports;

/// <summary>سطر في ميزان المراجعة. أرقام الأب تشمل أبناءه.</summary>
public sealed record TrialBalanceRow(
    Guid AccountId, string Code, string Name, Guid ParentId, bool IsLeaf,
    decimal PreviousBalance, decimal Debit, decimal Credit)
{
    public decimal Balance => PreviousBalance + Debit - Credit;
}

/// <summary>المجاميع من الحسابات الفرعية فقط، حتى لا يتكرر المبلغ مع الأب.</summary>
public sealed record TrialBalance(IReadOnlyList<TrialBalanceRow> Rows, decimal TotalDebit, decimal TotalCredit);

/// <param name="Balance">الرصيد بعد هذا السطر: موجب للمدين وسالب للدائن.</param>
public sealed record StatementRow(
    DateTime Date, Guid EntryId, int EntryNumber, string AccountName, decimal Debit, decimal Credit, string Notes, decimal Balance);

public sealed record AccountStatement(
    Guid AccountId, string Code, string Name, decimal PreviousBalance, IReadOnlyList<StatementRow> Rows, decimal Balance);

public sealed record StockRow(
    Guid MaterialId, string Code, string Name, string Unit, Guid StoreId, string StoreName, decimal Quantity, decimal AveragePrice)
{
    public decimal Value => Quantity * AveragePrice;
}
