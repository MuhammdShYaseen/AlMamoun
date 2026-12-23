namespace AlMamoun.Domain.Distribution.Surveys;

/// <summary>استبيان. الجدول: DistQuestionnaire000</summary>
public class Questionnaire : AggregateRoot
{
    public int Number { get; private set; }
    public DateTime StartDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public int Security { get; private set; }

    private Questionnaire() { }

    public Questionnaire(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, DateTime? startDate = null, DateTime? endDate = null, string? code = null,
        string? name = null, int? security = null)
    {
        Number = number ?? Number;
        StartDate = startDate ?? StartDate;
        EndDate = endDate ?? EndDate;
        Code = Limit(code, Code, 100);
        Name = NotBlank(name, Name, 250);
        Security = security ?? Security;
    }

    private readonly List<QuestionnaireQuestion> _questions = [];

    public IReadOnlyList<QuestionnaireQuestion> Questions => _questions;

    public void AddQuestion(QuestionnaireQuestion question)
    {
        question.AttachTo(Id, _questions.Count == 0 ? 1 : _questions.Max(x => x.Number) + 1);
        _questions.Add(question);
    }

    public void RemoveQuestion(Guid id) => _questions.RemoveAll(x => x.Id == id);
}
