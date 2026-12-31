using System.ComponentModel.DataAnnotations;
using CentreFormation.Models;

namespace CentreFormation.Web.Pages.ResponsablePedagogique.Formations;

public class FormationFormulaire
{
    [Display(Name = "Titre")]
    [Required(ErrorMessage = "Saisissez le titre.")]
    public string Titre { get; set; } = "";

    [Display(Name = "Description")]
    [Required(ErrorMessage = "Saisissez la description.")]
    public string Description { get; set; } = "";

    [Display(Name = "Durée (en heures)")]
    [Required(ErrorMessage = "Saisissez la durée.")]
    public int? DureeHeures { get; set; }

    [Display(Name = "Prérequis")]
    [Required(ErrorMessage = "Saisissez les prérequis, ou « Aucun ».")]
    public string Prerequis { get; set; } = "";

    [Display(Name = "Tarif")]
    [Required(ErrorMessage = "Saisissez le tarif.")]
    public decimal? Tarif { get; set; }

    public static FormationFormulaire Depuis(Formation formation) => new()
    {
        Titre = formation.Titre,
        Description = formation.Description,
        DureeHeures = formation.DureeHeures,
        Prerequis = formation.Prerequis,
        Tarif = formation.Tarif
    };

    public Formation VersFormation(int id = 0) => new()
    {
        Id = id,
        Titre = Titre,
        Description = Description,
        DureeHeures = DureeHeures!.Value,
        Prerequis = Prerequis,
        Tarif = Tarif!.Value
    };
}
