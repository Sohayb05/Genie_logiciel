using CentreFormation.Models;
using MySql.Data.MySqlClient;

namespace CentreFormation.Data;

public class SessionRepositoryMySql : ISessionRepository
{
    private const string Selection = """
        SELECT se.id, se.date_debut, se.date_fin, se.tarif, se.nb_places, se.statut,
               f.id AS formation_id, f.titre, f.description, f.duree_heures, f.prerequis,
               f.tarif AS formation_tarif,
               u.id AS formateur_id, u.nom, u.prenom
        FROM session se
        JOIN formation f ON f.id = se.formation_id
        JOIN utilisateur u ON u.id = se.utilisateur_id
        """;

    private readonly string connectionString;

    public SessionRepositoryMySql(string connectionString)
    {
        this.connectionString = connectionString;
    }

    public List<Session> GetAll()
    {
        using var connection = new MySqlConnection(connectionString);
        using var command = new MySqlCommand($"{Selection} ORDER BY se.date_debut DESC, se.id DESC", connection);

        connection.Open();
        return LireSessions(command);
    }

    public List<Session> GetByFormateur(int formateurId, StatutSession statut)
    {
        using var connection = new MySqlConnection(connectionString);
        using var command = new MySqlCommand(
            $"{Selection} WHERE se.utilisateur_id = @formateur AND se.statut = @statut ORDER BY se.date_debut, se.id",
            connection);
        command.Parameters.AddWithValue("@formateur", formateurId);
        command.Parameters.AddWithValue("@statut", statut.ToString());

        connection.Open();
        List<Session> sessions = LireSessions(command);
        foreach (Session session in sessions)
        {
            session.Seances = LireSeances(connection, session.Id);
        }

        return sessions;
    }

    public List<Session> GetPubliees(int decalage, int nombre)
    {
        using var connection = new MySqlConnection(connectionString);
        using var command = new MySqlCommand(
            $"{Selection} WHERE se.statut = 'Publiee' ORDER BY se.date_debut, se.id LIMIT @nombre OFFSET @decalage",
            connection);
        command.Parameters.AddWithValue("@nombre", nombre);
        command.Parameters.AddWithValue("@decalage", decalage);

        connection.Open();
        return LireSessions(command);
    }

    public int CompterPubliees()
    {
        using var connection = new MySqlConnection(connectionString);
        using var command = new MySqlCommand("SELECT COUNT(*) FROM session WHERE statut = 'Publiee'", connection);

        connection.Open();
        return Convert.ToInt32(command.ExecuteScalar());
    }

    public Session? GetById(int id)
    {
        using var connection = new MySqlConnection(connectionString);
        using var command = new MySqlCommand($"{Selection} WHERE se.id = @id", connection);
        command.Parameters.AddWithValue("@id", id);

        connection.Open();
        Session? session = LireSessions(command).SingleOrDefault();
        if (session is not null)
        {
            session.Seances = LireSeances(connection, id);
        }

        return session;
    }

    public List<Seance> GetSeancesEnConflit(Session session)
    {
        using var connection = new MySqlConnection(connectionString);
        connection.Open();
        return ChercherConflits(connection, null, session);
    }

