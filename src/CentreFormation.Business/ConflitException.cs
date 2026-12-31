using CentreFormation.Models;

namespace CentreFormation.Business;

/// <summary>La salle ou le formateur est déjà réservé (RG01).</summary>
public class ConflitException : MetierException
{
    public ConflitException(List<Seance> conflits)
        : base("La salle ou le formateur est déjà réservé à ces horaires. Modifiez la session.")
    {
        Conflits = conflits;
    }

    /// <summary>Séances déjà enregistrées qui bloquent la session.</summary>
    public List<Seance> Conflits { get; }
}
