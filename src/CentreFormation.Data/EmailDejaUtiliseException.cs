namespace CentreFormation.Data;

/// <summary>L'e-mail existe déjà dans la table utilisateur (contrainte d'unicité).</summary>
public class EmailDejaUtiliseException : Exception
{
    public EmailDejaUtiliseException(Exception cause)
        : base("E-mail déjà utilisé.", cause)
    {
    }
}