    public int Insert(Session session)
    {
        const string sql = """
            INSERT INTO session (formation_id, utilisateur_id, date_debut, date_fin, tarif, nb_places, statut)
            VALUES (@formation, @formateur, @debut, @fin, @tarif, @places, @statut)
            """;

        using var connection = new MySqlConnection(connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();
        ReserverOuRefuser(connection, transaction, session);

        using var command = new MySqlCommand(sql, connection, transaction);
        AjouterParametres(command, session);
        command.ExecuteNonQuery();
        int id = (int)command.LastInsertedId;

        InsererSeances(connection, transaction, id, session.Seances);
        transaction.Commit();
        return id;
    }

    public bool UpdateRefusee(Session session)
    {
        const string sql = """
            UPDATE session
            SET formation_id = @formation, utilisateur_id = @formateur, date_debut = @debut, date_fin = @fin,
                tarif = @tarif, nb_places = @places, statut = @statut
            WHERE id = @id AND statut = 'Refusee'
            """;

        using var connection = new MySqlConnection(connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();
        ReserverOuRefuser(connection, transaction, session);

        using var command = new MySqlCommand(sql, connection, transaction);
        AjouterParametres(command, session);
        command.Parameters.AddWithValue("@id", session.Id);
        if (command.ExecuteNonQuery() == 0)
        {
            return false;
        }

        using var suppression = new MySqlCommand("DELETE FROM seance WHERE session_id = @id", connection, transaction);
        suppression.Parameters.AddWithValue("@id", session.Id);
        suppression.ExecuteNonQuery();

        InsererSeances(connection, transaction, session.Id, session.Seances);
        transaction.Commit();
        return true;
    }

    public bool UpdateStatut(int id, StatutSession attendu, StatutSession nouveau)
    {
        using var connection = new MySqlConnection(connectionString);
        using var command = new MySqlCommand(
            "UPDATE session SET statut = @nouveau WHERE id = @id AND statut = @attendu", connection);
        command.Parameters.AddWithValue("@nouveau", nouveau.ToString());
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@attendu", attendu.ToString());

        connection.Open();
        return command.ExecuteNonQuery() == 1;
    }

    /// <summary>
    /// Verrouille le formateur et les salles, puis cherche à nouveau les conflits : deux sessions
    /// enregistrées au même moment ne peuvent donc pas réserver la même salle (RG01).
    /// Les verrous sont toujours pris dans le même ordre, pour éviter un interblocage.
    /// </summary>
    private static void ReserverOuRefuser(MySqlConnection connection, MySqlTransaction transaction, Session session)
    {
        Verrouiller(connection, transaction, "SELECT id FROM utilisateur WHERE id = @id FOR UPDATE", session.Formateur.Id);
        foreach (int salleId in session.Seances.Select(seance => seance.Salle.Id).Distinct().Order())
        {
            Verrouiller(connection, transaction, "SELECT id FROM salle WHERE id = @id FOR UPDATE", salleId);
        }

        List<Seance> conflits = ChercherConflits(connection, transaction, session);
        if (conflits.Count > 0)
        {
            throw new ConflitReservationException(conflits);
        }
    }

    private static void Verrouiller(MySqlConnection connection, MySqlTransaction transaction, string sql, int id)
    {
        using var command = new MySqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteScalar();
    }

    private static List<Seance> ChercherConflits(
        MySqlConnection connection, MySqlTransaction? transaction, Session session)
    {
        if (session.Seances.Count == 0)
        {
            return [];
        }

        using var command = new MySqlCommand { Connection = connection, Transaction = transaction };
        command.Parameters.AddWithValue("@session", session.Id);
        command.Parameters.AddWithValue("@formateur", session.Formateur.Id);

        // Seuls les noms des paramètres sont ajoutés au texte de la requête, jamais une valeur saisie.
        var conditions = new List<string>();
        for (int i = 0; i < session.Seances.Count; i++)
        {
            conditions.Add(
                $"(s.debut < @fin{i} AND s.fin > @debut{i} AND (s.salle_id = @salle{i} OR se.utilisateur_id = @formateur))");
            command.Parameters.AddWithValue($"@debut{i}", session.Seances[i].Debut);
            command.Parameters.AddWithValue($"@fin{i}", session.Seances[i].Fin);
            command.Parameters.AddWithValue($"@salle{i}", session.Seances[i].Salle.Id);
        }

        command.CommandText = $"""
            SELECT s.id, s.debut, s.fin, sa.id AS salle_id, sa.nom AS salle_nom, sa.capacite,
                   se.id AS session_id, f.titre, u.id AS formateur_id, u.nom, u.prenom
            FROM seance s
            JOIN session se ON se.id = s.session_id
            JOIN salle sa ON sa.id = s.salle_id
            JOIN formation f ON f.id = se.formation_id
            JOIN utilisateur u ON u.id = se.utilisateur_id
            WHERE se.statut <> 'Refusee'
              AND se.id <> @session
              AND ({string.Join(" OR ", conditions)})
            ORDER BY s.debut, s.id
            """;

        using var reader = command.ExecuteReader();
        var conflits = new List<Seance>();
        while (reader.Read())
        {
            Seance seance = MapperSeance(reader);
            seance.Session = new Session
            {
                Id = reader.GetInt32("session_id"),
                Formation = new Formation { Titre = reader.GetString("titre") },
                Formateur = MapperFormateur(reader)
            };
            conflits.Add(seance);
        }

        return conflits;
    }

    private static void InsererSeances(
        MySqlConnection connection, MySqlTransaction transaction, int sessionId, List<Seance> seances)
    {
        foreach (Seance seance in seances)
        {
            using var command = new MySqlCommand(
                "INSERT INTO seance (session_id, salle_id, debut, fin) VALUES (@session, @salle, @debut, @fin)",
                connection, transaction);
            command.Parameters.AddWithValue("@session", sessionId);
            command.Parameters.AddWithValue("@salle", seance.Salle.Id);
            command.Parameters.AddWithValue("@debut", seance.Debut);
            command.Parameters.AddWithValue("@fin", seance.Fin);
            command.ExecuteNonQuery();
        }
    }

    private static void AjouterParametres(MySqlCommand command, Session session)
    {
        command.Parameters.AddWithValue("@formation", session.Formation.Id);
        command.Parameters.AddWithValue("@formateur", session.Formateur.Id);
        command.Parameters.AddWithValue("@debut", session.DateDebut.Date);
        command.Parameters.AddWithValue("@fin", session.DateFin.Date);
        command.Parameters.AddWithValue("@tarif", session.Tarif);
        command.Parameters.AddWithValue("@places", session.NbPlaces);
        command.Parameters.AddWithValue("@statut", session.Statut.ToString());
    }

    private static List<Session> LireSessions(MySqlCommand command)
    {
        using var reader = command.ExecuteReader();
        var sessions = new List<Session>();
        while (reader.Read())
        {
            sessions.Add(new Session
            {
                Id = reader.GetInt32("id"),
                DateDebut = reader.GetDateTime("date_debut"),
                DateFin = reader.GetDateTime("date_fin"),
                Tarif = reader.GetDecimal("tarif"),
                NbPlaces = reader.GetInt32("nb_places"),
                Statut = Enum.Parse<StatutSession>(reader.GetString("statut")),
                Formation = new Formation
                {
                    Id = reader.GetInt32("formation_id"),
                    Titre = reader.GetString("titre"),
                    Description = reader.GetString("description"),
                    DureeHeures = reader.GetInt32("duree_heures"),
                    Prerequis = reader.GetString("prerequis"),
                    Tarif = reader.GetDecimal("formation_tarif")
                },
                Formateur = MapperFormateur(reader)
            });
        }

        return sessions;
    }

    private static List<Seance> LireSeances(MySqlConnection connection, int sessionId)
    {
        const string sql = """
            SELECT s.id, s.debut, s.fin, sa.id AS salle_id, sa.nom AS salle_nom, sa.capacite
            FROM seance s
            JOIN salle sa ON sa.id = s.salle_id
            WHERE s.session_id = @session
            ORDER BY s.debut, s.id
            """;

        using var command = new MySqlCommand(sql, connection);
        command.Parameters.AddWithValue("@session", sessionId);
        using var reader = command.ExecuteReader();
        var seances = new List<Seance>();
        while (reader.Read())
        {
            seances.Add(MapperSeance(reader));
        }

        return seances;
    }

    private static Seance MapperSeance(MySqlDataReader reader) => new()
    {
        Id = reader.GetInt32("id"),
        Debut = reader.GetDateTime("debut"),
        Fin = reader.GetDateTime("fin"),
        Salle = new Salle
        {
            Id = reader.GetInt32("salle_id"),
            Nom = reader.GetString("salle_nom"),
            Capacite = reader.GetInt32("capacite")
        }
    };

    // L'e-mail et le mot de passe haché ne sont pas lus : une session n'en a pas besoin.
    private static Utilisateur MapperFormateur(MySqlDataReader reader) => new()
    {
        Id = reader.GetInt32("formateur_id"),
        Nom = reader.GetString("nom"),
        Prenom = reader.GetString("prenom"),
        Role = Role.Formateur
    };
}
