using System.Data.Common;
using CentreFormation.Business;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages.Catalogue;

[AllowAnonymous]
public class IndexModel : PageModel
{
    private readonly SessionService sessionService = new SessionService();

    /// <summary>Vaut null si la base de données est inaccessible.</summary>
    public PageCatalogue? Catalogue { get; private set; }

    public void OnGet(int numero = 1)
    {
        try
        {
            Catalogue = sessionService.GetCatalogue(numero);
        }
        catch (DbException exception)
        {
            Console.WriteLine($"Lecture du catalogue impossible : {exception.Message}");
            Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        }
    }
}
