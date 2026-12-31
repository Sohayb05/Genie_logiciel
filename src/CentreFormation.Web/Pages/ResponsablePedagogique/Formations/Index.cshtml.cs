using CentreFormation.Business;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages.ResponsablePedagogique.Formations;

public class IndexModel : PageModel
{
    private readonly IFormationService formationService;

    public IndexModel(IFormationService formationService)
    {
        this.formationService = formationService;
    }

    public List<Formation> Formations { get; private set; } = [];

    public void OnGet() => Formations = formationService.GetFormations();
}
