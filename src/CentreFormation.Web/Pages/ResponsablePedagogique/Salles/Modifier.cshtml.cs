using CentreFormation.Business;
using CentreFormation.Web.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages.ResponsablePedagogique.Salles;

public class ModifierModel : PageModel
{
    private readonly ISalleService salleService;

    public ModifierModel(ISalleService salleService)
    {
        this.salleService = salleService;
    }

    [BindProperty(SupportsGet = true)]
    public int Id { get; set; }

    [BindProperty]
    public SalleFormulaire Formulaire { get; set; } = new();

    public IActionResult OnGet()
    {
        var salle = salleService.GetSalle(Id);
        if (salle is null)
        {
            return NotFound();
        }

        Formulaire = SalleFormulaire.Depuis(salle);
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
            salleService.ModifierSalle(Formulaire.VersSalle(Id));
        }
        catch (MetierException exception)
        {
            ModelState.AjouterErreurs(exception, nameof(Formulaire));
            return Page();
        }

        TempData["Message"] = "La salle est modifiée.";
        return RedirectToPage("Index");
    }
}
