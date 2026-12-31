using System.Data.Common;
using CentreFormation.Business;
using CentreFormation.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages.Catalogue;

[AllowAnonymous]
public class DetailModel : PageModel
{
    private readonly SessionService sessionService = new SessionService();

    /// <summary>Vaut null si la base de données est inaccessible.</summary>
    public Session? Session { get; private set; }

    public IActionResult OnGet(int id)
    {
        try
        {
            Session = sessionService.GetSessionPubliee(id);
            return Session is null ? NotFound() : Page();
        }
        catch (DbException exception)
        {
            Console.WriteLine($"Lecture d'une session du catalogue impossible : {exception.Message}");
            Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            return Page();
        }
    }
}
