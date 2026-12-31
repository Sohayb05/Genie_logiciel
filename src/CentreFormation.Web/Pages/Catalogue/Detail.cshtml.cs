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
    private readonly ISessionService sessionService;
    private readonly ILogger<DetailModel> logger;

    public DetailModel(ISessionService sessionService, ILogger<DetailModel> logger)
    {
        this.sessionService = sessionService;
        this.logger = logger;
    }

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
            logger.LogError(exception, "Lecture d'une session du catalogue impossible.");
            Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
            return Page();
        }
    }
}
