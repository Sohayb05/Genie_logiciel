using CentreFormation.Models;
using MySql.Data.MySqlClient;

namespace CentreFormation.Data;

public class UtilisateurRepositoryMySql : IUtilisateurRepository
{
    private const string Selection = """
        SELECT id, nom, prenom, email, mot_de_passe_hash, role, actif
        FROM utilisateur
        """;

    private readonly string connectionString;

    public UtilisateurRepositoryMySql(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public List<Utilisateur> GetAll()
    {
        using var connection = new MySqlConnection(connectionString);
        using var command = new MySqlCommand($"{Selection} ORDER BY nom, prenom, id", connection);

        connection.Open();
        using var reader = command.ExecuteReader();
        var utilisateurs = new List<Utilisateur>();
        while (reader.Read())
        {
            utilisateurs.Add(Mapper(reader));
        }

        return utilisateurs;
    }

    public Utilisateur? GetById(int id)
    {
        using var connection = new MySqlConnection(connectionString);
        using var command = new MySqlCommand($"{Selection} WHERE id = @id", connection);
        command.Parameters.AddWithValue("@id", id);

        connection.Open();
        using var reader = command.ExecuteReader();
        return reader.Read() ? Mapper(reader) : null;
    }

    public Utilisateur? GetByEmail(string email)
    {
        using var connection = new MySqlConnection(connectionString);
        using var command = new MySqlCommand($"{Selection} WHERE email = @email", connection);
        command.Parameters.AddWithValue("@email", email);

        connection.Open();
        using var reader = command.ExecuteReader();
        return reader.Read() ? Mapper(reader) : null;
    }

    public int Insert(Utilisateur utilisateur)
    {
        const string sql = """
            INSERT INTO utilisateur (nom, prenom, email, mot_de_passe_hash, role, actif)
            VALUES (@nom, @prenom, @email, @hash, @role, @actif)
            """;

        using var connection = new MySqlConnection(connectionString);
        using var command = new MySqlCommand(sql, connection);
        AjouterParametres(command, utilisateur);
        command.Parameters.AddWithValue("@hash", utilisateur.MotDePasseHash);

        connection.Open();
        Executer(command);
        return (int)command.LastInsertedId;
    }

    public void Update(Utilisateur utilisateur)
    {
        const string sql = """
            UPDATE utilisateur
            SET nom = @nom, prenom = @prenom, email = @email, role = @role, actif = @actif
            WHERE id = @id
            """;

        using var connection = new MySqlConnection(connectionString);
        using var command = new MySqlCommand(sql, connection);
        AjouterParametres(command, utilisateur);
        command.Parameters.AddWithValue("@id", utilisateur.Id);

        connection.Open();
        Executer(command);
    }

    private static void AjouterParametres(MySqlCommand command, Utilisateur utilisateur)
    {
        command.Parameters.AddWithValue("@nom", utilisateur.Nom);
        command.Parameters.AddWithValue("@prenom", utilisateur.Prenom);
        command.Parameters.AddWithValue("@email", utilisateur.Email);
        command.Parameters.AddWithValue("@role", utilisateur.Role.ToString());
        command.Parameters.AddWithValue("@actif", utilisateur.Actif);
    }

    private static void Executer(MySqlCommand command)
    {
        try
        {
            command.ExecuteNonQuery();
        }
        catch (MySqlException exception) when (exception.Number == (int)MySqlErrorCode.DuplicateKeyEntry)
        {
            throw new EmailDejaUtiliseException(exception);
        }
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
