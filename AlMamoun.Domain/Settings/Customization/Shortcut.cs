namespace AlMamoun.Domain.Settings.Customization;

/// <summary>اختصار لوحة مفاتيح ينفّذ أمراً من القوائم. الجدول: sh000. مشترك بين كل المستخدمين.</summary>
public class Shortcut : AggregateRoot
{
    public int Number { get; private set; }

    /// <summary>الشاشة التي يعمل فيها الاختصار، والصفر للقوائم الرئيسية.</summary>
    public int Type { get; private set; }

    /// <summary>المفتاح مع Ctrl و Shift و Alt في رقم واحد، كما يرسله ويندوز.</summary>
    public long Key { get; private set; }

    public string Text { get; private set; } = string.Empty;

    /// <summary>رقم الأمر في القوائم.</summary>
    public int MenuCommand { get; private set; }  // Cmd16

    public long CommandParameter { get; private set; }  // Cmd32

    /// <summary>النمط أو التقرير الذي يفتحه الأمر.</summary>
    public Guid CommandId { get; private set; }  // CmdGuid

    private Shortcut() { }

    public Shortcut(int number, int type, long key, int menuCommand = 0, long commandParameter = 0, Guid commandId = default)
    {
        Number = number;
        Set(type, key, menuCommand, commandParameter, commandId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? type = null, long? key = null, string? text = null, int? menuCommand = null, long? commandParameter = null, Guid? commandId = null)
    {
        Text = Limit(text, Text, 250);
        Set(type ?? Type, key ?? Key, menuCommand ?? MenuCommand, commandParameter ?? CommandParameter, commandId ?? CommandId);
    }

    private void Set(int type, long key, int menuCommand, long commandParameter, Guid commandId)
    {
        Ensure(key != 0, "Required", Messages.ValueRequired, nameof(key));
        Ensure(menuCommand != 0 || commandParameter != 0 || commandId != Guid.Empty, "ShortcutCommand", Messages.ShortcutCommandRequired);
        Type = type;
        Key = key;
        MenuCommand = menuCommand;
        CommandParameter = commandParameter;
        CommandId = commandId;
    }
}
