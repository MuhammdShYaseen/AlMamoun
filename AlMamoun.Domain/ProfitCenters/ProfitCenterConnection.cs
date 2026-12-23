namespace AlMamoun.Domain.ProfitCenters;

/// <summary>بيانات اتصال مركز الربحية. الجدول: PFCConnection000</summary>
public class ProfitCenterConnection : AggregateRoot
{
    public Guid ParentId { get; private set; }  // ParentGuid
    public string ServerAddress { get; private set; } = string.Empty;
    public string DatabaseName { get; private set; } = string.Empty;
    public int AuthType { get; private set; }
    public string UserName { get; private set; } = string.Empty;
    public string UserPassword { get; private set; } = string.Empty;
    public string AmUserName { get; private set; } = string.Empty;
    public string AmUserPassword { get; private set; } = string.Empty;

    private ProfitCenterConnection() { }

    public ProfitCenterConnection(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? serverAddress = null, string? databaseName = null, int? authType = null, string? userName = null,
        string? userPassword = null, string? amUserName = null, string? amUserPassword = null)
    {
        ServerAddress = Limit(serverAddress, ServerAddress, 500);
        DatabaseName = Limit(databaseName, DatabaseName, 250);
        AuthType = authType ?? AuthType;
        UserName = Limit(userName, UserName, 250);
        UserPassword = Limit(userPassword, UserPassword, 250);
        AmUserName = Limit(amUserName, AmUserName, 250);
        AmUserPassword = Limit(amUserPassword, AmUserPassword, 250);
    }
}
