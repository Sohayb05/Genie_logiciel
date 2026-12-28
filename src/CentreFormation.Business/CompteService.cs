using CentreFormation.Data;
using CentreFormation.Models;

namespace CentreFormation.Business;

public class CompteService : ICompteService
{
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
}
