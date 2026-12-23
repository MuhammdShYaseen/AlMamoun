namespace AlMamoun.Domain.Restaurant.Setup;

/// <summary>إعداد محطة المطعم. الجدول: RestConfig000</summary>
public class RestaurantStation : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public string HostName { get; private set; } = string.Empty;
    public Guid UserId { get; private set; }  // UserGuid
    public Guid DeliveryBillType { get; private set; }
    public Guid OuterBillType { get; private set; }
    public Guid TableBillType { get; private set; }
    public Guid OutBillType { get; private set; }
    public Guid InputBillType { get; private set; }
    public Guid OutBillAccount { get; private set; }  // OutBillAcc
    public Guid InputBillAccount { get; private set; }  // InputBillAcc
    public string MediatorAccountName { get; private set; } = string.Empty;  // MediatorAccName
    public string ZeroCashAccountName { get; private set; } = string.Empty;  // ZeroCashAccName
    public string AdjustAccountName { get; private set; } = string.Empty;  // AdjustAccName
    public Guid MediatorAccountId { get; private set; }  // MediatorAccID
    public Guid ZeroCashAccountId { get; private set; }  // ZeroCashAccID
    public Guid AdjustAccountId { get; private set; }  // AdjustAccID
    public Guid EarnReceiveAccountId { get; private set; }  // EarnReceiveAccID
    public Guid EarnRetrieveAccountId { get; private set; }  // EarnRetrieveAccID
    public Guid BranchId { get; private set; }  // BranchID
    public string Password { get; private set; } = string.Empty;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? hostName = null, Guid? userId = null, Guid? deliveryBillType = null,
        Guid? outerBillType = null, Guid? tableBillType = null, Guid? outBillType = null, Guid? inputBillType = null,
        Guid? outBillAccount = null, Guid? inputBillAccount = null, string? mediatorAccountName = null,
        string? zeroCashAccountName = null, string? adjustAccountName = null, Guid? mediatorAccountId = null,
        Guid? zeroCashAccountId = null, Guid? adjustAccountId = null, Guid? earnReceiveAccountId = null,
        Guid? earnRetrieveAccountId = null, Guid? branchId = null, string? password = null)
    {
        Number = number ?? Number;
        HostName = Limit(hostName, HostName, 250);
        UserId = userId ?? UserId;
        DeliveryBillType = deliveryBillType ?? DeliveryBillType;
        OuterBillType = outerBillType ?? OuterBillType;
        TableBillType = tableBillType ?? TableBillType;
        OutBillType = outBillType ?? OutBillType;
        InputBillType = inputBillType ?? InputBillType;
        OutBillAccount = outBillAccount ?? OutBillAccount;
        InputBillAccount = inputBillAccount ?? InputBillAccount;
        MediatorAccountName = Limit(mediatorAccountName, MediatorAccountName, 250);
        ZeroCashAccountName = Limit(zeroCashAccountName, ZeroCashAccountName, 250);
        AdjustAccountName = Limit(adjustAccountName, AdjustAccountName, 250);
        MediatorAccountId = mediatorAccountId ?? MediatorAccountId;
        ZeroCashAccountId = zeroCashAccountId ?? ZeroCashAccountId;
        AdjustAccountId = adjustAccountId ?? AdjustAccountId;
        EarnReceiveAccountId = earnReceiveAccountId ?? EarnReceiveAccountId;
        EarnRetrieveAccountId = earnRetrieveAccountId ?? EarnRetrieveAccountId;
        BranchId = branchId ?? BranchId;
        Password = Limit(password, Password, 250);
    }
}
