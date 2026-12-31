using CentreFormation.Business;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;

namespace CentreFormation.Tests;

/// <summary>Vide la base de test avant chaque test. Ne touche jamais à la base de l'application.</summary>
public abstract class BaseDeTest
{
    private const string NomBase = "centre_formation_test";

    private static readonly string? ConnectionString = new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.Tests.Local.json", optional: true)
        .Build()
        .GetConnectionString("MySqlConnection");

    [TestInitialize]
    public void ViderLaBase()
    {
        if (string.IsNullOrEmpty(ConnectionString))
        {
            Assert.Inconclusive("Base de test non configurée : voir src/README.md.");
        }

        // Sécurité : les tests effacent les données.
        if (new MySqlConnectionStringBuilder(ConnectionString).Database != NomBase)
        {
            Assert.Fail($"Les tests doivent utiliser la base « {NomBase} ».");
        }

        CompteService.ConnectionString = ConnectionString;
        FormationService.ConnectionString = ConnectionString;
        SalleService.ConnectionString = ConnectionString;
        SessionService.ConnectionString = ConnectionString;

        Executer("DELETE FROM seance");
        Executer("DELETE FROM session");
        Executer("DELETE FROM formation");
        Executer("DELETE FROM salle");
        Executer("DELETE FROM utilisateur");
    }

    protected static void Executer(string sql, params (string Nom, object Valeur)[] parametres)
    {
        using var connection = new MySqlConnection(ConnectionString);
        connection.Open();
        using var cmd = new MySqlCommand(sql, connection);
        foreach (var (nom, valeur) in parametres)
        {
            cmd.Parameters.AddWithValue(nom, valeur);
        }

        cmd.ExecuteNonQuery();
    }
}
