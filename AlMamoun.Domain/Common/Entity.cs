using System.Runtime.CompilerServices;

namespace AlMamoun.Domain.Common;

/// <summary>
/// الكيان المشترك الذي ترث منه كل الكيانات: المعرّف، والمساواة، وأدوات فحص القواعد.
/// </summary>
public abstract class Entity : IEquatable<Entity>
{
    /// <summary>القيمة التي تعني "لا يوجد تاريخ" في قاعدة البيانات.</summary>
    public static readonly DateTime NoDate = new(1980, 1, 1);

    public Guid Id { get; private set; } = Guid.NewGuid();

    /// <summary>للسجل المنقول من جدول قديم، حتى يبقى بمعرّفه.</summary>
    protected void UseId(Guid id) => Id = NotEmpty(id);

    /// <summary>سجل مستورد من ملف آخر يبقى بمعرّفه هناك، فيُعرف عند استيراده ثانية. يُستدعى قبل حفظه أول مرة، وnull لا يغيّر شيئاً.</summary>
    public void KeepImportedId(Guid? id)
    {
        if (id is { } given)
            UseId(given);
    }

    public bool Equals(Entity? other) =>
        other is not null && (ReferenceEquals(this, other) || (GetType() == other.GetType() && Id == other.Id));

    public override bool Equals(object? obj) => Equals(obj as Entity);

    public override int GetHashCode() => Id.GetHashCode();

    /// <summary>يرمي <see cref="DomainException"/> إذا لم يتحقق الشرط.</summary>
    /// <param name="message">نص من ملفات اللغة: Messages.Xxx</param>
    /// <param name="args">القيم التي تحل محل {0} و {1} في النص.</param>
    protected static void Ensure(bool condition, string code, string message, params object[] args)
    {
        if (!condition)
            throw new DomainException(code, message, args);
    }

    /// <summary>مرجع مطلوب: لا يقبل Guid.Empty.</summary>
    protected static Guid NotEmpty(Guid value, [CallerArgumentExpression(nameof(value))] string name = "")
    {
        // «القيمة ?? الحالية»: اسم القيمة وحده هو ما يعني من يقرأ الرسالة
        Ensure(value != Guid.Empty, "Required", Messages.ValueRequired, name.Split(" ?? ")[0]);
        return value;
    }

    /// <summary>يعيد النص الجديد بعد فحص طوله، أو القيمة الحالية إذا لم يمرَّر نص.</summary>
    protected static string Limit(
        string? value, string current, int maxLength = int.MaxValue, [CallerArgumentExpression(nameof(value))] string name = "")
    {
        if (value is null)
            return current;
        Ensure(value.Length <= maxLength, "TextTooLong", Messages.TextTooLong, name, value.Length, maxLength);
        return value;
    }

    /// <summary>مثل Limit، لكنه لا يقبل نصاً فارغاً.</summary>
    protected static string NotBlank(
        string? value, string current, int maxLength = int.MaxValue, [CallerArgumentExpression(nameof(value))] string name = "")
    {
        Ensure(value is null || !string.IsNullOrWhiteSpace(value), "Required", Messages.ValueRequired, name);
        return Limit(value, current, maxLength, name);
    }
}
