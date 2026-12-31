using CentreFormation.Business;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CentreFormation.Web.Configuration;

public static class ModelStateExtensions
{
    /// <summary>Affiche chaque erreur métier à côté du champ concerné du formulaire.</summary>
    public static void AjouterErreurs(this ModelStateDictionary modelState, MetierException exception, string formulaire)
    {
        foreach (ErreurMetier erreur in exception.Erreurs)
        {
            modelState.AddModelError(erreur.Champ is null ? "" : $"{formulaire}.{erreur.Champ}", erreur.Message);
        }
    }
}
