namespace AlMamoun.Domain.Accounting.Currencies;

/// <summary>فرق سعر الصرف على حساب بعملة أجنبية. المصدر: repCurRatio.</summary>
public static class ExchangeDifference
{
    /// <summary>
    /// سعر سطر الفرق على الحساب الأجنبي: كبير جداً، فلا يغيّر السطر رصيد الحساب بعملته، وإنما بالعملة الأساسية وحدها. ليس سعر صرف حقيقياً.
    /// </summary>
    public const decimal NeutralRate = 1_000_000_000_000m;

    /// <summary>هل هذا سعر عملة حقيقي؟</summary>
    public static bool IsRealRate(decimal rate) => rate < NeutralRate;

    /// <summary>ما يُضاف إلى الرصيد الأساسي ليساوي الرصيد الأجنبي بسعر اليوم: الموجب ربح والسالب خسارة.</summary>
    /// <param name="balance">بالعملة الأساسية: موجب للمدين وسالب للدائن.</param>
    /// <param name="ownBalance">بعملة الحساب.</param>
    public static decimal Of(decimal balance, decimal ownBalance, decimal rate) => ownBalance * rate - balance;
}
