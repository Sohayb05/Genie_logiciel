namespace CentreFormation.Models;

/// <summary>Formation proposée par le centre. Elle peut donner lieu à plusieurs sessions.</summary>
public class Formation
{
    public int Id { get; set; }
    public string Titre { get; set; } = "";
    public string Description { get; set; } = "";
    public int DureeHeures { get; set; }
    public string Prerequis { get; set; } = "";
    public decimal Tarif { get; set; }
}
