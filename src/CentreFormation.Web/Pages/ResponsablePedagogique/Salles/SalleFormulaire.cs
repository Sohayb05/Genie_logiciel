using System.ComponentModel.DataAnnotations;
using CentreFormation.Models;

namespace CentreFormation.Web.Pages.ResponsablePedagogique.Salles;

public class SalleFormulaire
{
    [Display(Name = "Nom")]
    [Required(ErrorMessage = "Saisissez le nom.")]
    public string Nom { get; set; } = "";

    [Display(Name = "Capacité (en places)")]
    [Required(ErrorMessage = "Saisissez la capacité.")]
    public int? Capacite { get; set; }

    public static SalleFormulaire Depuis(Salle salle) => new()
    {
        Nom = salle.Nom,
        Capacite = salle.Capacite
    };

    public Salle VersSalle(int id = 0) => new()
    {
        Id = id,
        Nom = Nom,
        Capacite = Capacite!.Value
    };
}
