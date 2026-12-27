using AlMamoun.Domain.Accounting.JournalEntries;

namespace AlMamoun.Domain.Accounting.Accounts;

/// <summary>
/// مطابقة حساب حتى تاريخ: الرصيد الذي وافق عليه صاحب الحساب. الجدول: CheckAcc000
/// </summary>
public class AccountReconciliation : AggregateRoot
{
    public Guid AccountId { get; private set; }  // AccGUID
    public Guid UserId { get; private set; }  // UserGUID
    /// <summary>بالعملة الأساسية، كمبالغ القيود.</summary>
    public decimal Debit { get; private set; }
    public decimal Credit { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    /// <summary>آخر يوم يشمله الرصيد.</summary>
    public DateTime CheckedToDate { get; private set; } = NoDate;
    /// <summary>يوم إجراء المطابقة.</summary>
    public DateTime Date { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    /// <summary>فارغ إذا كانت المطابقة للحساب كله.</summary>
    public Guid CostCenterId { get; private set; }  // CostGUID

    private AccountReconciliation() { }

    public AccountReconciliation(Guid accountId, Guid costCenterId = default)
    {
        AccountId = NotEmpty(accountId);
        CostCenterId = costCenterId;
    }

    public decimal Balance => Debit - Credit;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? userId = null, decimal? debit = null, decimal? credit = null, Guid? currencyId = null,
        decimal? currencyRate = null, DateTime? checkedToDate = null, DateTime? date = null, string? notes = null)
    {
        Ensure(debit is not < 0 && credit is not < 0, "ReconciliationAmounts", Messages.ReconciliationAmountsNegative);
        UserId = userId ?? UserId;
        Debit = debit ?? Debit;
        Credit = credit ?? Credit;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        CheckedToDate = checkedToDate?.Date ?? CheckedToDate;
        Date = date?.Date ?? Date;
        Notes = Limit(notes, Notes, 250);
    }

    /// <summary>
    /// ترحيل قيد بتاريخ يسبق آخر مطابقة يغيّر رصيداً وافق عليه صاحب الحساب، فيُنبَّه المستخدم إليه. المصدر: trg_ce000_CheckConstraints.
    /// </summary>
    /// <param name="checkedTo">تاريخ آخر مطابقة لكل حساب طوبق.</param>
    public static IEnumerable<DomainWarning> CheckPosting(
        JournalEntry entry, IReadOnlyDictionary<Guid, DateTime> checkedTo, Func<Guid, Account?> findAccount)
    {
        foreach (var group in entry.Lines.GroupBy(l => l.AccountId))
            if (checkedTo.TryGetValue(group.Key, out var date) && group.Any(l => l.Date < date))
                yield return new DomainWarning("MamW0044", group.Key, Messages.EntryBeforeReconciliation,
                    findAccount(group.Key)?.ToString() ?? "", date.ToString("yyyy-MM-dd"));
    }
}
