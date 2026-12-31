using System.ComponentModel.DataAnnotations;
using CentreFormation.Models;

namespace CentreFormation.Web.Pages.ResponsablePedagogique.Sessions;

public class SessionFormulaire
{
    [Display(Name = "Formation")]
    [Required(ErrorMessage = "Choisissez une formation.")]
    public int? FormationId { get; set; }

    [Display(Name = "Formateur")]
    [Required(ErrorMessage = "Choisissez un formateur.")]
    public int? FormateurId { get; set; }

    [Display(Name = "Date de début")]
    [Required(ErrorMessage = "Saisissez la date de début.")]
    [DataType(DataType.Date)]
    public DateTime? DateDebut { get; set; }

    [Display(Name = "Date de fin")]
    [Required(ErrorMessage = "Saisissez la date de fin.")]
    [DataType(DataType.Date)]
    public DateTime? DateFin { get; set; }

    [Display(Name = "Tarif")]
    [Required(ErrorMessage = "Saisissez le tarif.")]
    public decimal? Tarif { get; set; }

    [Display(Name = "Nombre de places")]
    [Required(ErrorMessage = "Saisissez le nombre de places.")]
    public int? NbPlaces { get; set; }

    public List<SeanceFormulaire> Seances { get; set; } = [];

    public static SessionFormulaire Depuis(Session session) => new()
    {
        FormationId = session.Formation.Id,
        FormateurId = session.Formateur.Id,
        DateDebut = session.DateDebut,
        DateFin = session.DateFin,
        Tarif = session.Tarif,
        NbPlaces = session.NbPlaces,
        Seances =
        [
            .. session.Seances.Select(seance => new SeanceFormulaire
            {
                Debut = seance.Debut,
                Fin = seance.Fin,
                SalleId = seance.Salle.Id
            })
        ]
    };

    public Session VersSession(int id = 0) => new()
    {
        Id = id,
        Formation = new Formation { Id = FormationId!.Value },
        Formateur = new Utilisateur { Id = FormateurId!.Value },
        DateDebut = DateDebut!.Value,
        DateFin = DateFin!.Value,
        Tarif = Tarif!.Value,
        NbPlaces = NbPlaces!.Value,
        Seances =
        [
            .. Seances.Select(seance => new Seance
            {
                Debut = seance.Debut!.Value,
                Fin = seance.Fin!.Value,
                Salle = new Salle { Id = seance.SalleId!.Value }
            })
        ]
    };
}

public class SeanceFormulaire
{
    [Display(Name = "Début")]
    [Required(ErrorMessage = "Saisissez le début de la séance.")]
    public DateTime? Debut { get; set; }

    [Display(Name = "Fin")]
    [Required(ErrorMessage = "Saisissez la fin de la séance.")]
    public DateTime? Fin { get; set; }

    [Display(Name = "Salle")]
    [Required(ErrorMessage = "Choisissez une salle.")]
    public int? SalleId { get; set; }
}
