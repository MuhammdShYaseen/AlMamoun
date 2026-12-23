namespace AlMamoun.Domain.Restaurant.Setup;

/// <summary>أمر سريع على شاشة المطعم. الجدول: RestCommand000</summary>
/// <remarks>لا يوجد عمود GUID في هذا الجدول: المعرّف Id غير مخزّن فيه.</remarks>
public class RestaurantCommand : AggregateRoot
{
    public long Number { get; private set; }
    public Guid Department { get; private set; }
    public Guid User { get; private set; }
    public int Type { get; private set; }
    public int Command { get; private set; }
    public Guid TargetId { get; private set; }  // ID
    public decimal Value { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        long? number = null, Guid? department = null, Guid? user = null, int? type = null, int? command = null,
        Guid? targetId = null, decimal? value = null)
    {
        Number = number ?? Number;
        Department = department ?? Department;
        User = user ?? User;
        Type = type ?? Type;
        Command = command ?? Command;
        TargetId = targetId ?? TargetId;
        Value = value ?? Value;
    }
}
