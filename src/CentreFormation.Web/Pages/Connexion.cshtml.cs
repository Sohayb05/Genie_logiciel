using System.ComponentModel.DataAnnotations;
using CentreFormation.Business;
using CentreFormation.Web.Navigation;
using CentreFormation.Web.Securite;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages;

[AllowAnonymous]
public class ConnexionModel : PageModel
{
    private readonly ICompteService compteService;

    public ConnexionModel(ICompteService compteService)
    {
        this.compteService = compteService;
    }

    [BindProperty]
    [Display(Name = "Adresse e-mail")]
    [Required(ErrorMessage = "Saisissez votre adresse e-mail.")]
    [EmailAddress(ErrorMessage = "Cette adresse e-mail n'est pas valide.")]
    public string Email { get; set; } = "";

    [BindProperty]
    [Display(Name = "Mot de passe")]
    [Required(ErrorMessage = "Saisissez votre mot de passe.")]
    [DataType(DataType.Password)]
    public string MotDePasse { get; set; } = "";

    /// <summary>Page demandée avant la connexion.</summary>
    [BindProperty(SupportsGet = true)]
    public string? Retour { get; set; }

    public IActionResult OnGet() =>
        User.Identity?.IsAuthenticated == true ? RedirectToPage("/Index") : Page();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var utilisateur = compteService.Authentifier(Email, MotDePasse);
        if (utilisateur is null)
        {
            ModelState.AddModelError("", "E-mail ou mot de passe incorrect.");
            return Page();
        }

        await HttpContext.SignInAsync(SecuriteExtensions.CreerPrincipal(utilisateur));

        // Seule une adresse de l'application est acceptée, jamais un site externe.
        return Url.IsLocalUrl(Retour)
            ? LocalRedirect(Retour)
            : RedirectToPage(Menu.PageAccueil(utilisateur.Role));
    }
}
