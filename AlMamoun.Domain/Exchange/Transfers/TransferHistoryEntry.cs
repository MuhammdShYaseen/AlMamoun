namespace AlMamoun.Domain.Exchange.Transfers;

/// <summary>إجراء على حوالة. الجدول: TrnVoucherProc000</summary>
public class TransferHistoryEntry : Entity
{
    public int Number { get; private set; }
    public Guid VoucherId { get; private set; }  // VoucherGuid
    public Guid Branch { get; private set; }
    public DateTime DateTime { get; private set; } = NoDate;
    public TransferState StateBefore { get; private set; }
    public TransferState StateAfter { get; private set; }
    public TransferProcess ProcType { get; private set; }
    public Guid Object { get; private set; }
    public int ObjectType { get; private set; }
    public Guid UserId { get; private set; }  // UserGuid
    public Guid CenterId { get; private set; }  // CenterGuid

    private TransferHistoryEntry() { }

    public TransferHistoryEntry(
        Guid? branch = null, DateTime? dateTime = null, TransferState? stateBefore = null,
        TransferState? stateAfter = null, TransferProcess? procType = null, Guid? @object = null,
        int? objectType = null, Guid? userId = null, Guid? centerId = null)
    {
        Branch = branch ?? Branch;
        DateTime = dateTime ?? DateTime;
        StateBefore = stateBefore ?? StateBefore;
        StateAfter = stateAfter ?? StateAfter;
        ProcType = procType ?? ProcType;
        Object = @object ?? Object;
        ObjectType = objectType ?? ObjectType;
        UserId = userId ?? UserId;
        CenterId = centerId ?? CenterId;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        VoucherId = parentId;
        Number = number;
    }
}
