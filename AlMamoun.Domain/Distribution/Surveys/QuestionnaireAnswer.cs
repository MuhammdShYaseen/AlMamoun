namespace AlMamoun.Domain.Distribution.Surveys;

/// <summary>إجابة زبون. الجدول: DistQuestAnswers000</summary>
public class QuestionnaireAnswer : AggregateRoot
{
    public Guid QuestId { get; private set; }  // QuestGuid
    public Guid CustomerId { get; private set; }  // CustGuid
    public string Answer { get; private set; } = string.Empty;
    public Guid VisitId { get; private set; }  // VisitGuid

    private QuestionnaireAnswer() { }

    public QuestionnaireAnswer(Guid questId, Guid customerId, Guid visitId)
    {
        QuestId = NotEmpty(questId);
        CustomerId = NotEmpty(customerId);
        VisitId = NotEmpty(visitId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? answer = null)
    {
        Answer = Limit(answer, Answer, 250);
    }
}
