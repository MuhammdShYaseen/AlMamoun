using System.Globalization;

namespace AlMamoun.Kernel.Resources;

/// <summary>يختار الاسم العربي أو اللاتيني للبطاقة حسب لغة المستخدم.</summary>
public static class LocalName
{
    public static string Of(string name, string latinName) =>
        latinName.Length == 0 || CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar" ? name : latinName;
}
