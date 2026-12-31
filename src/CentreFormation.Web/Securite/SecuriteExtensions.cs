using System.Security.Claims;
using CentreFormation.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CentreFormation.Web.Securite;

public static class SecuriteExtensions
{
    /// <summary>
    /// Active la connexion par cookie et l'accès par rôle (ENF01, ENF02).
    /// Toute page exige une connexion, sauf celles marquées [AllowAnonymous].
    /// Le dossier Pages/{Role} est réservé au rôle du même nom.
    /// Une page partagée entre plusieurs rôles utilise [Authorize(Roles = "...")].
    /// </summary>
    public static IServiceCollection AddSecurite(this IServiceCollection services)
    {
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.LoginPath = "/Connexion";
                options.AccessDeniedPath = "/AccesRefuse";
                options.ReturnUrlParameter = "retour";
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Lax;
            });

        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();

            foreach (Role role in Enum.GetValues<Role>())
            {
                options.AddPolicy(role.ToString(), policy => policy.RequireRole(role.ToString()));
            }
        });

        services.Configure<RazorPagesOptions>(options =>
        {
            foreach (Role role in Enum.GetValues<Role>())
            {
                options.Conventions.AuthorizeFolder($"/{role}", role.ToString());
            }
        });

        return services;
    }

    public static ClaimsPrincipal CreerPrincipal(Utilisateur utilisateur)
    {
        var identite = new ClaimsIdentity(
        [
            new Claim(ClaimTypes.NameIdentifier, utilisateur.Id.ToString()),
            new Claim(ClaimTypes.Name, $"{utilisateur.Prenom} {utilisateur.Nom}"),
            new Claim(ClaimTypes.Role, utilisateur.Role.ToString())
        ], CookieAuthenticationDefaults.AuthenticationScheme);

        return new ClaimsPrincipal(identite);
    }

    /// <summary>Rôle de l'utilisateur connecté, ou null pour un visiteur.</summary>
    public static Role? GetRole(this ClaimsPrincipal utilisateur) =>
        Enum.TryParse(utilisateur.FindFirstValue(ClaimTypes.Role), out Role role) ? role : null;
}
