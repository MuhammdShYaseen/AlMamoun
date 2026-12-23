namespace AlMamoun.Domain.Distribution.Surveys;

/// <summary>خيار لسؤال. الجدول: DistQuestChoices000</summary>
public class QuestionnaireChoice : AggregateRoot
{
    public int Number { get; private set; }
    public Guid ParentId { get; private set; }  // ParentGUID
    public string Choice { get; private set; } = string.Empty;

    private QuestionnaireChoice() { }

    public QuestionnaireChoice(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, string? choice = null)
    {
        Number = number ?? Number;
        Choice = Limit(choice, Choice, 250);
    }
}
