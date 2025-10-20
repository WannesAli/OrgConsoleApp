using OrgConsoleApp.Application.Interfaces;
using OrgConsoleApp.Application.Services;
using OrgConsoleApp.Domain;
using OrgConsoleApp.Infrastructure.Repositories;
using OrgConsoleApp.Presentation;

namespace OrgConsoleApp.Presentation;


public class OrgConsoleApplication
{
    private readonly OrgService _service;
    private readonly IOrgRepository _repository;

    public OrgConsoleApplication()
    {
        _repository = new OrgRepository();
        _service = new OrgService(_repository);
    }

    public void Run()
    {
        Console.WriteLine("\n=== Organigramme ===\n");

        // Créer la racine de l'organisation
        var rootId = CreateRootNode();

        Console.WriteLine("\nAjoute des nœuds (tape 'q' pour quitter).");
        while (true)
        {
            Console.Write("\nNom (q pour quitter) : ");
            var name = Console.ReadLine();
            if (string.Equals(name, "q", StringComparison.OrdinalIgnoreCase)) break;
            if (string.IsNullOrWhiteSpace(name)) 
            {
                Console.WriteLine("Nom vide, veuillez entrer un nom valide.");
                continue;
            }

            var parentId = SelectParent(rootId);

            try
            {
                var node = _service.AddNode(name!, parentId);
                Console.WriteLine($"OK: créé {node.Name} [{node.Id}]");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur: {ex.Message}");
            }

            Print();
        }
    }

    private void Print()
    {
        Console.WriteLine("\n--- Organigramme courant ---");
        OrgPrinter.PrintForest(_repository.GetRoots());
        Console.WriteLine("---------------------\n");
    }





    private Guid CreateRootNode()
    {
        Console.WriteLine("Vous devez d'abord créer la racine.");
        Console.WriteLine("Entrez le nom de la racine (ex: 'Directeur', etc.) : ");
        
        string rootName;
        do
        {
            rootName = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(rootName))
            {
                Console.WriteLine("Le nom de la racine ne peut pas être vide. Veuillez entrer un nom : ");
            }
        } while (string.IsNullOrWhiteSpace(rootName));
        
        var root = _service.AddNode(rootName);
        Console.WriteLine($"Racine créée: {root.Name} [{root.Id}]");
        Print();
        return root.Id;
    }


    private Guid? SelectParent(Guid rootId)
    {
        Console.WriteLine("Nœuds disponibles comme parents :");
        var allNodes = _service.GetAvailableParents().ToList();
        
        for (int i = 0; i < allNodes.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {allNodes[i].Name} [{allNodes[i].Id}]");
        }
        
        while (true)
        {
            Console.Write("ParentId (vide = racine) : ");
            var input = Console.ReadLine()?.Trim();
            
            // Si vide, retourner la racine
            if (string.IsNullOrWhiteSpace(input))
            {
                return rootId;
            }
            
            // Si c'est un GUID valide, le valider via le service
            if (Guid.TryParse(input, out var parentId))
            {
                if (_service.IsValidParentId(parentId))
                {
                    return parentId;
                }
                else
                {
                    Console.WriteLine("GUID introuvable dans la liste des nœuds.");
                }
            }
            else
            {
                Console.WriteLine("Format de GUID invalide.");
            }
        }
    }
}
