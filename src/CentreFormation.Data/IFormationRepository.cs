using CentreFormation.Models;

namespace CentreFormation.Data;

public interface IFormationRepository
{
    List<Formation> GetAll();

    /// <summary>Renvoie la formation, ou null si elle n'existe pas.</summary>
    Formation? GetById(int id);

    /// <summary>Ajoute la formation et renvoie son identifiant.</summary>
    int Insert(Formation formation);

    void Update(Formation formation);
}
