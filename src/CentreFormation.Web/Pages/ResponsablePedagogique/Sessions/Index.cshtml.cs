using CentreFormation.Business;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages.ResponsablePedagogique.Sessions;

public class IndexModel : PageModel
{
    private readonly SessionService sessionService = new SessionService();

    public List<Session> Sessions { get; private set; } = [];

    public void OnGet() => Sessions = sessionService.GetSessions();
}
