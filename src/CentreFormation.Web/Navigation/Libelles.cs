using CentreFormation.Models;

namespace CentreFormation.Web.Navigation;

/// <summary>Textes français affichés pour les énumérations.</summary>
public static class Libelles
{
    public static string Libelle(this Role role) => role switch
    {
        Role.Stagiaire => "Stagiaire",
        Role.AgentAdministratif => "Agent administratif",
        Role.ResponsablePedagogique => "Responsable pédagogique",
        Role.Formateur => "Formateur",
        Role.Administrateur => "Administrateur",
        _ => throw new ArgumentOutOfRangeException(nameof(role))
    };

    public static string Libelle(this StatutSession statut) => statut switch
    {
        StatutSession.Proposee => "Proposée",
        StatutSession.Acceptee => "Acceptée",
        StatutSession.Refusee => "Refusée",
        StatutSession.Publiee => "Publiée",
        StatutSession.Terminee => "Terminée",
        _ => throw new ArgumentOutOfRangeException(nameof(statut))
    };
}
