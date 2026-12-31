using CentreFormation.Models;
using MySql.Data.MySqlClient;

namespace CentreFormation.Data;

public class SalleRepositoryMySql : ISalleRepository
{
    public List<Salle> GetAll()
    {
        using var connection = BaseDonnees.GetConnection();
        using var command = new MySqlCommand("SELECT id, nom, capacite FROM salle ORDER BY nom, id", connection);

        using var reader = command.ExecuteReader();
        var salles = new List<Salle>();
        while (reader.Read())
        {
            salles.Add(Mapper(reader));
        }

        return salles;
    }

    public Salle? GetById(int id)
    {
        using var connection = BaseDonnees.GetConnection();
        using var command = new MySqlCommand("SELECT id, nom, capacite FROM salle WHERE id = @id", connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        return reader.Read() ? Mapper(reader) : null;
    }

    public int Insert(Salle salle)
    {
        using var connection = BaseDonnees.GetConnection();
        using var command = new MySqlCommand(
            "INSERT INTO salle (nom, capacite) VALUES (@nom, @capacite)", connection);
        command.Parameters.AddWithValue("@nom", salle.Nom);
        command.Parameters.AddWithValue("@capacite", salle.Capacite);

        command.ExecuteNonQuery();
        return (int)command.LastInsertedId;
    }

    public void Update(Salle salle)
    {
        using var connection = BaseDonnees.GetConnection();
        using var command = new MySqlCommand(
            "UPDATE salle SET nom = @nom, capacite = @capacite WHERE id = @id", connection);
        command.Parameters.AddWithValue("@nom", salle.Nom);
        command.Parameters.AddWithValue("@capacite", salle.Capacite);
        command.Parameters.AddWithValue("@id", salle.Id);

        command.ExecuteNonQuery();
    }

    private static Salle Mapper(MySqlDataReader reader) => new()
    {
        Id = reader.GetInt32("id"),
        Nom = reader.GetString("nom"),
        Capacite = reader.GetInt32("capacite")
    };
}
