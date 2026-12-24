namespace AlMamoun.Kernel.Enums;

/// <summary>عمود في شاشة السند. لكل قيمة خاصية بالاسم نفسه في JournalEntryType تبدأ بـ Field.</summary>
public enum EntryColumn
{
    /// <summary>اسم الحساب</summary>
    AccountName,
    /// <summary>مدين</summary>
    Debit,
    /// <summary>دائن</summary>
    Credit,
    /// <summary>البيان</summary>
    Notes,
    /// <summary>العملة</summary>
    CurrencyName,
    /// <summary>سعر العملة</summary>
    CurrencyRate,
    /// <summary>الفئة</summary>
    Class,
    /// <summary>مركز الكلفة</summary>
    CostCenter,
    /// <summary>التاريخ</summary>
    Date,
    /// <summary>المندوب</summary>
    Vendor,
    /// <summary>البائع</summary>
    Salesman,
    /// <summary>الحساب الأب</summary>
    AccountParent,
    /// <summary>الحساب الختامي</summary>
    AccountFinal,
    /// <summary>دائن الحساب</summary>
    AccountCredit,
    /// <summary>مدين الحساب</summary>
    AccountDebit,
    /// <summary>رصيد الحساب</summary>
    AccountBalance,
    /// <summary>الحساب المقابل</summary>
    ContraAccount,
    /// <summary>ما يعادل بالعملة</summary>
    CurrencyEquivalent,
    /// <summary>القيمة المضافة</summary>
    AddedValue
}
