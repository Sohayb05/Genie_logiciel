using CentreFormation.Business;
using CentreFormation.Models;
using CentreFormation.Web.Securite;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages.Formateur.Propositions;

public class IndexModel : PageModel
{
    private readonly ISessionService sessionService;

    public IndexModel(ISessionService sessionService)
    {
        this.sessionService = sessionService;
    }

    public List<Session> Propositions { get; private set; } = [];

    // Le dossier Formateur exige une connexion : l'identifiant est toujours présent.
    private int FormateurId => User.GetId()!.Value;

    public void OnGet() => Propositions = sessionService.GetPropositions(FormateurId);

    public IActionResult OnPostRepondre(int id, bool? accepte)
    {
        if (accepte is null)
        {
            return RedirectToPage();
        }

        try
        {
            sessionService.RepondreProposition(id, FormateurId, accepte.Value);
        }
        catch (AccesInterditException)
        {
            return Forbid();
        }
        catch (MetierException exception)
        {
            ModelState.AddModelError("", exception.Message);
            OnGet();
            return Page();
        }

        TempData["Message"] = accepte.Value ? "Vous avez accepté la session." : "Vous avez refusé la session.";
        return RedirectToPage();
    }
}
