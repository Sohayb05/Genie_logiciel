namespace CentreFormation.Models;

/// <summary>Personne disposant d'un compte dans l'application.</summary>
public class Utilisateur
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public string Prenom { get; set; } = "";
    public string Email { get; set; } = "";
    public string MotDePasseHash { get; set; } = "";
    public Role Role { get; set; }
    public bool Actif { get; set; }

    public bool VerifierMotDePasse(string motDePasse) =>
        HachageMotDePasse.Verifier(motDePasse, MotDePasseHash);
}
