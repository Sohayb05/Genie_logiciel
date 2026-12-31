namespace CentreFormation.Business;

/// <summary>Contrôles de saisie communs à plusieurs services.</summary>
internal static class Controles
{
    // Limite de la colonne DECIMAL(10, 2).
    private const decimal TarifMaximal = 99_999_999.99m;

    public static void Tarif(List<ErreurMetier> erreurs, decimal tarif)
    {
        if (tarif < 0)
        {
            erreurs.Add(new ErreurMetier("Tarif", "Le tarif ne peut pas être négatif."));
        }
        else if (tarif > TarifMaximal)
        {
            erreurs.Add(new ErreurMetier("Tarif", "Le tarif est trop élevé."));
        }
        else if (decimal.Round(tarif, 2) != tarif)
        {
            erreurs.Add(new ErreurMetier("Tarif", "Le tarif a deux décimales au maximum."));
        }
    }

    public static void Refuser(List<ErreurMetier> erreurs)
    {
        if (erreurs.Count > 0)
        {
            throw new MetierException(erreurs);
        }
    }
}
