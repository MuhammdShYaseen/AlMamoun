using System.Globalization;

namespace AlMamoun.Kernel.Rules;

/// <summary>
/// المبلغ كتابةً: بالعربية في الواجهة العربية، وبالإنكليزية في غيرها. المصدر: Tafkeet.
/// الأصل يكتب «zero» بالعربية للصفر ويُسقط اسم أجزاء 1 و2 و3، وهنا تُكتب.
/// </summary>
public static class AmountInWords
{
    private static readonly string[] Ones =
        ["", "واحد", "اثنان", "ثلاثة", "اربعة", "خمسة", "ستة", "سبعة", "ثمانية", "تسعة", "عشرة", "احدى عشر", "اثنى عشر", "ثلاثة عشر", "اربعة عشر", "خمسة عشر", "ستة عشر",
         "سبعة عشر", "ثمانية عشر", "تسعة عشر"];
    private static readonly string[] Tens = ["", "", "عشرون", "ثلاثون", "اربعون", "خمسون", "ستون", "سبعون", "ثمانون", "تسعون"];
    private static readonly string[] Hundreds = ["", "مائة", "مائتان", "ثلاثمائة", "أربعمائة", "خمسمائة", "ستمائة", "سبعمائة", "ثمانمائة", "تسعمائة"];

    private static readonly string[] EnglishOnes =
        ["", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen",
         "eighteen", "nineteen"];
    private static readonly string[] EnglishTens = ["", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"];
    private static readonly string[] EnglishGroups = ["", " thousand", " million", " billion", " trillion"];

    /// <param name="precision">أجزاء العملة كما في بطاقتها: 100 جزءان عشريان، و1000 ثلاثة.</param>
    public static string Of(decimal amount, string currency, string part, int precision)
    {
        var digits = Math.Clamp(precision.ToString(CultureInfo.InvariantCulture).Length - 1, 0, 3);
        amount = Math.Round(Math.Abs(amount), digits, MidpointRounding.AwayFromZero);
        var whole = (long)Math.Truncate(amount);
        var parts = (int)((amount - whole) * (decimal)Math.Pow(10, digits));
        return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar" ? Arabic(whole, parts, currency, part) : English(whole, parts, currency, part);
    }

    private static string Arabic(long whole, int parts, string currency, string part)
    {
        var groups = new List<string>();
        foreach (var (size, one, two, few, many) in ((long, string, string, string, string)[])[
            (1_000_000_000_000, "واحد ترليون", "اثنان ترليون", "ترليون", "ترليون"), (1_000_000_000, "واحد بليون", "اثنان بليون", "بليون", "بليون"),
            (1_000_000, "مليون", "مليونان", "ملايين", "مليون"), (1_000, "الف", "الفان", "الاف", "الف")])
        {
            var count = (int)(whole / size % 1000);
            if (count > 0)
                groups.Add(count switch { 1 => one, 2 => two, <= 10 => $"{Arabic(count)} {few}", _ => $"{Arabic(count)} {many}" });
        }
        if (whole % 1000 > 0)
            groups.Add(Arabic((int)(whole % 1000)));
        var text = $"فقط {(groups.Count == 0 ? "صفر" : string.Join(" و ", groups))} {currency}";
        return (parts == 0 ? text : $"{text} و {Arabic(parts)} {part}") + " لا غير";
    }

    private static string Arabic(int n)
    {
        var rest = n % 100;
        var small = rest < 20 ? Ones[rest] : rest % 10 == 0 ? Tens[rest / 10] : $"{Ones[rest % 10]} و {Tens[rest / 10]}";
        return n < 100 ? small : rest == 0 ? Hundreds[n / 100] : $"{Hundreds[n / 100]} و {small}";
    }

    private static string English(long whole, int parts, string currency, string part)
    {
        var text = $"{EnglishNumber(whole).ToUpperInvariant()} {currency}";
        return (parts == 0 ? text : $"{text} AND {EnglishNumber(parts).ToUpperInvariant()} {part}") + " ONLY";
    }

    private static string EnglishNumber(long number)
    {
        if (number == 0)
            return "zero";
        var groups = new List<string>();
        for (var i = 0; number > 0; i++, number /= 1000)
            if ((int)(number % 1000) is var n and > 0)
            {
                var rest = n % 100;
                var small = rest < 20 ? EnglishOnes[rest] : rest % 10 == 0 ? EnglishTens[rest / 10] : $"{EnglishTens[rest / 10]}-{EnglishOnes[rest % 10]}";
                groups.Insert(0, $"{(n < 100 ? "" : EnglishOnes[n / 100] + " hundred")} {small}".Trim() + EnglishGroups[i]);
            }
        return string.Join(' ', groups);
    }
}
