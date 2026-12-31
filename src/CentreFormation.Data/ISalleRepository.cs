using CentreFormation.Models;

namespace CentreFormation.Data;

public interface ISalleRepository
{
    List<Salle> GetAll();

    /// <summary>Renvoie la salle, ou null si elle n'existe pas.</summary>
    Salle? GetById(int id);

    /// <summary>Ajoute la salle et renvoie son identifiant.</summary>
    int Insert(Salle salle);

    void Update(Salle salle);
}
