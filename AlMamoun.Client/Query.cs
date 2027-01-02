using System.Collections;
using System.Collections.Concurrent;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace AlMamoun.Client;

/// <summary>يكتب القيم والمرشحات كما يقرؤها السيرفر من العنوان ومن النماذج: الفارغ لا يُكتب، والقائمة تتكرر باسمها.</summary>
internal sealed class Query
{
    private static readonly ConcurrentDictionary<Type, PropertyInfo[]> Properties = new();

    private readonly StringBuilder _text = new();

    public Query Add(string name, object? value)
    {
        foreach (var (key, text) in Values(name, value))
            _text.Append(_text.Length == 0 ? '?' : '&').Append(Uri.EscapeDataString(key)).Append('=').Append(Uri.EscapeDataString(text));
        return this;
    }

    /// <summary>خصائص المرشح بأسمائها.</summary>
    public Query Add(object? filter) => Add("", filter);

    public override string ToString() => _text.ToString();

    /// <summary>قيمة داخل مسار العنوان.</summary>
    public static string Escape(object value) => Uri.EscapeDataString(ToText(value) ?? "");

    public static IEnumerable<(string Name, string Text)> Values(string name, object? value)
    {
        if (value is null)
            return [];
        if (ToText(value) is { } text)
            return [(name, text)];
        if (value is IEnumerable items)
            return items.Cast<object>().SelectMany((item, index) => ToText(item) is { } one ? [(name, one)] : Values($"{name}[{index}]", item));
        return Properties.GetOrAdd(value.GetType(), type => [.. type.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(p => p.CanWrite && p.GetIndexParameters().Length == 0)])
            .SelectMany(p => Values(name.Length == 0 ? p.Name : $"{name}.{p.Name}", p.GetValue(value)));
    }

    /// <summary>null لما ليس قيمة مفردة.</summary>
    private static string? ToText(object value) => value switch
    {
        string text => text,
        DateTime date => WallClock.ToText(date),
        bool flag => flag ? "true" : "false",
        Enum item => item.ToString(),
        TimeOnly time => time.ToString("O", CultureInfo.InvariantCulture),
        IFormattable number when value.GetType() is { IsPrimitive: true } || value is decimal or Guid => number.ToString(null, CultureInfo.InvariantCulture),
        _ => null
    };
}
