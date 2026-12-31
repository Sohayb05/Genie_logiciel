using CentreFormation.Business;
using CentreFormation.Web.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages.ResponsablePedagogique.Formations;

public class ModifierModel : PageModel
{
    private readonly IFormationService formationService;

    public ModifierModel(IFormationService formationService)
    {
        this.formationService = formationService;
    }

    [BindProperty(SupportsGet = true)]
    public int Id { get; set; }

    [BindProperty]
    public FormationFormulaire Formulaire { get; set; } = new();

    public IActionResult OnGet()
    {
        var formation = formationService.GetFormation(Id);
        if (formation is null)
        {
            return NotFound();
        }

        Formulaire = FormationFormulaire.Depuis(formation);
        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            formationService.ModifierFormation(Formulaire.VersFormation(Id));
        }
        catch (MetierException exception)
        {
            ModelState.AjouterErreurs(exception, nameof(Formulaire));
            return Page();
        }

        TempData["Message"] = "La formation est modifiée.";
        return RedirectToPage("Index");
    }
}
