using CentreFormation.Data;
using CentreFormation.Models;

namespace CentreFormation.Business;

public class SalleService : ISalleService
{
    private const int LongueurMaximaleNom = 100;

    private readonly ISalleRepository repository;

    public SalleService(ISalleRepository repository)
    {
        this.repository = repository;
    }

    public List<Salle> GetSalles() => repository.GetAll();

    public Salle? GetSalle(int id) => repository.GetById(id);

    public int AjouterSalle(Salle salle)
    {
        Controler(salle);
        return repository.Insert(salle);
    }

    public void ModifierSalle(Salle salle)
    {
        if (repository.GetById(salle.Id) is null)
        {
            throw new MetierException("Cette salle n'existe pas.");
        }

        Controler(salle);
        repository.Update(salle);
    }

    private static void Controler(Salle salle)
    {
        salle.Nom = salle.Nom.Trim();

        var erreurs = new List<ErreurMetier>();
        if (salle.Nom.Length == 0)
        {
            erreurs.Add(new ErreurMetier(nameof(Salle.Nom), "Le nom est obligatoire."));
        }
        else if (salle.Nom.Length > LongueurMaximaleNom)
        {
            erreurs.Add(new ErreurMetier(nameof(Salle.Nom),
                $"Le nom ne doit pas dépasser {LongueurMaximaleNom} caractères."));
        }

        if (salle.Capacite <= 0)
        {
            erreurs.Add(new ErreurMetier(nameof(Salle.Capacite), "La capacité doit être supérieure à 0."));
        }

        Controles.Refuser(erreurs);
    }
}
