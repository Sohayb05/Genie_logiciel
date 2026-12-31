using CentreFormation.Business;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages.ResponsablePedagogique.Salles;

public class IndexModel : PageModel
{
    private readonly SalleService salleService = new SalleService();

    public List<Salle> Salles { get; private set; } = [];

    public void OnGet() => Salles = salleService.GetSalles();
}
