using CentreFormation.Business;
using CentreFormation.Web.Configuration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages.Administrateur.Comptes;

public class ModifierModel : PageModel
{
    private readonly ICompteService compteService;

    public ModifierModel(ICompteService compteService)
    {
        this.compteService = compteService;
    }

    [BindProperty(SupportsGet = true)]
    public int Id { get; set; }

    [BindProperty]
    public CompteFormulaire Formulaire { get; set; } = new();

    public IActionResult OnGet()
    {
        var compte = compteService.GetCompte(Id);
        if (compte is null)
        {
            return NotFound();
        }

        Formulaire = new CompteFormulaire
        {
            Nom = compte.Nom,
            Prenom = compte.Prenom,
            Email = compte.Email,
            Role = compte.Role
        };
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
            compteService.ModifierCompte(Formulaire.VersUtilisateur(Id));
        }
        catch (MetierException exception)
        {
            ModelState.AjouterErreurs(exception, nameof(Formulaire));
            return Page();
        }

        TempData["Message"] = "Le compte est modifié.";
        return RedirectToPage("Index");
    }
}
