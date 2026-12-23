namespace AlMamoun.Domain.Distribution.Surveys;

/// <summary>سؤال في استبيان. الجدول: DistQuestQuestion000</summary>
public class QuestionnaireQuestion : Entity
{
    public int Number { get; private set; }
    public Guid ParentId { get; private set; }  // ParentGUID
    public string Text { get; private set; } = string.Empty;
    public int Type { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? text = null, int? type = null)
    {
        Text = Limit(text, Text, 250);
        Type = type ?? Type;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
