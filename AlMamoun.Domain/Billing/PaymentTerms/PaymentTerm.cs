using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;

namespace AlMamoun.Domain.Billing.PaymentTerms;

/// <summary>
/// شرط دفع لزبون أو لنمط فاتورة، أو استحقاق فاتورة، أو استحقاق افتتاحي من سنة سابقة. الجدول: pt000
/// </summary>
public class PaymentTerm : AggregateRoot
{
    public PaymentTermOwner OwnerType { get; private set; }  // Type
    /// <summary>الزبون أو نمط الفاتورة أو الفاتورة. وفي الاستحقاق الافتتاحي قيده نفسه.</summary>
    public Guid OwnerId { get; private set; }  // RefGUID
    public DueDateRule Rule { get; private set; }  // Term
    public int Days { get; private set; }
    public bool IsDisabled { get; private set; }  // Disable

    /// <summary>خيارات الشاشة الأصلية، ولا يقرؤها أي إجراء، فتُحفظ كما هي.</summary>
    public long CalculationOptions { get; private set; }  // CalcOptions
    public Guid CustomerAccountId { get; private set; }  // CustAcc
    /// <summary>المبلغ المستحق لنا بالعملة الأساسية.</summary>
    public decimal Debit { get; private set; }
    /// <summary>المبلغ المستحق علينا بالعملة الأساسية.</summary>
    public decimal Credit { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public DateTime DueDate { get; private set; } = NoDate;

    /// <summary>استحقاق افتتاحي منقول من سنة سابقة، لا فاتورة في هذا الملف.</summary>
    public bool IsTransferred { get; private set; }  // IsTransfered
    public Guid TypeId { get; private set; }  // TypeGuid
    /// <summary>تاريخ الفاتورة الأصلية في الاستحقاق الافتتاحي.</summary>
    public DateTime OriginDate { get; private set; } = NoDate;

    private readonly List<PaymentTermDiscount> _discounts = [];

    public IReadOnlyList<PaymentTermDiscount> Discounts => _discounts;

    private PaymentTerm() { }

    public PaymentTerm(PaymentTermOwner ownerType, Guid ownerId)
    {
        OwnerType = ownerType;
        OwnerId = NotEmpty(ownerId);
    }

    /// <summary>استحقاق فاتورة بشرط زبونها أو نمطها. المصدر: prcSavePayCond.</summary>
    public static PaymentTerm ForBill(Guid billId, PaymentTerm template)
    {
        var term = new PaymentTerm(PaymentTermOwner.Bill, billId)
        {
            Rule = template.Rule, Days = template.Days, CalculationOptions = template.CalculationOptions
        };
        term.SetDiscounts(template._discounts.ConvertAll(d => d.Copy()));
        return term;
    }

    /// <summary>استحقاق افتتاحي. المصدر: prc_InsertOrModifyMaturity.</summary>
    /// <param name="amount">بالعملة الأساسية.</param>
    public static PaymentTerm Opening(
        Guid entryId, Guid billTypeId, Guid accountId, bool isDebit, decimal amount, Guid currencyId, decimal rate, DateTime dueDate, DateTime? originDate) =>
        new(PaymentTermOwner.Bill, entryId)
        {
            IsTransferred = true, TypeId = billTypeId, CustomerAccountId = accountId, Debit = isDebit ? amount : 0, Credit = isDebit ? 0 : amount,
            CurrencyId = currencyId, CurrencyRate = rate, DueDate = dueDate.Date, OriginDate = originDate?.Date ?? NoDate
        };

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void SetRule(DueDateRule? rule = null, int? days = null, bool? isDisabled = null)
    {
        Rule = rule ?? Rule;
        Days = days ?? Days;
        IsDisabled = isDisabled ?? IsDisabled;
        Ensure(Enum.IsDefined(Rule) && Rule switch
        {
            DueDateRule.AfterDays => Days >= 0,
            DueDateRule.DayOfMonth or DueDateRule.DayOfNextMonth => Days is >= 1 and <= 31,
            DueDateRule.DayOfWeek or DueDateRule.DayOfNextWeek => Days is >= 1 and <= 7,
            _ => true
        }, "PaymentTermRule", Messages.PaymentTermRuleInvalid);
    }

    public void SetDiscounts(IReadOnlyList<PaymentTermDiscount> discounts)
    {
        _discounts.Clear();
        foreach (var discount in discounts.OrderBy(d => d.Days))
        {
            discount.AttachTo(Id);
            _discounts.Add(discount);
        }
    }

    /// <summary>
    /// تاريخ الاستحقاق حسب القاعدة. المصدر: fnGetDueDate.
    /// الأصل يفشل في يوم ليس في الشهر وفي آخر كانون الأول، فيُؤخذ هنا آخر الشهر. ولا يسبق الاستحقاق تاريخ الفاتورة.
    /// </summary>
    public DateTime DueDateFor(DateTime billDate)
    {
        var date = billDate.Date;
        var month = new DateTime(date.Year, date.Month, 1);
        var due = Rule switch
        {
            DueDateRule.AfterDays => date.AddDays(Days),
            DueDateRule.DayOfMonth => DayIn(month),
            DueDateRule.DayOfNextMonth => DayIn(month.AddMonths(1)),
            DueDateRule.DayOfWeek => date.AddDays(Days - WeekDay(date)),
            DueDateRule.DayOfNextWeek => date.AddDays(Days - WeekDay(date) + 7),
            DueDateRule.EndOfMonth => month.AddMonths(1).AddDays(-1),
            DueDateRule.EndOfNextMonth => month.AddMonths(2).AddDays(-1),
            _ => date
        };
        return due < date ? date : due;

        DateTime DayIn(DateTime first) => first.AddDays(Math.Min(Days, DateTime.DaysInMonth(first.Year, first.Month)) - 1);
        static int WeekDay(DateTime day) => ((int)day.DayOfWeek + 1) % 7 + 1;
    }

    /// <summary>يأخذ من الفاتورة حسابها ومبلغها وعملتها، ويعيد حساب الاستحقاق من تاريخها.</summary>
    public void Follow(Bill bill, BillType type)
    {
        CustomerAccountId = bill.CustomerAccountId;
        (Debit, Credit) = type.IsInput ? (0m, bill.NetTotal) : (bill.NetTotal, 0m);
        CurrencyId = bill.CurrencyId;
        CurrencyRate = bill.CurrencyRate;
        DueDate = DueDateFor(bill.Date);
    }

    /// <summary>استحقاق بتاريخ محدد، يُحفظ بعدد أيامه من تاريخ الفاتورة.</summary>
    public void SetDueDate(DateTime billDate, DateTime dueDate)
    {
        Ensure(dueDate.Date >= billDate.Date, "DueDate", Messages.DueDateBeforeBill);
        SetRule(DueDateRule.AfterDays, (dueDate.Date - billDate.Date).Days);
        DueDate = dueDate.Date;
    }
}
