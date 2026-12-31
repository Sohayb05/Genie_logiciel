namespace CentreFormation.Business;

/// <summary>Champ en erreur et message à afficher. Champ vaut null si l'erreur concerne tout le formulaire.</summary>
public record ErreurMetier(string? Champ, string Message);

/// <summary>Opération refusée par une règle de gestion. Les messages sont destinés à l'utilisateur.</summary>
public class MetierException : Exception
{
    public MetierException(IReadOnlyList<ErreurMetier> erreurs)
        : base(string.Join(" ", erreurs.Select(erreur => erreur.Message)))
    {
        Erreurs = erreurs;
    }

    public MetierException(string message, string? champ = null)
        : this([new ErreurMetier(champ, message)])
    {
    }

    public IReadOnlyList<ErreurMetier> Erreurs { get; }
}
