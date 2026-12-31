namespace CentreFormation.Models;

/// <summary>Salle dans laquelle ont lieu les séances.</summary>
public class Salle
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public int Capacite { get; set; }
}
