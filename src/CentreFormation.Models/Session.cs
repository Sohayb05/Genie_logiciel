namespace CentreFormation.Models;

/// <summary>Session d'une formation, animée par un formateur et composée de séances.</summary>
public class Session
{
    public int Id { get; set; }
    public Formation Formation { get; set; } = new();
    public Utilisateur Formateur { get; set; } = new();
    public DateTime DateDebut { get; set; }
    public DateTime DateFin { get; set; }
    public decimal Tarif { get; set; }
    public int NbPlaces { get; set; }
    public StatutSession Statut { get; set; }
    public List<Seance> Seances { get; set; } = [];

    /// <summary>
    /// Toutes les places sont libres au sprint 1. Les inscriptions confirmées seront déduites
    /// avec l'attribution des places (US-12).
    /// </summary>
    public int PlacesRestantes() => NbPlaces;
}
