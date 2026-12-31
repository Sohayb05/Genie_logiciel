using MySql.Data.MySqlClient;

namespace CentreFormation.Data;

/// <summary>Connexion à MySQL, avec la méthode vue en cours.</summary>
public class BaseDonnees
{
    // Initialisée au démarrage dans Program.cs
    public static string ConnectionString { get; set; } = "";

    public static MySqlConnection GetConnection()
    {
        var connection = new MySqlConnection(ConnectionString);
        connection.Open();
        return connection;
    }
}
