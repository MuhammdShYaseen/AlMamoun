namespace AlMamoun.Domain.Resources;

/// <summary>النص المعروض لقيم الـ enum بلغة المستخدم الحالية.</summary>
public static class EnumText
{
    /// <summary>يبحث عن المفتاح "اسم النوع_اسم القيمة" في ملفات اللغة، وإذا لم يجده يعيد اسم القيمة نفسها.</summary>
    public static string ToText(this Enum value) =>
        Messages.ResourceManager.GetString($"{value.GetType().Name}_{value}", Messages.Culture) ?? value.ToString();
}
