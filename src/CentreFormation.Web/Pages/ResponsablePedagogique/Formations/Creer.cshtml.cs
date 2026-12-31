using CentreFormation.Business;
using CentreFormation.Web.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages.ResponsablePedagogique.Formations;

public class CreerModel : PageModel
{
    private readonly IFormationService formationService;

    public CreerModel(IFormationService formationService)
    {
        this.formationService = formationService;
    }

    [BindProperty]
    public FormationFormulaire Formulaire { get; set; } = new();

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
            formationService.AjouterFormation(Formulaire.VersFormation());
        }
        catch (MetierException exception)
        {
            ModelState.AjouterErreurs(exception, nameof(Formulaire));
            return Page();
        }

        TempData["Message"] = "La formation est enregistrée.";
        return RedirectToPage("Index");
    }
}
