using OrgConsoleApp.Domain;

namespace OrgConsoleApp.Presentation;


public static class OrgPrinter
{
    public static void PrintForest(IEnumerable<OrgNode> roots)
    {
        var r = roots.OrderBy(n => n.Name, StringComparer.OrdinalIgnoreCase).ToList();
        if (r.Count == 0) { Console.WriteLine("(arbre vide)"); return; }

        for (int i = 0; i < r.Count; i++)
            PrintNode(r[i], "", i == r.Count - 1);
    }

    private static void PrintNode(OrgNode node, string prefix, bool isLast)
    {
        Console.WriteLine($"{prefix}{(isLast ? "└── " : "├── ")}{node.Name} [{node.Id}]");

        var childPrefix = prefix + (isLast ? "    " : "│   ");
        var children = node.Children
            .OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        for (int i = 0; i < children.Count; i++)
            PrintNode(children[i], childPrefix, i == children.Count - 1);
    }
}
