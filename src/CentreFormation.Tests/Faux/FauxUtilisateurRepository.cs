using CentreFormation.Data;
using CentreFormation.Models;

namespace CentreFormation.Tests.Faux;

/// <summary>Repository en mémoire, pour tester les services sans base de données.</summary>
internal sealed class FauxUtilisateurRepository(params Utilisateur[] comptes) : IUtilisateurRepository
{
    public List<Utilisateur> Comptes { get; } = [.. comptes];

    /// <summary>Simule un e-mail pris par une autre personne juste après le contrôle du service.</summary>
    public bool EmailPrisEntreTemps { get; set; }

    public List<Utilisateur> GetAll() => Comptes;

    public Utilisateur? GetById(int id) => Comptes.Find(compte => compte.Id == id);

    public Utilisateur? GetByEmail(string email) =>
        Comptes.Find(compte => string.Equals(compte.Email, email, StringComparison.OrdinalIgnoreCase));

    public int Insert(Utilisateur utilisateur)
    {
        if (EmailPrisEntreTemps)
        {
            throw new EmailDejaUtiliseException(new InvalidOperationException());
        }

        utilisateur.Id = Comptes.Count + 1;
        Comptes.Add(utilisateur);
        return utilisateur.Id;
    }

    public void Update(Utilisateur utilisateur) =>
        Comptes[Comptes.FindIndex(compte => compte.Id == utilisateur.Id)] = utilisateur;
}
