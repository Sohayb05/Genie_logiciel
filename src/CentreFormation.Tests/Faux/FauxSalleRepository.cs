using CentreFormation.Data;
using CentreFormation.Models;

namespace CentreFormation.Tests.Faux;

internal sealed class FauxSalleRepository(params Salle[] salles) : ISalleRepository
{
    public List<Salle> Salles { get; } = [.. salles];

    public List<Salle> GetAll() => Salles;

    public Salle? GetById(int id) => Salles.Find(salle => salle.Id == id);

    public int Insert(Salle salle)
    {
        salle.Id = Salles.Count + 1;
        Salles.Add(salle);
        return salle.Id;
    }

    public void Update(Salle salle) =>
        Salles[Salles.FindIndex(existante => existante.Id == salle.Id)] = salle;
}
