using CentreFormation.Models;

namespace CentreFormation.Data;

public interface IUtilisateurRepository
{
    /// <summary>Renvoie le compte correspondant à l'e-mail, ou null s'il n'existe pas.</summary>
    Utilisateur? GetByEmail(string email);
}
