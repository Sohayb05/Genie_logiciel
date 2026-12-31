using CentreFormation.Business;
using CentreFormation.Models;
using CentreFormation.Tests.Faux;

namespace CentreFormation.Tests;

[TestClass]
public class FormationServiceTests
{
    private readonly FauxFormationRepository repository = new();
    private readonly FormationService service;

    public FormationServiceTests()
    {
        service = new FormationService(repository);
    }

    private static Formation Nouvelle(string titre = "C#", int duree = 35, string tarif = "450") => new()
    {
        Titre = titre,
        Description = "Bases du langage",
        DureeHeures = duree,
        Prerequis = "Aucun",
        Tarif = decimal.Parse(tarif, System.Globalization.CultureInfo.InvariantCulture)
    };

    [TestMethod]
    [DataRow("450")]
    [DataRow("0")]
    [DataRow("99.99")]
    public void AjouterFormation_Valide_ApparaitDansLaListe(string tarif)
    {
        int id = service.AjouterFormation(Nouvelle(tarif: tarif));

        Assert.AreEqual(id, service.GetFormations().Single().Id);
    }

    [TestMethod]
    [DataRow("  ", 35, "450", "Titre")]
    [DataRow("C#", 0, "450", "DureeHeures")]
    [DataRow("C#", -1, "450", "DureeHeures")]
    [DataRow("C#", 35, "-0.01", "Tarif")]
    [DataRow("C#", 35, "10.999", "Tarif")]
    [DataRow("C#", 35, "100000000", "Tarif")]
    public void AjouterFormation_ValeurInvalide_SignaleLeChamp(string titre, int duree, string tarif, string champ)
    {
        var exception = Assert.ThrowsExactly<MetierException>(
            () => service.AjouterFormation(Nouvelle(titre, duree, tarif)));

        Assert.AreEqual(champ, exception.Erreurs.Single().Champ);
        Assert.IsEmpty(repository.Formations);
    }

    [TestMethod]
    public void AjouterFormation_PlusieursErreurs_LesSignaleToutes()
    {
        var exception = Assert.ThrowsExactly<MetierException>(
            () => service.AjouterFormation(Nouvelle("", 0, "-1")));

        Assert.HasCount(3, exception.Erreurs);
    }

    [TestMethod]
    public void ModifierFormation_Valide_EnregistreLesValeurs()
    {
        int id = service.AjouterFormation(Nouvelle());
        Formation modifiee = Nouvelle("C# avancé");
        modifiee.Id = id;

        service.ModifierFormation(modifiee);

        Assert.AreEqual("C# avancé", service.GetFormation(id)?.Titre);
    }

    [TestMethod]
    public void ModifierFormation_Inconnue_EstRefusee() =>
        Assert.ThrowsExactly<MetierException>(() => service.ModifierFormation(Nouvelle()));
}
