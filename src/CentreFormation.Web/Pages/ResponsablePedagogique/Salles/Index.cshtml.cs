using CentreFormation.Business;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages.ResponsablePedagogique.Salles;

public class IndexModel : PageModel
{
    private readonly ISalleService salleService;

    public IndexModel(ISalleService salleService)
    {
        this.salleService = salleService;
    }

    public List<Salle> Salles { get; private set; } = [];

    public void OnGet() => Salles = salleService.GetSalles();
}
