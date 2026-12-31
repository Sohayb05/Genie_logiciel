using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Pages;

[AllowAnonymous]
[IgnoreAntiforgeryToken]
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public class ErrorModel : PageModel
{
    public string Titre { get; private set; } = "Une erreur est survenue";

    public string Message { get; private set; } =
        "Votre demande n'a pas pu être traitée. Réessayez dans quelques instants.";

    public void OnGet(int? code) => Preparer(code);

    public void OnPost(int? code) => Preparer(code);

    private void Preparer(int? code)
    {
        if (code == StatusCodes.Status404NotFound)
        {
            Titre = "Page introuvable";
            Message = "Cette page n'existe pas ou n'est plus disponible.";
        }
    }
}
