using CentreFormation.Models;

namespace CentreFormation.Data;

public interface IUtilisateurRepository
{
    List<Utilisateur> GetAll();

    /// <summary>Renvoie le compte, ou null s'il n'existe pas.</summary>
    Utilisateur? GetById(int id);

    /// <summary>Renvoie le compte correspondant à l'e-mail, ou null s'il n'existe pas.</summary>
    Utilisateur? GetByEmail(string email);

    /// <summary>Ajoute le compte et renvoie son identifiant.</summary>
    /// <exception cref="EmailDejaUtiliseException">L'e-mail existe déjà.</exception>
    int Insert(Utilisateur utilisateur);

    /// <summary>Met à jour le nom, le prénom, l'e-mail, le rôle et l'état du compte, pas le mot de passe.</summary>
    /// <exception cref="EmailDejaUtiliseException">L'e-mail existe déjà.</exception>
    void Update(Utilisateur utilisateur);
}
