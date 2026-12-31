using System.ComponentModel.DataAnnotations;
using CentreFormation.Business;
using CentreFormation.Web.Configuration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages;

[AllowAnonymous]
public class CreerCompteModel : PageModel
{
    private readonly ICompteService compteService;

    public CreerCompteModel(ICompteService compteService)
    {
        this.compteService = compteService;
    }

    [BindProperty]
    public CompteStagiaireFormulaire Formulaire { get; set; } = new();

    public IActionResult OnGet() =>
        User.Identity?.IsAuthenticated == true ? RedirectToPage("/Index") : Page();

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            compteService.CreerCompteStagiaire(
                Formulaire.Nom, Formulaire.Prenom, Formulaire.Email, Formulaire.MotDePasse);
        }
        catch (MetierException exception)
        {
            ModelState.AjouterErreurs(exception, nameof(Formulaire));
            return Page();
        }

        TempData["Message"] = "Votre compte est créé. Vous pouvez vous connecter.";
        return RedirectToPage("/Connexion");
    }

    public class CompteStagiaireFormulaire
    {
        [Display(Name = "Nom")]
        [Required(ErrorMessage = "Saisissez votre nom.")]
        public string Nom { get; set; } = "";

        [Display(Name = "Prénom")]
        [Required(ErrorMessage = "Saisissez votre prénom.")]
        public string Prenom { get; set; } = "";

        [Display(Name = "Adresse e-mail")]
        [Required(ErrorMessage = "Saisissez votre adresse e-mail.")]
        public string Email { get; set; } = "";

        [Display(Name = "Mot de passe")]
        [Required(ErrorMessage = "Saisissez un mot de passe.")]
        [DataType(DataType.Password)]
        public string MotDePasse { get; set; } = "";
    }
}
