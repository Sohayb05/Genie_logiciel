namespace CentreFormation.Models;

/// <summary>Partie d'une session, dans une salle et à un horaire donnés.</summary>
public class Seance
{
    public int Id { get; set; }
    public DateTime Debut { get; set; }
    public DateTime Fin { get; set; }
    public Salle Salle { get; set; } = new();

    /// <summary>Session à laquelle appartient la séance, renseignée dans la recherche des conflits.</summary>
    public Session? Session { get; set; }

    /// <summary>Deux séances qui se suivent (fin de l'une = début de l'autre) ne se chevauchent pas.</summary>
    public bool Chevauche(Seance autre) => Debut < autre.Fin && autre.Debut < Fin;
}
