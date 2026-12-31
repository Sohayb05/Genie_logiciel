using CentreFormation.Business;
using CentreFormation.Data;
using CentreFormation.Models;

namespace CentreFormation.Tests;

[TestClass]
public class CompteServiceTests
{
    private const string Email = "sara@exemple.test";
    private const string MotDePasse = "motdepasse-de-test";

    private static readonly string Hash = HachageMotDePasse.Hacher(MotDePasse);

    private static CompteService CreerService(bool actif = true) =>
        new(new FauxUtilisateurRepository(new Utilisateur
        {
            Id = 1,
            Email = Email,
            MotDePasseHash = Hash,
            Role = Role.Formateur,
            Actif = actif
        }));

    [TestMethod]
    public void Authentifier_IdentifiantsCorrects_RenvoieUtilisateur()
    {
        Utilisateur? resultat = CreerService().Authentifier(Email, MotDePasse);

        Assert.IsNotNull(resultat);
        Assert.AreEqual(Role.Formateur, resultat.Role);
    }

    [TestMethod]
    public void Authentifier_EspacesAutourDeLEmail_RenvoieUtilisateur() =>
        Assert.IsNotNull(CreerService().Authentifier($"  {Email} ", MotDePasse));

    [TestMethod]
    public void Authentifier_MauvaisMotDePasse_RenvoieNull() =>
        Assert.IsNull(CreerService().Authentifier(Email, "autre-mot-de-passe"));

    [TestMethod]
    public void Authentifier_EmailInconnu_RenvoieNull() =>
        Assert.IsNull(CreerService().Authentifier("inconnu@exemple.test", MotDePasse));

    [TestMethod]
    public void Authentifier_CompteInactif_RenvoieNull() =>
        Assert.IsNull(CreerService(actif: false).Authentifier(Email, MotDePasse));

    [TestMethod]
    [DataRow("", MotDePasse)]
    [DataRow(Email, "")]
    public void Authentifier_ChampVide_RenvoieNull(string email, string motDePasse) =>
        Assert.IsNull(CreerService().Authentifier(email, motDePasse));

    private sealed class FauxUtilisateurRepository(Utilisateur utilisateur) : IUtilisateurRepository
    {
        public Utilisateur? GetByEmail(string email) =>
            email == utilisateur.Email ? utilisateur : null;
    }
}
