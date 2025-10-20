namespace OrgConsoleApp.Domain;

/// <summary>
/// Représente un nœud dans l'organigramme
/// </summary>
public sealed class OrgNode
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; init; }
    public Guid? ParentId { get; internal set; }
    public List<OrgNode> Children { get; } = new();

    public OrgNode(string name, Guid? parentId = null)
    {
        Name = string.IsNullOrWhiteSpace(name) ? throw new ArgumentException("Name is required.", nameof(name)) : name.Trim();
        ParentId = parentId;
    }

    public override string ToString() => $"{Name} [{Id}]";
}
