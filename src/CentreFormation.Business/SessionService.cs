using CentreFormation.Data;
using CentreFormation.Models;

namespace CentreFormation.Business;

public class SessionService : ISessionService
{
    private readonly ISessionRepository repository;
    private readonly IFormationRepository formationRepository;
    private readonly ISalleRepository salleRepository;
    private readonly IUtilisateurRepository utilisateurRepository;

    public SessionService(
        ISessionRepository repository,
        IFormationRepository formationRepository,
        ISalleRepository salleRepository,
        IUtilisateurRepository utilisateurRepository)
    {
        this.repository = repository;
        this.formationRepository = formationRepository;
        this.salleRepository = salleRepository;
        this.utilisateurRepository = utilisateurRepository;
    }

    public List<Session> GetSessions() => repository.GetAll();

    public List<Seance> GetConflits(Session session) => repository.GetSeancesEnConflit(session);

    public int PlanifierSession(Session session)
    {
        Controler(session);
        session.Statut = StatutSession.Proposee;

        List<Seance> conflits = GetConflits(session);
        if (conflits.Count > 0)
        {
            throw new ConflitException(conflits);
        }

        try
        {
            return repository.Insert(session);
        }
        catch (ConflitReservationException exception)
        {
            throw new ConflitException(exception.Conflits);
        }
    }

    /// <summary>Vérifie que la session est complète (RG02) et que ses dates sont cohérentes.</summary>
    private void Controler(Session session)
    {
        var erreurs = new List<ErreurMetier>();

        if (formationRepository.GetById(session.Formation.Id) is null)
        {
            erreurs.Add(new ErreurMetier("FormationId", "Choisissez une formation de la liste."));
        }

        if (utilisateurRepository.GetById(session.Formateur.Id) is not { Role: Role.Formateur, Actif: true })
        {
            erreurs.Add(new ErreurMetier("FormateurId", "Choisissez un formateur de la liste."));
        }

        if (session.DateFin.Date < session.DateDebut.Date)
        {
            erreurs.Add(new ErreurMetier("DateFin", "La date de fin ne peut pas être avant la date de début."));
        }

        if (session.NbPlaces <= 0)
        {
            erreurs.Add(new ErreurMetier("NbPlaces", "Le nombre de places doit être supérieur à 0."));
        }

        Controles.Tarif(erreurs, session.Tarif);
        ControlerSeances(erreurs, session);
        Controles.Refuser(erreurs);
    }

    private void ControlerSeances(List<ErreurMetier> erreurs, Session session)
    {
        if (session.Seances.Count == 0)
        {
            erreurs.Add(new ErreurMetier(null, "La session doit avoir au moins une séance."));
        }

        HashSet<int> salles = [.. salleRepository.GetAll().Select(salle => salle.Id)];
        for (int i = 0; i < session.Seances.Count; i++)
        {
            Seance seance = session.Seances[i];
            if (!salles.Contains(seance.Salle.Id))
            {
                erreurs.Add(new ErreurMetier($"Seances[{i}].SalleId", "Choisissez une salle de la liste."));
            }

            if (seance.Fin <= seance.Debut)
            {
                erreurs.Add(new ErreurMetier($"Seances[{i}].Fin", "La fin de la séance doit être après son début."));
            }
            else if (seance.Debut.Date < session.DateDebut.Date || seance.Fin.Date > session.DateFin.Date)
            {
                erreurs.Add(new ErreurMetier($"Seances[{i}].Debut",
                    "La séance doit avoir lieu entre les dates de début et de fin de la session."));
            }
            else if (session.Seances.Take(i).Any(seance.Chevauche))
            {
                // Le formateur ne peut pas animer deux séances en même temps (RG01).
                erreurs.Add(new ErreurMetier($"Seances[{i}].Debut",
                    "Cette séance a lieu en même temps qu'une autre séance de la session."));
            }
        }
    }
}
