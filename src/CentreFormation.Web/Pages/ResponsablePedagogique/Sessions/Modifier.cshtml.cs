using CentreFormation.Business;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;

namespace CentreFormation.Web.Pages.ResponsablePedagogique.Sessions;

/// <summary>Le responsable modifie une session refusée par le formateur, puis la propose à nouveau.</summary>
public class ModifierModel : SessionPageModel
{
    public ModifierModel(
        ISessionService sessionService,
        IFormationService formationService,
        ISalleService salleService,
        ICompteService compteService)
        : base(sessionService, formationService, salleService, compteService)
    {
    }

    public IActionResult OnGet(int id)
    {
        if (SessionService.GetSession(id) is not { Statut: StatutSession.Refusee } session)
        {
            return NotFound();
        }

        Formulaire = SessionFormulaire.Depuis(session);
        return Afficher();
    }

    public IActionResult OnPost(int id)
    {
        if (!Enregistrer(id, SessionService.ModifierSession))
        {
            return Afficher();
        }

        TempData["Message"] = "La session est modifiée et proposée au formateur.";
        return RedirectToPage("Index");
    }
}
