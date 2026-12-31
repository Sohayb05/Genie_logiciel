using CentreFormation.Business;
using CentreFormation.Web.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages.Administrateur.Comptes;

public class CreerModel : PageModel
{
    private readonly CompteService compteService = new CompteService();

    [BindProperty]
    public CreationCompteFormulaire Formulaire { get; set; } = new();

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
            compteService.CreerCompte(Formulaire.VersUtilisateur(), Formulaire.MotDePasse);
        }
        catch (MetierException exception)
        {
            ModelState.AjouterErreurs(exception, nameof(Formulaire));
            return Page();
        }

        TempData["Message"] = "Le compte est créé.";
        return RedirectToPage("Index");
    }
}
