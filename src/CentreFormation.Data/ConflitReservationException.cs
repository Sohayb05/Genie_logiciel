using CentreFormation.Models;

namespace CentreFormation.Data;

/// <summary>Une salle ou le formateur a été réservé par une autre session juste avant l'enregistrement.</summary>
public class ConflitReservationException : Exception
{
    public ConflitReservationException(List<Seance> conflits)
        : base("Salle ou formateur déjà réservé.")
    {
        Conflits = conflits;
    }

    public List<Seance> Conflits { get; }
}
