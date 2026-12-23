namespace AlMamoun.Domain.Distribution.Visits;

/// <summary>قالب مواد. الجدول: DistMatTemplates000</summary>
public class MaterialTemplate : AggregateRoot
{
    public int Number { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public Guid GroupId { get; private set; }  // GroupGuid

    private MaterialTemplate() { }

    public MaterialTemplate(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, string? name = null, Guid? groupId = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 250);
        GroupId = groupId ?? GroupId;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0602", Messages.MaterialTemplateInUse);
}
