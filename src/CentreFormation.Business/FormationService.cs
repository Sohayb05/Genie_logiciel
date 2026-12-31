using CentreFormation.Models;
using MySql.Data.MySqlClient;

namespace CentreFormation.Business;

public class FormationService
{
    private const int LongueurMaximaleTitre = 150;
    private const int LongueurMaximaleTexte = 5000;

    private const string Selection = """
        SELECT id, titre, description, duree_heures, prerequis, tarif
        FROM formation
        """;

    // Initialisée au démarrage dans Program.cs
    public static string ConnectionString { get; set; } = "";

    private MySqlConnection GetConnection()
    {
        var connection = new MySqlConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    public List<Formation> GetFormations()
    {
        using var connection = GetConnection();
        using var cmd = new MySqlCommand($"{Selection} ORDER BY titre, id", connection);

        using var reader = cmd.ExecuteReader();
        var formations = new List<Formation>();
        while (reader.Read())
        {
            formations.Add(ReadFormation(reader));
        }

        return formations;
    }

    /// <summary>Renvoie la formation, ou null si elle n'existe pas.</summary>
    public Formation? GetFormation(int id)
    {
        using var connection = GetConnection();
        using var cmd = new MySqlCommand($"{Selection} WHERE id = @id", connection);
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? ReadFormation(reader) : null;
    }

    /// <summary>Ajoute une formation et renvoie son identifiant.</summary>
    /// <exception cref="MetierException">Une valeur est invalide.</exception>
    public int AjouterFormation(Formation formation)
    {
        Controler(formation);

        const string sql = """
            INSERT INTO formation (titre, description, duree_heures, prerequis, tarif)
            VALUES (@titre, @description, @duree, @prerequis, @tarif)
            """;

        using var connection = GetConnection();
        using var cmd = new MySqlCommand(sql, connection);
        AjouterParametres(cmd, formation);

        cmd.ExecuteNonQuery();
        return (int)cmd.LastInsertedId;
    }

    /// <exception cref="MetierException">Une valeur est invalide ou la formation n'existe pas.</exception>
    public void ModifierFormation(Formation formation)
    {
        if (GetFormation(formation.Id) == null)
        {
            throw new MetierException("Cette formation n'existe pas.");
        }

        Controler(formation);

        const string sql = """
            UPDATE formation
            SET titre = @titre, description = @description, duree_heures = @duree,
                prerequis = @prerequis, tarif = @tarif
            WHERE id = @id
            """;

        using var connection = GetConnection();
        using var cmd = new MySqlCommand(sql, connection);
        AjouterParametres(cmd, formation);
        cmd.Parameters.AddWithValue("@id", formation.Id);

        cmd.ExecuteNonQuery();
    }

    private static void Controler(Formation formation)
    {
        formation.Titre = formation.Titre.Trim();
        formation.Description = formation.Description.Trim();
        formation.Prerequis = formation.Prerequis.Trim();

        var erreurs = new List<ErreurMetier>();
        if (formation.Titre.Length == 0)
        {
            erreurs.Add(new ErreurMetier(nameof(Formation.Titre), "Le titre est obligatoire."));
        }
        else if (formation.Titre.Length > LongueurMaximaleTitre)
        {
            erreurs.Add(new ErreurMetier(nameof(Formation.Titre),
                $"Le titre ne doit pas dépasser {LongueurMaximaleTitre} caractères."));
        }

        ControlerTexte(erreurs, nameof(Formation.Description), "La description", formation.Description);
        ControlerTexte(erreurs, nameof(Formation.Prerequis), "Le texte des prérequis", formation.Prerequis);

        if (formation.DureeHeures <= 0)
        {
            erreurs.Add(new ErreurMetier(nameof(Formation.DureeHeures), "La durée doit être supérieure à 0."));
        }

        Controles.Tarif(erreurs, formation.Tarif);
        Controles.Refuser(erreurs);
    }

    private static void ControlerTexte(List<ErreurMetier> erreurs, string champ, string libelle, string valeur)
    {
        if (valeur.Length > LongueurMaximaleTexte)
        {
            erreurs.Add(new ErreurMetier(champ, $"{libelle} ne doit pas dépasser {LongueurMaximaleTexte} caractères."));
        }
    }

    private static void AjouterParametres(MySqlCommand cmd, Formation formation)
    {
        cmd.Parameters.AddWithValue("@titre", formation.Titre);
        cmd.Parameters.AddWithValue("@description", formation.Description);
        cmd.Parameters.AddWithValue("@duree", formation.DureeHeures);
        cmd.Parameters.AddWithValue("@prerequis", formation.Prerequis);
        cmd.Parameters.AddWithValue("@tarif", formation.Tarif);
    }

    private static Formation ReadFormation(MySqlDataReader reader)
    {
        return new Formation
        {
            Id = reader.GetInt32("id"),
            Titre = reader.GetString("titre"),
            Description = reader.GetString("description"),
            DureeHeures = reader.GetInt32("duree_heures"),
            Prerequis = reader.GetString("prerequis"),
            Tarif = reader.GetDecimal("tarif")
        };
    }
}
