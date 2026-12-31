using System.Security.Claims;
using CentreFormation.Models;
using CentreFormation.Web.Navigation;
using CentreFormation.Web.Securite;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace CentreFormation.Tests;

[TestClass]
public class AccesParRoleTests
{
    private static readonly IServiceProvider Services =
        new ServiceCollection().AddLogging().AddSecurite().BuildServiceProvider();

    private static ClaimsPrincipal Connecter(Role role) =>
        SecuriteExtensions.CreerPrincipal(new Utilisateur { Id = 1, Role = role, Actif = true });

    [TestMethod]
    public async Task ChaqueEspace_EstOuvertSeulementASonRole()
    {
        var autorisation = Services.GetRequiredService<IAuthorizationService>();

        foreach (Role connecte in Enum.GetValues<Role>())
        {
            foreach (Role espace in Enum.GetValues<Role>())
            {
                var resultat = await autorisation.AuthorizeAsync(Connecter(connecte), null, espace.ToString());
                Assert.AreEqual(connecte == espace, resultat.Succeeded, $"{connecte} vers l'espace {espace}");
            }
        }
    }

    [TestMethod]
    public async Task PageSansRegle_RefuseUnVisiteur()
    {
        var politiques = Services.GetRequiredService<IAuthorizationPolicyProvider>();
        var autorisation = Services.GetRequiredService<IAuthorizationService>();
        var parDefaut = await politiques.GetFallbackPolicyAsync();

        Assert.IsNotNull(parDefaut);
        var visiteur = new ClaimsPrincipal(new ClaimsIdentity());
        Assert.IsFalse((await autorisation.AuthorizeAsync(visiteur, null, parDefaut)).Succeeded);
    }

    [TestMethod]
    public void Menu_DependDuRole()
    {
        foreach (Role role in Enum.GetValues<Role>())
        {
            var pages = Menu.GetEntrees(role).Select(entree => entree.Page).ToList();
            CollectionAssert.Contains(pages, Menu.PageAccueil(role));
            CollectionAssert.DoesNotContain(pages, "/Connexion");
        }

        var pagesVisiteur = Menu.GetEntrees(null).Select(entree => entree.Page).ToList();
        CollectionAssert.AreEqual(new[] { "/Catalogue/Index", "/Connexion", "/CreerCompte" }, pagesVisiteur);
    }
}
