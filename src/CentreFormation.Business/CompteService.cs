using System.Net.Mail;
using CentreFormation.Data;
using CentreFormation.Models;

namespace CentreFormation.Business;

public class CompteService : ICompteService
{
    public const int LongueurMinimaleMotDePasse = 8;

    private const int LongueurMaximaleNom = 100;
    private const int LongueurMaximaleEmail = 255;

    // Vérifié quand l'e-mail est inconnu : la réponse prend le même temps
    // et ne révèle donc pas si le compte existe.
    private static readonly string HashFactice = HachageMotDePasse.Hacher("compte-inexistant");

    private readonly IUtilisateurRepository repository;

    public CompteService(IUtilisateurRepository repository)
    {
        this.repository = repository;
    }

    public Utilisateur? Authentifier(string email, string motDePasse)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(motDePasse))
        {
            return null;
        }

        Utilisateur? utilisateur = repository.GetByEmail(email.Trim());
        if (utilisateur is null)
        {
            HachageMotDePasse.Verifier(motDePasse, HashFactice);
            return null;
        }

        bool motDePasseCorrect = utilisateur.VerifierMotDePasse(motDePasse);
        return motDePasseCorrect && utilisateur.Actif ? utilisateur : null;
    }

    public List<Utilisateur> GetComptes() => repository.GetAll();

    public Utilisateur? GetCompte(int id) => repository.GetById(id);

    public int CreerCompte(Utilisateur utilisateur, string motDePasse)
    {
        var erreurs = Controler(utilisateur);
        if (string.IsNullOrWhiteSpace(motDePasse) || motDePasse.Length < LongueurMinimaleMotDePasse)
        {
            erreurs.Add(new ErreurMetier("MotDePasse",
                $"Le mot de passe doit contenir au moins {LongueurMinimaleMotDePasse} caractères."));
        }

        Refuser(erreurs);

        utilisateur.MotDePasseHash = HachageMotDePasse.Hacher(motDePasse);
        utilisateur.Actif = true;
        return Enregistrer(() => repository.Insert(utilisateur));
    }

    public int CreerCompteStagiaire(string nom, string prenom, string email, string motDePasse) =>
        CreerCompte(
            new Utilisateur { Nom = nom, Prenom = prenom, Email = email, Role = Role.Stagiaire },
            motDePasse);

    public void ModifierCompte(Utilisateur utilisateur)
    {
        Utilisateur existant = GetExistant(utilisateur.Id);
        Refuser(Controler(utilisateur));

        existant.Nom = utilisateur.Nom;
        existant.Prenom = utilisateur.Prenom;
        existant.Email = utilisateur.Email;
        existant.Role = utilisateur.Role;
        Enregistrer(() =>
        {
            repository.Update(existant);
            return existant.Id;
        });
    }

    public void DesactiverCompte(int id)
    {
        Utilisateur compte = GetExistant(id);
        compte.Actif = false;
        repository.Update(compte);
    }

    private Utilisateur GetExistant(int id) =>
        repository.GetById(id) ?? throw new MetierException("Ce compte n'existe pas.");

    private List<ErreurMetier> Controler(Utilisateur utilisateur)
    {
        utilisateur.Nom = utilisateur.Nom.Trim();
        utilisateur.Prenom = utilisateur.Prenom.Trim();
        utilisateur.Email = utilisateur.Email.Trim();

        var erreurs = new List<ErreurMetier>();
        ControlerNom(erreurs, nameof(Utilisateur.Nom), "Le nom", utilisateur.Nom);
        ControlerNom(erreurs, nameof(Utilisateur.Prenom), "Le prénom", utilisateur.Prenom);

        if (!EstEmailValide(utilisateur.Email))
        {
            erreurs.Add(new ErreurMetier(nameof(Utilisateur.Email), "L'adresse e-mail n'est pas valide."));
        }
        else if (repository.GetByEmail(utilisateur.Email) is Utilisateur autre && autre.Id != utilisateur.Id)
        {
            erreurs.Add(ErreurEmailDejaUtilise());
        }

        if (!Enum.IsDefined(utilisateur.Role))
        {
            erreurs.Add(new ErreurMetier(nameof(Utilisateur.Role), "Choisissez un rôle de la liste."));
        }

        return erreurs;
    }

    private static void ControlerNom(List<ErreurMetier> erreurs, string champ, string libelle, string valeur)
    {
        if (valeur.Length == 0)
        {
            erreurs.Add(new ErreurMetier(champ, $"{libelle} est obligatoire."));
        }
        else if (valeur.Length > LongueurMaximaleNom)
        {
            erreurs.Add(new ErreurMetier(champ, $"{libelle} ne doit pas dépasser {LongueurMaximaleNom} caractères."));
        }
    }

    private static bool EstEmailValide(string email) =>
        email.Length <= LongueurMaximaleEmail
        && MailAddress.TryCreate(email, out MailAddress? adresse)
        && adresse.Address == email;

    private static ErreurMetier ErreurEmailDejaUtilise() =>
        new(nameof(Utilisateur.Email), "Cette adresse e-mail est déjà utilisée par un autre compte.");

    private static void Refuser(List<ErreurMetier> erreurs)
    {
        if (erreurs.Count > 0)
        {
            throw new MetierException(erreurs);
        }
    }

    // Le contrôle précédent ne suffit pas si deux personnes utilisent le même e-mail au même moment :
    // la contrainte d'unicité de la base tranche.
    private static int Enregistrer(Func<int> operation)
    {
        try
        {
            return operation();
        }
        catch (EmailDejaUtiliseException)
        {
            throw new MetierException([ErreurEmailDejaUtilise()]);
        }
    }
}
