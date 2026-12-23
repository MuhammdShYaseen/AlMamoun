namespace AlMamoun.Domain.Common;

/// <summary>مخالفة لقاعدة عمل تمنع إتمام العملية. الرمز هو نفسه في القاعدة الأصلية، مثل MamE0042.</summary>
/// <param name="message">نص من ملفات اللغة: Messages.Xxx</param>
/// <param name="args">القيم التي تحل محل {0} و {1} في النص.</param>
public sealed class DomainException(string code, string message, params object[] args)
    : Exception(string.Format(message, args))
{
    public string Code { get; } = code;
}
