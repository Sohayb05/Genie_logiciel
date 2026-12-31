using CentreFormation.Models;

namespace CentreFormation.Business;

public interface IFormationService
{
    List<Formation> GetFormations();

    /// <summary>Renvoie la formation, ou null si elle n'existe pas.</summary>
    Formation? GetFormation(int id);

    /// <summary>Ajoute une formation et renvoie son identifiant.</summary>
    /// <exception cref="MetierException">Une valeur est invalide.</exception>
    int AjouterFormation(Formation formation);

    /// <exception cref="MetierException">Une valeur est invalide ou la formation n'existe pas.</exception>
    void ModifierFormation(Formation formation);
}
