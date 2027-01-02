namespace AlMamoun.Presentation.Security;

/// <summary>قسم Auth في الإعدادات.</summary>
public sealed class AuthOptions
{
    /// <summary>false يترك الـ API مفتوحاً وبكل الصلاحيات: للتجارب فقط، ولا أثر له خارج بيئة Development.</summary>
    public bool Required { get; set; } = true;

    /// <summary>محاولات الدخول من الجهاز الواحد في الدقيقة. يمنع تجريب كلمة مرور واحدة على أسماء كثيرة، وهو ما لا يمنعه قفل الحساب.</summary>
    public int LoginsPerMinute { get; set; } = 30;

    /// <summary>مجلد مفاتيح تشفير الجلسات، حتى لا يخرج المستخدمون كلما أُعيد تشغيل الخدمة. فارغ: المكان المعتاد في حساب المستخدم.</summary>
    public string KeysFolder { get; set; } = string.Empty;
}
