using CentreFormation.Business;
using CentreFormation.Web.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages.ResponsablePedagogique.Salles;

public class CreerModel : PageModel
{
    private readonly ISalleService salleService;

    public CreerModel(ISalleService salleService)
    {
        this.salleService = salleService;
    }

    [BindProperty]
    public SalleFormulaire Formulaire { get; set; } = new();

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            salleService.AjouterSalle(Formulaire.VersSalle());
        }
        catch (MetierException exception)
        {
            ModelState.AjouterErreurs(exception, nameof(Formulaire));
            return Page();
        }

        TempData["Message"] = "La salle est enregistrée.";
        return RedirectToPage("Index");
    }
}
