using CentreFormation.Models;

namespace CentreFormation.Business;

public interface ISalleService
{
    List<Salle> GetSalles();

    /// <summary>Renvoie la salle, ou null si elle n'existe pas.</summary>
    Salle? GetSalle(int id);

    /// <summary>Ajoute une salle et renvoie son identifiant.</summary>
    /// <exception cref="MetierException">Une valeur est invalide.</exception>
    int AjouterSalle(Salle salle);

    /// <exception cref="MetierException">Une valeur est invalide ou la salle n'existe pas.</exception>
    void ModifierSalle(Salle salle);
}
