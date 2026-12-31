using CentreFormation.Business;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages.Administrateur.Comptes;

/// <summary>Demande une confirmation avant de désactiver un compte (ENF12).</summary>
public class DesactiverModel : PageModel
{
    private readonly ICompteService compteService;

    public DesactiverModel(ICompteService compteService)
    {
        this.compteService = compteService;
    }

    public Utilisateur Compte { get; private set; } = new();

    public IActionResult OnGet(int id)
    {
        var compte = compteService.GetCompte(id);
        if (compte is null)
        {
            return NotFound();
        }

        Compte = compte;
        return Page();
    }

    public IActionResult OnPost(int id)
    {
        if (compteService.GetCompte(id) is null)
        {
            return NotFound();
        }

        compteService.DesactiverCompte(id);
        TempData["Message"] = "Le compte est désactivé.";
        return RedirectToPage("Index");
    }
}
