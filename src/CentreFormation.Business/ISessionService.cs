using CentreFormation.Models;

namespace CentreFormation.Business;

public interface ISessionService
{
    List<Session> GetSessions();

    /// <summary>Enregistre la session au statut « Proposée » et renvoie son identifiant.</summary>
    /// <exception cref="ConflitException">La salle ou le formateur est déjà réservé (RG01).</exception>
    /// <exception cref="MetierException">Une valeur est invalide.</exception>
    int PlanifierSession(Session session);

    /// <summary>Renvoie les séances qui occupent déjà la salle ou le formateur aux mêmes horaires.</summary>
    List<Seance> GetConflits(Session session);
}
