using OrgConsoleApp.Application.Interfaces;
using OrgConsoleApp.Domain;

namespace OrgConsoleApp.Infrastructure.Repositories;

/// <summary>
/// Implémentation en mémoire du repository pour les nodes d'organigramme (db in memory)
/// </summary>
public sealed class OrgRepository : IOrgRepository
{
    private readonly Dictionary<Guid, OrgNode> _nodes = new();

    public OrgNode? Get(Guid id) => _nodes.TryGetValue(id, out var n) ? n : null;

    public IEnumerable<OrgNode> GetRoots() =>
        _nodes.Values.Where(n => n.ParentId is null).OrderBy(n => n.Name, StringComparer.OrdinalIgnoreCase);

    public IEnumerable<OrgNode> GetChildren(Guid? parentId) =>
        _nodes.Values.Where(n => n.ParentId == parentId).OrderBy(n => n.Name, StringComparer.OrdinalIgnoreCase);

    public void Add(OrgNode node)
    {
        _nodes.Add(node.Id, node);
        if (node.ParentId is Guid pid && _nodes.TryGetValue(pid, out var parent))
        {
            parent.Children.Add(node);
        }
    }

    public bool ExistsSiblingName(Guid? parentId, string name) =>
        _nodes.Values.Any(n => n.ParentId == parentId && string.Equals(n.Name, name, StringComparison.OrdinalIgnoreCase));
}
