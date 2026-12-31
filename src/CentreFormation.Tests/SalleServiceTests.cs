using CentreFormation.Business;
using CentreFormation.Models;
using CentreFormation.Tests.Faux;

namespace CentreFormation.Tests;

[TestClass]
public class SalleServiceTests
{
    private readonly FauxSalleRepository repository = new();
    private readonly SalleService service;

    public SalleServiceTests()
    {
        service = new SalleService(repository);
    }

    [TestMethod]
    public void AjouterSalle_Valide_ApparaitDansLaListe()
    {
        int id = service.AjouterSalle(new Salle { Nom = " Salle A ", Capacite = 1 });

        Salle salle = service.GetSalles().Single();
        Assert.AreEqual(id, salle.Id);
        Assert.AreEqual("Salle A", salle.Nom);
    }

    [TestMethod]
    [DataRow("Salle A", 0, "Capacite")]
    [DataRow("Salle A", -5, "Capacite")]
    [DataRow(" ", 10, "Nom")]
    public void AjouterSalle_ValeurInvalide_SignaleLeChamp(string nom, int capacite, string champ)
    {
        var exception = Assert.ThrowsExactly<MetierException>(
            () => service.AjouterSalle(new Salle { Nom = nom, Capacite = capacite }));

        Assert.AreEqual(champ, exception.Erreurs.Single().Champ);
        Assert.IsEmpty(repository.Salles);
    }

    [TestMethod]
    public void ModifierSalle_Valide_EnregistreLaCapacite()
    {
        int id = service.AjouterSalle(new Salle { Nom = "Salle A", Capacite = 10 });

        service.ModifierSalle(new Salle { Id = id, Nom = "Salle A", Capacite = 12 });

        Assert.AreEqual(12, service.GetSalle(id)?.Capacite);
    }

    [TestMethod]
    public void ModifierSalle_Inconnue_EstRefusee() =>
        Assert.ThrowsExactly<MetierException>(
            () => service.ModifierSalle(new Salle { Id = 9, Nom = "Salle A", Capacite = 10 }));
}
