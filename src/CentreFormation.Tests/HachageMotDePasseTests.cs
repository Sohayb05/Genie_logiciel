using CentreFormation.Models;

namespace CentreFormation.Tests;

[TestClass]
public class HachageMotDePasseTests
{
    [TestMethod]
    public void Hacher_MemeMotDePasse_DonneDeuxHashDifferents()
    {
        string premier = HachageMotDePasse.Hacher("motdepasse-de-test");
        string second = HachageMotDePasse.Hacher("motdepasse-de-test");

        Assert.AreNotEqual(premier, second);
        Assert.IsTrue(HachageMotDePasse.Verifier("motdepasse-de-test", premier));
        Assert.IsTrue(HachageMotDePasse.Verifier("motdepasse-de-test", second));
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("motdepasse-de-test")]
    [DataRow("0.AAAA.AAAA")]
    [DataRow("1000.pas-du-base64.AAAA")]
    [DataRow("1000.AAAA.")]
    public void Verifier_HashIllisible_RenvoieFalse(string hash) =>
        Assert.IsFalse(HachageMotDePasse.Verifier("motdepasse-de-test", hash));
}
