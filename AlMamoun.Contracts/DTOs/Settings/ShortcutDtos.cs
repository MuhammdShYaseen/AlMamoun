namespace AlMamoun.Contracts.DTOs.Settings;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record ShortcutRequest
{
    /// <summary>الشاشة التي يعمل فيها الاختصار، والصفر للقوائم الرئيسية.</summary>
    public int? Type { get; init; }
    /// <summary>المفتاح مع Ctrl و Shift و Alt في رقم واحد. لا يتكرر في الشاشة نفسها.</summary>
    public long? Key { get; init; }
    public string? Text { get; init; }
    /// <summary>رقم الأمر في القوائم.</summary>
    public int? MenuCommand { get; init; }
    public long? CommandParameter { get; init; }
    /// <summary>النمط أو التقرير الذي يفتحه الأمر.</summary>
    public Guid? CommandId { get; init; }
}

public sealed record ShortcutResponse(
    Guid Id, int Number, int Type, long Key, string Text, int MenuCommand, long CommandParameter, Guid CommandId);
