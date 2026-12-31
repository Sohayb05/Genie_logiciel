using CentreFormation.Models;

namespace CentreFormation.Data;

public interface ISessionRepository
{
    /// <summary>Renvoie toutes les sessions, sans leurs séances.</summary>
    List<Session> GetAll();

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
}
