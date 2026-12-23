using System.Text.Json.Serialization;

namespace AlMamoun.Kernel.Primitives;

/// <summary>تنبيه لا يمنع إتمام العملية، ويقرر المستخدم المتابعة. الرمز هو نفسه في القاعدة الأصلية، مثل MamW0055.</summary>
[method: JsonConstructor]
public sealed record DomainWarning(string Code, string Message, Guid EntityId)
{
    /// <param name="message">نص من ملفات اللغة: Messages.Xxx</param>
    /// <param name="args">القيم التي تحل محل {0} و {1} في النص.</param>
    public DomainWarning(string code, Guid entityId, string message, params object[] args)
        : this(code, string.Format(message, args), entityId) { }
}
