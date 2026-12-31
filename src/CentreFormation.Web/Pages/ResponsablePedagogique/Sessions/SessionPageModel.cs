using CentreFormation.Business;
using CentreFormation.Models;
using CentreFormation.Web.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CentreFormation.Web.Pages.ResponsablePedagogique.Sessions;

/// <summary>Formulaire d'une session : listes de choix, ajout et retrait de séances, affichage des conflits.</summary>
public abstract class SessionPageModel : PageModel
{
    private readonly IFormationService formationService;
    private readonly ISalleService salleService;
    private readonly ICompteService compteService;

    protected SessionPageModel(
        ISessionService sessionService,
        IFormationService formationService,
        ISalleService salleService,
        ICompteService compteService)
    {
        SessionService = sessionService;
        this.formationService = formationService;
        this.salleService = salleService;
        this.compteService = compteService;
    }

    protected ISessionService SessionService { get; }

    [BindProperty]
    public SessionFormulaire Formulaire { get; set; } = new();

    public List<string> Conflits { get; } = [];

    public SelectList Formations { get; private set; } = null!;
    public SelectList Formateurs { get; private set; } = null!;
    public SelectList Salles { get; private set; } = null!;

    public IActionResult OnPostAjouterSeance()
    {
        // Le formulaire n'est pas encore enregistré : ses erreurs ne sont pas affichées.
        ModelState.Clear();
        Formulaire.Seances.Add(new SeanceFormulaire());
        return Afficher();
    }

    public IActionResult OnPostRetirerSeance(int index)
    {
        ModelState.Clear();
        if (index >= 0 && index < Formulaire.Seances.Count)
        {
            Formulaire.Seances.RemoveAt(index);
        }

        return Afficher();
    }

    protected IActionResult Afficher()
    {
        if (Formulaire.Seances.Count == 0)
        {
            Formulaire.Seances.Add(new SeanceFormulaire());
        }

        Formations = new SelectList(formationService.GetFormations(), nameof(Formation.Id), nameof(Formation.Titre));
        Formateurs = new SelectList(
            compteService.GetFormateurs().Select(formateur => new
            {
                formateur.Id,
                NomComplet = $"{formateur.Prenom} {formateur.Nom}"
            }), "Id", "NomComplet");
        Salles = new SelectList(
            salleService.GetSalles().Select(salle => new
            {
                salle.Id,
                Libelle = $"{salle.Nom} ({salle.Capacite} places)"
            }), "Id", "Libelle");
        return Page();
    }

    /// <summary>Exécute l'enregistrement et renvoie true s'il a réussi. Sinon, prépare les erreurs à afficher.</summary>
    protected bool Enregistrer(int id, Action<Session> operation)
    {
        if (!ModelState.IsValid)
        {
            return false;
        }

        Session session = Formulaire.VersSession(id);
        try
        {
            operation(session);
            return true;
        }
        catch (MetierException exception)
        {
            ModelState.AjouterErreurs(exception, nameof(Formulaire));
            if (exception is ConflitException conflit)
            {
                Conflits.AddRange(conflit.Conflits.SelectMany(seance => Decrire(seance, session)));
            }

            return false;
        }
    }

    private static IEnumerable<string> Decrire(Seance reservee, Session session)
    {
        string quand = $"du {reservee.Debut:dd/MM/yyyy HH:mm} au {reservee.Fin:dd/MM/yyyy HH:mm}";
        string titre = reservee.Session!.Formation.Titre;

        if (session.Seances.Any(seance => seance.Salle.Id == reservee.Salle.Id && seance.Chevauche(reservee)))
        {
            yield return $"La salle « {reservee.Salle.Nom} » est réservée {quand} pour la session « {titre} ».";
        }

        Utilisateur formateur = reservee.Session.Formateur;
        if (formateur.Id == session.Formateur.Id)
        {
            yield return $"{formateur.Prenom} {formateur.Nom} anime la session « {titre} » {quand}.";
        }
    }
}
