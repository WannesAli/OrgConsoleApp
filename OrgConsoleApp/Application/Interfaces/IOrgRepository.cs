using OrgConsoleApp.Domain;

namespace OrgConsoleApp.Application.Interfaces;
public interface IOrgRepository
{
    OrgNode? Get(Guid id);
    IEnumerable<OrgNode> GetRoots();
    IEnumerable<OrgNode> GetChildren(Guid? parentId);
    void Add(OrgNode node);
    bool ExistsSiblingName(Guid? parentId, string name);
}
