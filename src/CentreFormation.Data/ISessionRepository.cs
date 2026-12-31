using CentreFormation.Models;

namespace CentreFormation.Data;

public interface ISessionRepository
{
    /// <summary>Renvoie toutes les sessions, sans leurs séances.</summary>
    List<Session> GetAll();

    /// <summary>Renvoie les sessions d'un formateur dans ce statut, avec leurs séances.</summary>
    List<Session> GetByFormateur(int formateurId, StatutSession statut);

    /// <summary>Renvoie une partie des sessions publiées, par date de début, sans leurs séances.</summary>
    List<Session> GetPubliees(int decalage, int nombre);

    int CompterPubliees();

    /// <summary>Renvoie la session avec ses séances, ou null si elle n'existe pas.</summary>
    Session? GetById(int id);

    /// <summary>
    /// Renvoie les séances des autres sessions qui occupent la même salle ou le même formateur
    /// aux mêmes horaires. Une session refusée ne réserve rien.
    /// </summary>
    List<Seance> GetSeancesEnConflit(Session session);

    /// <summary>Ajoute la session et ses séances dans une transaction, et renvoie son identifiant.</summary>
    /// <exception cref="ConflitReservationException">Une autre session vient de réserver la salle ou le formateur.</exception>
    int Insert(Session session);

    /// <summary>
    /// Remplace les valeurs et les séances d'une session refusée, et la repasse au statut « Proposée ».
    /// Renvoie false si la session n'est plus au statut « Refusée ».
    /// </summary>
    /// <exception cref="ConflitReservationException">Une autre session vient de réserver la salle ou le formateur.</exception>
    bool UpdateRefusee(Session session);

    /// <summary>
    /// Fait passer la session d'un statut à un autre. Renvoie false si elle n'est plus au statut attendu.
    /// </summary>
    bool UpdateStatut(int id, StatutSession attendu, StatutSession nouveau);
}
