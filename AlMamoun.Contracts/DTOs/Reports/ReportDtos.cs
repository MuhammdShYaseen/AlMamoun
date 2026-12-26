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

/// <summary>رصيد حساب محسوب من القيود، ويشمل أبناءه، أو ما يجمعه إذا كان تجميعياً.</summary>
/// <param name="CurrencyRate">سعر العملة اليوم. المبالغ محوّلة بسعر كل سطر أو بسعر يومه.</param>
public sealed record AccountBalance(Guid AccountId, Guid CurrencyId, decimal CurrencyRate, decimal Debit, decimal Credit)
{
    public decimal Balance => Debit - Credit;
}

/// <summary>كمية مادة من الفواتير المرحّلة. الحقل الذي لم يُطلب التجميع حسبه يأتي null.</summary>
public sealed record MaterialQuantityRow(Guid? StoreId, string? StoreName, DateTime? ExpireDate, string? ClassName,
    Guid? CostCenterId, string? CostCenterName, Guid? BranchId, string? BranchName, decimal Quantity);

/// <summary>حسم أو إضافة على فاتورة. المبالغ بالعملة الأساسية.</summary>
public sealed record BillAdjustmentRow(
    Guid BillId, int BillNumber, DateTime Date, Guid BillTypeId, string BillTypeName, string CustomerName, Guid AccountId, string AccountCode,
    string AccountName, decimal Discount, decimal Extra, string Notes);

public sealed record StockRow(
    Guid MaterialId, string Code, string Name, string Unit, Guid StoreId, string StoreName, decimal Quantity, decimal AveragePrice)
{
    public decimal Value => Quantity * AveragePrice;
}
