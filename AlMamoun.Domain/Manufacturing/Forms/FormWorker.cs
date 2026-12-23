namespace AlMamoun.Domain.Manufacturing.Forms;

/// <summary>عامل في عملية التصنيع. الجدول: ManWorker000</summary>
public class FormWorker : Entity
{
    public Guid WorkerId { get; private set; }  // WorkerGuid
    public decimal RequiredTime { get; private set; }  // ReqTime
    public decimal Cost { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurGuid
    public string Note { get; private set; } = string.Empty;
    public Guid ParentId { get; private set; }  // ParentGuid

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? workerId = null, decimal? requiredTime = null, decimal? cost = null, Guid? currencyId = null,
        string? note = null)
    {
        WorkerId = workerId ?? WorkerId;
        RequiredTime = requiredTime ?? RequiredTime;
        Cost = cost ?? Cost;
        CurrencyId = currencyId ?? CurrencyId;
        Note = Limit(note, Note, 250);
    }

    internal void AttachTo(Guid parentId)
    {
        ParentId = parentId;
    }
}
