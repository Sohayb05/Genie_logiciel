using CentreFormation.Business;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages;

public class IndexModel : PageModel
{
    private readonly IExempleService exempleService;

    public IndexModel(IExempleService exempleService)
    {
        this.exempleService = exempleService;
    }

    public string Message { get; private set; } = "";

    public void OnGet() => Message = exempleService.GetMessage();
}
