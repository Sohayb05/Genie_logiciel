using Microsoft.AspNetCore.Mvc;

namespace CentreFormation.Web.Configuration;

public static class FrancaisExtensions
{
    /// <summary>
    /// Affiche les dates et les nombres au format français et traduit les messages
    /// de saisie d'ASP.NET Core, qui sont en anglais par défaut (ENF12).
    /// </summary>
    public static IServiceCollection AddInterfaceEnFrancais(this IServiceCollection services)
    {
        services.Configure<RequestLocalizationOptions>(options =>
        {
            options.SetDefaultCulture("fr-FR");
            options.AddSupportedCultures("fr-FR");
            options.AddSupportedUICultures("fr-FR");
        });

        services.Configure<MvcOptions>(options =>
        {
            // Les champs obligatoires sont déclarés avec [Required] et un message en français.
            options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;

            var messages = options.ModelBindingMessageProvider;
            messages.SetAttemptedValueIsInvalidAccessor((valeur, champ) => $"La valeur « {valeur} » n'est pas valide.");
            messages.SetNonPropertyAttemptedValueIsInvalidAccessor(valeur => $"La valeur « {valeur} » n'est pas valide.");
            messages.SetValueIsInvalidAccessor(valeur => $"La valeur « {valeur} » n'est pas valide.");
            messages.SetValueMustBeANumberAccessor(champ => "Saisissez un nombre.");
            messages.SetNonPropertyValueMustBeANumberAccessor(() => "Saisissez un nombre.");
            messages.SetUnknownValueIsInvalidAccessor(champ => "La valeur saisie n'est pas valide.");
            messages.SetNonPropertyUnknownValueIsInvalidAccessor(() => "La valeur saisie n'est pas valide.");
            messages.SetValueMustNotBeNullAccessor(valeur => "Ce champ est obligatoire.");
            messages.SetMissingBindRequiredValueAccessor(champ => "Ce champ est obligatoire.");
            messages.SetMissingKeyOrValueAccessor(() => "Ce champ est obligatoire.");
            messages.SetMissingRequestBodyRequiredValueAccessor(() => "La demande est vide.");
        });

        return services;
    }
}
