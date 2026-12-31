using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages;

/// <summary>Ferme la session de l'utilisateur. Le bouton est dans le menu.</summary>
[AllowAnonymous]
public class DeconnexionModel : PageModel
{
    public IActionResult OnGet()
    {
        return RedirectToPage("/Index");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await HttpContext.SignOutAsync();
        TempData["Message"] = "Vous êtes déconnecté.";
        return RedirectToPage("/Connexion");
    }
}
