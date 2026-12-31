using CentreFormation.Models;

namespace CentreFormation.Business;

public interface ISessionService
{
    List<Session> GetSessions();

    /// <summary>Renvoie la session avec ses séances, ou null si elle n'existe pas.</summary>
    Session? GetSession(int id);

    /// <summary>
    /// Renvoie une page des sessions publiées. Un numéro de page hors limites est ramené à la page la plus proche.
    /// </summary>
    PageCatalogue GetCatalogue(int page);

    /// <summary>Renvoie une session du catalogue avec ses séances, ou null si elle n'est pas publiée.</summary>
    Session? GetSessionPubliee(int id);

    /// <summary>Renvoie les sessions proposées à ce formateur, en attente de sa réponse.</summary>
    List<Session> GetPropositions(int formateurId);

    /// <summary>Enregistre la session au statut « Proposée » et renvoie son identifiant.</summary>
    /// <exception cref="ConflitException">La salle ou le formateur est déjà réservé (RG01).</exception>
    /// <exception cref="MetierException">Une valeur est invalide.</exception>
    int PlanifierSession(Session session);

    /// <summary>Modifie une session refusée et la propose à nouveau au formateur.</summary>
    /// <exception cref="ConflitException">La salle ou le formateur est déjà réservé (RG01).</exception>
    /// <exception cref="MetierException">Une valeur est invalide ou la session n'est pas refusée.</exception>
    void ModifierSession(Session session);

    /// <summary>Le formateur accepte ou refuse une session qui lui est proposée.</summary>
    /// <exception cref="AccesInterditException">La session est affectée à un autre formateur (ENF03).</exception>
    /// <exception cref="MetierException">La session n'est plus en attente de réponse.</exception>
    void RepondreProposition(int sessionId, int formateurId, bool accepte);

    /// <summary>Valide une session acceptée par le formateur et la publie au catalogue.</summary>
    /// <exception cref="MetierException">La session n'est pas au statut « Acceptée ».</exception>
    void PublierSession(int sessionId);

    /// <summary>Renvoie les séances qui occupent déjà la salle ou le formateur aux mêmes horaires.</summary>
    List<Seance> GetConflits(Session session);
}
