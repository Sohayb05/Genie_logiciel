using CentreFormation.Business;
using CentreFormation.Models;

namespace CentreFormation.Tests;

[TestClass]
public class GestionComptesTests : BaseDeTest
{
    private const string MotDePasse = "motdepasse-de-test";

    private readonly CompteService service = new CompteService();

    private static Utilisateur Nouveau(string email = "sara@exemple.test", Role role = Role.Formateur) =>
        new() { Nom = "Test", Prenom = "Sara", Email = email, Role = role };

    private static void VerifierErreur(string champ, Action operation)
    {
        var exception = Assert.ThrowsExactly<MetierException>(operation);
        Assert.AreEqual(champ, exception.Erreurs.Single().Champ);
    }

    [TestMethod]
    public void CreerCompte_Valide_PermetLaConnexion()
    {
        int id = service.CreerCompte(Nouveau(), MotDePasse);

        Assert.AreEqual(id, service.GetComptes().Single().Id);
        Assert.AreEqual(Role.Formateur, service.Authentifier("sara@exemple.test", MotDePasse)?.Role);
        Assert.AreNotEqual(MotDePasse, service.GetComptes().Single().MotDePasseHash);
    }

    [TestMethod]
    [DataRow("sara@exemple.test")]
    [DataRow(" SARA@exemple.test ")]
    public void CreerCompte_EmailEnDouble_EstRefuse(string email)
    {
        service.CreerCompte(Nouveau(), MotDePasse);

        VerifierErreur("Email", () => service.CreerCompte(Nouveau(email), MotDePasse));
        Assert.HasCount(1, service.GetComptes());
    }

    [TestMethod]
    public void CreerCompte_MemeEmailEnMemeTemps_UnSeulEstCree()
    {
        int refus = 0;
        Parallel.For(0, 8, _ =>
        {
            try
            {
                new CompteService().CreerCompte(Nouveau(), MotDePasse);
            }
            catch (MetierException exception)
            {
                Assert.AreEqual("Email", exception.Erreurs.Single().Champ);
                Interlocked.Increment(ref refus);
            }
        });

        Assert.AreEqual(7, refus);
        Assert.HasCount(1, service.GetComptes());
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("sept777")]
    [DataRow("          ")]
    public void CreerCompte_MotDePasseNonConforme_EstRefuse(string motDePasse) =>
        VerifierErreur("MotDePasse", () => service.CreerCompte(Nouveau(), motDePasse));

    [TestMethod]
    public void CreerCompte_MotDePasseDeHuitCaracteres_EstAccepte() =>
        Assert.IsGreaterThan(0, service.CreerCompte(Nouveau(), "huit8888"));

    [TestMethod]
    [DataRow("")]
    [DataRow("sans-arobase")]
    [DataRow("Sara <sara@exemple.test>")]
    public void CreerCompte_EmailInvalide_EstRefuse(string email) =>
        VerifierErreur("Email", () => service.CreerCompte(Nouveau(email), MotDePasse));

    [TestMethod]
    public void CreerCompte_RoleInconnu_EstRefuse() =>
        VerifierErreur("Role", () => service.CreerCompte(Nouveau(role: (Role)99), MotDePasse));

    [TestMethod]
    public void CreerCompteStagiaire_Valide_CreeUnStagiaireActif()
    {
        service.CreerCompteStagiaire("Test", "Sara", "sara@exemple.test", MotDePasse);

        Utilisateur? compte = service.Authentifier("sara@exemple.test", MotDePasse);
        Assert.AreEqual(Role.Stagiaire, compte?.Role);
        Assert.IsTrue(compte?.Actif);
    }

    [TestMethod]
    public void CreerCompteStagiaire_EmailEnDouble_EstRefuse()
    {
        service.CreerCompte(Nouveau(), MotDePasse);
        VerifierErreur("Email",
            () => service.CreerCompteStagiaire("Test", "Sara", "sara@exemple.test", MotDePasse));
    }

    [TestMethod]
    public void CreerCompteStagiaire_MotDePasseTropCourt_EstRefuse() =>
        VerifierErreur("MotDePasse",
            () => service.CreerCompteStagiaire("Test", "Sara", "sara@exemple.test", "sept777"));

    [TestMethod]
    public void ModifierCompte_ChangeLeRole_SansToucherAuMotDePasse()
    {
        int id = service.CreerCompte(Nouveau(), MotDePasse);
        Utilisateur modifie = Nouveau(role: Role.AgentAdministratif);
        modifie.Id = id;

        service.ModifierCompte(modifie);

        Assert.AreEqual(Role.AgentAdministratif, service.Authentifier("sara@exemple.test", MotDePasse)?.Role);
    }

    [TestMethod]
    public void ModifierCompte_EmailDUnAutreCompte_EstRefuse()
    {
        service.CreerCompte(Nouveau(), MotDePasse);
        int id = service.CreerCompte(Nouveau("ali@exemple.test"), MotDePasse);
        Utilisateur modifie = Nouveau();
        modifie.Id = id;

        VerifierErreur("Email", () => service.ModifierCompte(modifie));
        Assert.AreEqual("ali@exemple.test", service.GetCompte(id)?.Email);
    }

    [TestMethod]
    public void ModifierCompte_Inconnu_EstRefuse() =>
        Assert.ThrowsExactly<MetierException>(() => service.ModifierCompte(Nouveau()));

    [TestMethod]
    public void DesactiverCompte_EmpecheLaConnexion()
    {
        int id = service.CreerCompte(Nouveau(), MotDePasse);

        service.DesactiverCompte(id);

        Assert.IsNull(service.Authentifier("sara@exemple.test", MotDePasse));
        Assert.IsFalse(service.GetCompte(id)?.Actif);
    }
}
