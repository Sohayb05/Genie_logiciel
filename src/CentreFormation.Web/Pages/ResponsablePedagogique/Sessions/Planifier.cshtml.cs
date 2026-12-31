using CentreFormation.Business;
using Microsoft.AspNetCore.Mvc;

namespace CentreFormation.Web.Pages.ResponsablePedagogique.Sessions;

public class PlanifierModel : SessionPageModel
{
    public PlanifierModel(
        ISessionService sessionService,
        IFormationService formationService,
        ISalleService salleService,
        ICompteService compteService)
        : base(sessionService, formationService, salleService, compteService)
    {
    }

    public IActionResult OnGet() => Afficher();

    public IActionResult OnPost()
    {
        if (!Enregistrer(0, session => SessionService.PlanifierSession(session)))
        {
            return Afficher();
        }

        TempData["Message"] = "La session est enregistrée et proposée au formateur.";
        return RedirectToPage("Index");
    }
}
