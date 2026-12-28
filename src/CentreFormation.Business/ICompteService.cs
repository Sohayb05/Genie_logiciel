using CentreFormation.Models;

namespace CentreFormation.Business;

public interface ICompteService
{
    /// <summary>
    /// Renvoie l'utilisateur si l'e-mail et le mot de passe sont corrects et si le compte est actif.
    /// Renvoie null dans tous les autres cas, sans en préciser la raison.
    /// </summary>
    Utilisateur? Authentifier(string email, string motDePasse);
}
