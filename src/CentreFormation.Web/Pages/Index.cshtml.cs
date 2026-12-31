using CentreFormation.Models;
using CentreFormation.Web.Navigation;
using CentreFormation.Web.Securite;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages;

/// <summary>Envoie l'utilisateur connecté vers l'accueil de son rôle.</summary>
public class IndexModel : PageModel
{
    public IActionResult OnGet() =>
        User.GetRole() is Role role
            ? RedirectToPage(Menu.PageAccueil(role))
            : RedirectToPage("/Connexion");
}
