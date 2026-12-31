using CentreFormation.Models;

namespace CentreFormation.Business;

public interface ICompteService
{
    /// <summary>
    /// Renvoie l'utilisateur si l'e-mail et le mot de passe sont corrects et si le compte est actif.
    /// Renvoie null dans tous les autres cas, sans en préciser la raison.
    /// </summary>
    Utilisateur? Authentifier(string email, string motDePasse);

    List<Utilisateur> GetComptes();

    /// <summary>Renvoie les formateurs dont le compte est actif.</summary>
    List<Utilisateur> GetFormateurs();

    /// <summary>Renvoie le compte, ou null s'il n'existe pas.</summary>
    Utilisateur? GetCompte(int id);

    /// <summary>Crée un compte actif avec le rôle choisi et renvoie son identifiant.</summary>
    /// <exception cref="MetierException">Une valeur est invalide ou l'e-mail est déjà utilisé.</exception>
    int CreerCompte(Utilisateur utilisateur, string motDePasse);

    /// <summary>Crée le compte d'un visiteur, actif et toujours au rôle stagiaire.</summary>
    /// <exception cref="MetierException">Une valeur est invalide ou l'e-mail est déjà utilisé.</exception>
    int CreerCompteStagiaire(string nom, string prenom, string email, string motDePasse);

    /// <summary>Modifie le nom, le prénom, l'e-mail et le rôle d'un compte.</summary>
    /// <exception cref="MetierException">Une valeur est invalide ou l'e-mail est déjà utilisé.</exception>
    void ModifierCompte(Utilisateur utilisateur);

    /// <summary>Désactive un compte : son propriétaire ne peut plus se connecter.</summary>
    void DesactiverCompte(int id);
}
