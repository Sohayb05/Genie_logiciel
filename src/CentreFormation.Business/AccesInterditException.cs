namespace CentreFormation.Business;

/// <summary>L'utilisateur demande une donnée qui n'est pas la sienne (ENF03).</summary>
public class AccesInterditException : Exception
{
    public AccesInterditException()
        : base("Accès interdit à cette donnée.")
    {
    }
}
