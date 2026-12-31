using CentreFormation.Models;
using MySql.Data.MySqlClient;

namespace CentreFormation.Data;

public class UtilisateurRepositoryMySql : IUtilisateurRepository
{
    private readonly string connectionString;

    public UtilisateurRepositoryMySql(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public Utilisateur? GetByEmail(string email)
    {
        const string sql = """
            SELECT id, nom, prenom, email, mot_de_passe_hash, role, actif
            FROM utilisateur
            WHERE email = @email
            """;

        using var connection = new MySqlConnection(connectionString);
        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@email", email);

        connection.Open();
        using var reader = command.ExecuteReader();
        return reader.Read() ? Mapper(reader) : null;
    }

    private static Utilisateur Mapper(MySqlDataReader reader) => new()
    {
        Id = reader.GetInt32("id"),
        Nom = reader.GetString("nom"),
        Prenom = reader.GetString("prenom"),
        Email = reader.GetString("email"),
        MotDePasseHash = reader.GetString("mot_de_passe_hash"),
        Role = Enum.Parse<Role>(reader.GetString("role")),
        Actif = reader.GetBoolean("actif")
    };
}
