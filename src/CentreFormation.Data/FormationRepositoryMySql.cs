using CentreFormation.Models;
using MySql.Data.MySqlClient;

namespace CentreFormation.Data;

public class FormationRepositoryMySql : IFormationRepository
{
    private const string Selection = """
        SELECT id, titre, description, duree_heures, prerequis, tarif
        FROM formation
        """;

    private readonly string connectionString;

    public FormationRepositoryMySql(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public List<Formation> GetAll()
    {
        using var connection = new MySqlConnection(connectionString);
        using var command = new MySqlCommand($"{Selection} ORDER BY titre, id", connection);

        connection.Open();
        using var reader = command.ExecuteReader();
        var formations = new List<Formation>();
        while (reader.Read())
        {
            formations.Add(Mapper(reader));
        }

        return formations;
    }

    public Formation? GetById(int id)
    {
        using var connection = new MySqlConnection(connectionString);
        using var command = new MySqlCommand($"{Selection} WHERE id = @id", connection);
        command.Parameters.AddWithValue("@id", id);

        connection.Open();
        using var reader = command.ExecuteReader();
        return reader.Read() ? Mapper(reader) : null;
    }

    public int Insert(Formation formation)
    {
        const string sql = """
            INSERT INTO formation (titre, description, duree_heures, prerequis, tarif)
            VALUES (@titre, @description, @duree, @prerequis, @tarif)
            """;

        using var connection = new MySqlConnection(connectionString);
        using var command = new MySqlCommand(sql, connection);
        AjouterParametres(command, formation);

        connection.Open();
        command.ExecuteNonQuery();
        return (int)command.LastInsertedId;
    }

    public void Update(Formation formation)
    {
        const string sql = """
            UPDATE formation
            SET titre = @titre, description = @description, duree_heures = @duree,
                prerequis = @prerequis, tarif = @tarif
            WHERE id = @id
            """;

        using var connection = new MySqlConnection(connectionString);
        using var command = new MySqlCommand(sql, connection);
        AjouterParametres(command, formation);
        command.Parameters.AddWithValue("@id", formation.Id);

        connection.Open();
        command.ExecuteNonQuery();
    }

    private static void AjouterParametres(MySqlCommand command, Formation formation)
    {
        command.Parameters.AddWithValue("@titre", formation.Titre);
        command.Parameters.AddWithValue("@description", formation.Description);
        command.Parameters.AddWithValue("@duree", formation.DureeHeures);
        command.Parameters.AddWithValue("@prerequis", formation.Prerequis);
        command.Parameters.AddWithValue("@tarif", formation.Tarif);
    }

    private static Formation Mapper(MySqlDataReader reader) => new()
    {
        Id = reader.GetInt32("id"),
        Titre = reader.GetString("titre"),
        Description = reader.GetString("description"),
        DureeHeures = reader.GetInt32("duree_heures"),
        Prerequis = reader.GetString("prerequis"),
        Tarif = reader.GetDecimal("tarif")
    };
}
