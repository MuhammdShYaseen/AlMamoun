namespace AlMamoun.Kernel.Enums;

/// <summary>حال قاعدة ملف على السيرفر.</summary>
public enum LinkedFileState
{
    /// <summary>تُفتح وتُدمج.</summary>
    Ready = 0,
    /// <summary>قاعدة البرنامج الأصلي نفسها، لم تُستعد هنا: تُدمج وتُنقل منها البطاقات، ولا تُفتح.</summary>
    NotPrepared = 1,
    /// <summary>تنقصها أعمدة: من إصدار أقدم.</summary>
    Incompatible = 2,
    /// <summary>ليست على السيرفر، أو متوقفة.</summary>
    Missing = 3
}
