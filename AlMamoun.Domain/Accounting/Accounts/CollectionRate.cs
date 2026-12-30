using AlMamoun.Kernel.Rules;

namespace AlMamoun.Domain.Accounting.Accounts;

/// <summary>نسبة ما حُصّل من الديون، أو ما سُدّد من الالتزامات. المصدر: repAccCollectRate.</summary>
public static class CollectionRate
{
    /// <param name="previous">الرصيد قبل المدة: موجب للمدين. صفر إذا لم يُطلب إدخاله.</param>
    /// <param name="isReceivable">true لنسبة التحصيل من الزبائن، و false لنسبة السداد للموردين.</param>
    /// <returns>من مئة، أو null إذا لم يكن هناك ما يُحصَّل، لأن الأصل يعطي عندها نسبة لا معنى لها.</returns>
    public static decimal? Of(decimal previous, decimal debit, decimal credit, bool isReceivable)
    {
        var (due, paid) = isReceivable ? (debit + previous, credit) : (credit - previous, debit);
        return due <= Tolerance.Price ? null : paid / due * 100;
    }
}
