using CentreFormation.Data;
using CentreFormation.Models;

namespace CentreFormation.Business;

public class FormationService : IFormationService
{
    private const int LongueurMaximaleTitre = 150;
    private const int LongueurMaximaleTexte = 5000;

    private readonly IFormationRepository repository;

    public FormationService(IFormationRepository repository)
    {
        this.repository = repository;
    }

    public List<Formation> GetFormations() => repository.GetAll();

    public Formation? GetFormation(int id) => repository.GetById(id);

    public int AjouterFormation(Formation formation)
    {
        Controler(formation);
        return repository.Insert(formation);
    }

    public void ModifierFormation(Formation formation)
    {
        if (repository.GetById(formation.Id) is null)
        {
            throw new MetierException("Cette formation n'existe pas.");
        }

        Controler(formation);
        repository.Update(formation);
    }

    private static void Controler(Formation formation)
    {
        formation.Titre = formation.Titre.Trim();
        formation.Description = formation.Description.Trim();
        formation.Prerequis = formation.Prerequis.Trim();

        var erreurs = new List<ErreurMetier>();
        if (formation.Titre.Length == 0)
        {
            erreurs.Add(new ErreurMetier(nameof(Formation.Titre), "Le titre est obligatoire."));
        }
        else if (formation.Titre.Length > LongueurMaximaleTitre)
        {
            erreurs.Add(new ErreurMetier(nameof(Formation.Titre),
                $"Le titre ne doit pas dépasser {LongueurMaximaleTitre} caractères."));
        }

        ControlerTexte(erreurs, nameof(Formation.Description), "La description", formation.Description);
        ControlerTexte(erreurs, nameof(Formation.Prerequis), "Le texte des prérequis", formation.Prerequis);

        if (formation.DureeHeures <= 0)
        {
            erreurs.Add(new ErreurMetier(nameof(Formation.DureeHeures), "La durée doit être supérieure à 0."));
        }

        Controles.Tarif(erreurs, formation.Tarif);
        Controles.Refuser(erreurs);
    }

    private static void ControlerTexte(List<ErreurMetier> erreurs, string champ, string libelle, string valeur)
    {
        if (valeur.Length > LongueurMaximaleTexte)
        {
            erreurs.Add(new ErreurMetier(champ, $"{libelle} ne doit pas dépasser {LongueurMaximaleTexte} caractères."));
        }
    }
}
