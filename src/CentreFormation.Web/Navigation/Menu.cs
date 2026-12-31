using CentreFormation.Models;

namespace CentreFormation.Web.Navigation;

public record EntreeMenu(string Libelle, string Page);

/// <summary>
/// Menu affiché selon le rôle connecté.
/// Chaque user story ajoute ici le lien vers ses pages.
/// </summary>
public static class Menu
{
    private const string PageCatalogue = "/Catalogue/Index";

    private static readonly EntreeMenu[] Visiteur =
    [
        new("Catalogue", PageCatalogue),
        new("Se connecter", "/Connexion"),
        new("Créer un compte", "/CreerCompte")
    ];

    private static readonly Dictionary<Role, EntreeMenu[]> ParRole = new()
    {
        [Role.Stagiaire] =
        [
            new("Espace stagiaire", PageAccueil(Role.Stagiaire)),
            new("Catalogue", PageCatalogue)
        ],
        [Role.AgentAdministratif] = [new("Espace agent administratif", PageAccueil(Role.AgentAdministratif))],
        [Role.ResponsablePedagogique] =
        [
            new("Espace responsable pédagogique", PageAccueil(Role.ResponsablePedagogique)),
            new("Formations", "/ResponsablePedagogique/Formations/Index"),
            new("Salles", "/ResponsablePedagogique/Salles/Index"),
            new("Sessions", "/ResponsablePedagogique/Sessions/Index")
        ],
        [Role.Formateur] =
        [
            new("Espace formateur", PageAccueil(Role.Formateur)),
            new("Sessions proposées", "/Formateur/Propositions/Index")
        ],
        [Role.Administrateur] =
        [
            new("Espace administrateur", PageAccueil(Role.Administrateur)),
            new("Comptes", "/Administrateur/Comptes/Index")
        ]
    };

    public static string PageAccueil(Role role) => $"/{role}/Index";

    public static IReadOnlyList<EntreeMenu> GetEntrees(Role? role) =>
        role is null ? Visiteur : ParRole[role.Value];
}
