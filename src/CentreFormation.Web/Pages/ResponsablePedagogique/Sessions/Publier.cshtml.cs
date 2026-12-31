using CentreFormation.Business;
using CentreFormation.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages.ResponsablePedagogique.Sessions;

/// <summary>Demande une confirmation avant de publier une session (ENF12).</summary>
public class PublierModel : PageModel
{
    private readonly ISessionService sessionService;

    public PublierModel(ISessionService sessionService)
    {
        this.sessionService = sessionService;
    }

    public Session Session { get; private set; } = new();

    public IActionResult OnGet(int id)
    {
        var session = sessionService.GetSession(id);
        if (session is null)
        {
            return NotFound();
        }

        Session = session;
        return Page();
    }

    public IActionResult OnPost(int id)
    {
        try
        {
            sessionService.PublierSession(id);
        }
        catch (MetierException exception)
        {
            ModelState.AddModelError("", exception.Message);
            return OnGet(id);
        }

        TempData["Message"] = "La session est publiée au catalogue.";
        return RedirectToPage("Index");
    }
}
