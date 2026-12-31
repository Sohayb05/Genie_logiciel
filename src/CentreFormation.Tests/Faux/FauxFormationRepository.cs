using CentreFormation.Data;
using CentreFormation.Models;

namespace CentreFormation.Tests.Faux;

internal sealed class FauxFormationRepository(params Formation[] formations) : IFormationRepository
{
    public List<Formation> Formations { get; } = [.. formations];

    public List<Formation> GetAll() => Formations;

    public Formation? GetById(int id) => Formations.Find(formation => formation.Id == id);

    public int Insert(Formation formation)
    {
        formation.Id = Formations.Count + 1;
        Formations.Add(formation);
        return formation.Id;
    }

    public void Update(Formation formation) =>
        Formations[Formations.FindIndex(existante => existante.Id == formation.Id)] = formation;
}
