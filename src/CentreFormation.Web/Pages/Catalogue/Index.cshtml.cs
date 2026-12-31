using System.Data.Common;
using CentreFormation.Business;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages.Catalogue;

[AllowAnonymous]
public class IndexModel : PageModel
{
    private readonly ISessionService sessionService;
    private readonly ILogger<IndexModel> logger;

    public IndexModel(ISessionService sessionService, ILogger<IndexModel> logger)
    {
        this.sessionService = sessionService;
        this.logger = logger;
    }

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
            logger.LogError(exception, "Lecture du catalogue impossible.");
            Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
        }
    }
}
