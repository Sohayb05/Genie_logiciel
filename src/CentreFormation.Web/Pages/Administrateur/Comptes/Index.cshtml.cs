using CentreFormation.Business;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages.Administrateur.Comptes;

public class IndexModel : PageModel
{
    private readonly ICompteService compteService;

    public IndexModel(ICompteService compteService)
    {
        this.compteService = compteService;
    }

    public List<Utilisateur> Comptes { get; private set; } = [];

    public void OnGet() => Comptes = compteService.GetComptes();
}
