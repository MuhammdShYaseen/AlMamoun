using AlMamoun.Domain.Security;

namespace AlMamoun.Application.Security;

/// <summary>مستخدم أو دور كما يلزم لمعرفة من يتبع من.</summary>
public sealed record UserNode(Guid Id, int Type, string Name, bool IsAdmin);

/// <summary>
/// المستخدمون وأدوارهم في الذاكرة. الدور قد يتبع أدواراً أخرى ويأخذ صلاحياتها، والمدير من كان مديراً بنفسه أو عبر أحد أدواره.
/// المصدر: fnGetUserRolesList و prcUser_RebuildSecurityTable.
/// </summary>
public sealed class UserTree(IEnumerable<UserNode> nodes, IEnumerable<(Guid Child, Guid Role)> links)
{
    private readonly Dictionary<Guid, UserNode> _nodes = nodes.ToDictionary(n => n.Id);
    private readonly Dictionary<Guid, List<Guid>> _roles = links.GroupBy(l => l.Child).ToDictionary(g => g.Key, g => g.Select(l => l.Role).Distinct().ToList());

    public IEnumerable<UserNode> Roles => _nodes.Values.Where(n => n.Type == User.RoleType);

    /// <summary>كل المدراء من المستخدمين.</summary>
    public IEnumerable<UserNode> Admins => _nodes.Values.Where(n => n.Type == User.UserType && IsAdmin(n.Id));

    public UserNode? Find(Guid id) => _nodes.GetValueOrDefault(id);

    /// <summary>الأدوار المسندة مباشرة. الرابط إلى دور محذوف يُهمل.</summary>
    public IEnumerable<UserNode> DirectRolesOf(Guid id) =>
        _roles.GetValueOrDefault(id, []).Select(_nodes.GetValueOrDefault).OfType<UserNode>().Where(n => n.Type == User.RoleType).OrderBy(n => n.Name);

    /// <summary>كل الأدوار، ومعها ما تتبعه. يحتوي الدور نفسه إذا كان يتبع نفسه.</summary>
    public HashSet<Guid> AllRolesOf(Guid id)
    {
        var found = new HashSet<Guid>();
        var next = new Stack<Guid>([id]);
        while (next.TryPop(out var current))
            foreach (var role in DirectRolesOf(current).Where(r => found.Add(r.Id)))
                next.Push(role.Id);
        return found;
    }

    public bool IsAdmin(Guid id) => _nodes.TryGetValue(id, out var node) && (node.IsAdmin || AllRolesOf(id).Any(r => _nodes[r].IsAdmin));

    /// <summary>من أُسند إليهم الدور مباشرة، مستخدمين وأدواراً.</summary>
    public IEnumerable<UserNode> ChildrenOf(Guid roleId) =>
        _nodes.Values.Where(n => _roles.GetValueOrDefault(n.Id)?.Contains(roleId) == true).OrderBy(n => n.Name);

    /// <summary>كل من تصل إليه صلاحيات الدور.</summary>
    public IEnumerable<Guid> AllUnder(Guid roleId) => _nodes.Keys.Where(id => AllRolesOf(id).Contains(roleId));

    public void Set(UserNode node) => _nodes[node.Id] = node;
    public void SetRoles(Guid id, IEnumerable<Guid> roleIds) => _roles[id] = [.. roleIds];
    public void Remove(Guid id) => _nodes.Remove(id);
}
