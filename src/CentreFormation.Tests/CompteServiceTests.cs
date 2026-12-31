using CentreFormation.Business;
using CentreFormation.Models;

namespace CentreFormation.Tests;

[TestClass]
public class CompteServiceTests : BaseDeTest
{
    private const string Email = "sara@exemple.test";
    private const string MotDePasse = "motdepasse-de-test";

    private static CompteService CreerService(bool actif = true)
    {
        var service = new CompteService();
        int id = service.CreerCompte(
            new Utilisateur { Nom = "Test", Prenom = "Sara", Email = Email, Role = Role.Formateur }, MotDePasse);
        if (!actif)
        {
            service.DesactiverCompte(id);
        }

        return service;
    }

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
}
