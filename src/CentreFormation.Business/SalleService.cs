using CentreFormation.Models;
using MySql.Data.MySqlClient;

namespace CentreFormation.Business;

public class SalleService
{
    private const int LongueurMaximaleNom = 100;

    // Initialisée au démarrage dans Program.cs
    public static string ConnectionString { get; set; } = "";

    private MySqlConnection GetConnection()
    {
        var connection = new MySqlConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    public List<Salle> GetSalles()
    {
        var salles = new List<Salle>();
        using var connection = GetConnection();
        using var cmd = new MySqlCommand("SELECT id, nom, capacite FROM salle ORDER BY nom, id", connection);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            salles.Add(ReadSalle(reader));
        }

        return salles;
    }

    /// <summary>Renvoie la salle, ou null si elle n'existe pas.</summary>
    public Salle? GetSalle(int id)
    {
        using var connection = GetConnection();
        using var cmd = new MySqlCommand("SELECT id, nom, capacite FROM salle WHERE id = @id", connection);
        cmd.Parameters.AddWithValue("@id", id);
        using var reader = cmd.ExecuteReader();
        return reader.Read() ? ReadSalle(reader) : null;
    }

    /// <summary>Ajoute une salle et renvoie son identifiant.</summary>
    /// <exception cref="MetierException">Une valeur est invalide.</exception>
    public int AjouterSalle(Salle salle)
    {
        Controler(salle);

        using var connection = GetConnection();
        using var cmd = new MySqlCommand("INSERT INTO salle (nom, capacite) VALUES (@nom, @capacite)", connection);
        cmd.Parameters.AddWithValue("@nom", salle.Nom);
        cmd.Parameters.AddWithValue("@capacite", salle.Capacite);
        cmd.ExecuteNonQuery();
        return (int)cmd.LastInsertedId;
    }

    /// <exception cref="MetierException">Une valeur est invalide ou la salle n'existe pas.</exception>
    public void ModifierSalle(Salle salle)
    {
        if (GetSalle(salle.Id) == null)
        {
            throw new MetierException("Cette salle n'existe pas.");
        }

        Controler(salle);

        using var connection = GetConnection();
        using var cmd = new MySqlCommand("UPDATE salle SET nom = @nom, capacite = @capacite WHERE id = @id", connection);
        cmd.Parameters.AddWithValue("@nom", salle.Nom);
        cmd.Parameters.AddWithValue("@capacite", salle.Capacite);
        cmd.Parameters.AddWithValue("@id", salle.Id);
        cmd.ExecuteNonQuery();
    }

    private static void Controler(Salle salle)
    {
        salle.Nom = salle.Nom.Trim();

        var erreurs = new List<ErreurMetier>();
        if (salle.Nom.Length == 0)
        {
            erreurs.Add(new ErreurMetier("Nom", "Le nom est obligatoire."));
        }
        else if (salle.Nom.Length > LongueurMaximaleNom)
        {
            erreurs.Add(new ErreurMetier("Nom", $"Le nom ne doit pas dépasser {LongueurMaximaleNom} caractères."));
        }

        if (salle.Capacite <= 0)
        {
            erreurs.Add(new ErreurMetier("Capacite", "La capacité doit être supérieure à 0."));
        }

        Controles.Refuser(erreurs);
    }

    private static Salle ReadSalle(MySqlDataReader reader)
    {
        return new Salle
        {
            Id = reader.GetInt32("id"),
            Nom = reader.GetString("nom"),
            Capacite = reader.GetInt32("capacite")
        };
    }
}
