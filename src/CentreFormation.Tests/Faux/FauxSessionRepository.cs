using CentreFormation.Data;
using CentreFormation.Models;

namespace CentreFormation.Tests.Faux;

/// <summary>Reproduit en mémoire la recherche de conflits faite en SQL.</summary>
internal sealed class FauxSessionRepository : ISessionRepository
{
    public List<Session> Sessions { get; } = [];

    /// <summary>Simule une réservation faite par une autre personne juste après le contrôle du service.</summary>
    public Seance? ReserveeEntreTemps { get; set; }

    public List<Session> GetAll() => Sessions;

    public Session? GetById(int id) => Sessions.Find(session => session.Id == id);

    public List<Seance> GetSeancesEnConflit(Session session) =>
    [
        .. from autre in Sessions
           where autre.Id != session.Id && autre.Statut != StatutSession.Refusee
           from seance in autre.Seances
           where session.Seances.Any(s => s.Chevauche(seance)
               && (s.Salle.Id == seance.Salle.Id || autre.Formateur.Id == session.Formateur.Id))
           select seance
    ];

    public int Insert(Session session)
    {
        if (ReserveeEntreTemps is not null)
        {
            throw new ConflitReservationException([ReserveeEntreTemps]);
        }

        session.Id = Sessions.Count + 1;
        Sessions.Add(session);
        return session.Id;
    }
}
