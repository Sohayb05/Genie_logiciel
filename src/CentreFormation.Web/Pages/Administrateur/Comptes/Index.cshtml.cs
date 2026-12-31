using CentreFormation.Business;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages.Administrateur.Comptes;

public class IndexModel : PageModel
{
    private readonly CompteService compteService = new CompteService();

    public List<Utilisateur> Comptes { get; private set; } = [];

    public void OnGet() => Comptes = compteService.GetComptes();
}
