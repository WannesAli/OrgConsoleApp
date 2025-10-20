using OrgConsoleApp.Application.Interfaces;
using OrgConsoleApp.Domain;

namespace OrgConsoleApp.Application.Services;


public sealed class OrgService
{
    private readonly IOrgRepository _repo;
    
    public OrgService(IOrgRepository repo) => _repo = repo;

    /// <summary>
    /// Ajoute un nœud sous un parent
    /// Contraintes :
    /// - parentId doit pointer sur un nœud existant
    /// - nom unique parmi les frères
    /// </summary>
    public OrgNode AddNode(
        string name,
        Guid? parentId = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Le nom est requis.", nameof(name));

        OrgNode? parent = null;
        if (parentId is Guid pid)
        {
            parent = _repo.Get(pid) ?? throw new InvalidOperationException("Parent introuvable.");
        }

        // Nom unique parmi frères
        if (_repo.ExistsSiblingName(parentId, name))
            throw new InvalidOperationException("Un nœud avec ce nom existe déjà sous ce parent.");

        var node = new OrgNode(name, parentId);

        _repo.Add(node);

        return node;
    }


    public bool IsValidParentId(Guid? parentId)
    {
        if (parentId == null) return true; // null est valide (racine)
        
        var node = _repo.Get(parentId.Value);
        return node != null;
    }


    public IEnumerable<OrgNode> GetAvailableParents()
    {
        return _repo.GetRoots().SelectMany(GetAllNodesRecursively);
    }

    private IEnumerable<OrgNode> GetAllNodesRecursively(OrgNode node)
    {
        yield return node;
        foreach (var descendant in node.Children.SelectMany(GetAllNodesRecursively))
            yield return descendant;
    }
}
