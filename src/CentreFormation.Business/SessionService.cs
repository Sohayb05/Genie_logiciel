using CentreFormation.Models;
using MySql.Data.MySqlClient;

namespace CentreFormation.Business;

public class SessionService
{
    public const int SessionsParPage = 10;

    private const string Selection = """
        SELECT se.id, se.date_debut, se.date_fin, se.tarif, se.nb_places, se.statut,
               f.id AS formation_id, f.titre, f.description, f.duree_heures, f.prerequis,
               f.tarif AS formation_tarif,
               u.id AS formateur_id, u.nom, u.prenom
        FROM session se
        JOIN formation f ON f.id = se.formation_id
        JOIN utilisateur u ON u.id = se.utilisateur_id
        """;

    // Initialisée au démarrage dans Program.cs
    public static string ConnectionString { get; set; } = "";

    private MySqlConnection GetConnection()
    {
        var connection = new MySqlConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    public List<Session> GetSessions()
    {
        using var connection = GetConnection();
        using var cmd = new MySqlCommand($"{Selection} ORDER BY se.date_debut DESC, se.id DESC", connection);

        return LireSessions(cmd);
    }

    /// <summary>Renvoie la session avec ses séances, ou null si elle n'existe pas.</summary>
    public Session? GetSession(int id)
    {
        using var connection = GetConnection();
        using var cmd = new MySqlCommand($"{Selection} WHERE se.id = @id", connection);
        cmd.Parameters.AddWithValue("@id", id);

        Session? session = LireSessions(cmd).SingleOrDefault();
        if (session is not null)
        {
            session.Seances = LireSeances(connection, id);
        }

        return session;
    }

    /// <summary>Renvoie les séances qui occupent déjà la salle ou le formateur aux mêmes horaires.</summary>
    public List<Seance> GetConflits(Session session)
    {
        using var connection = GetConnection();
        return ChercherConflits(connection, null, session);
    }

    /// <summary>
    /// Renvoie une page des sessions publiées. Un numéro de page hors limites est ramené à la page la plus proche.
    /// </summary>
    public PageCatalogue GetCatalogue(int page)
    {
        int nombrePages = Math.Max(1, (int)Math.Ceiling(CompterPubliees() / (double)SessionsParPage));
        int numero = Math.Clamp(page, 1, nombrePages);
        return new PageCatalogue(
            GetPubliees((numero - 1) * SessionsParPage, SessionsParPage), numero, nombrePages);
    }

    /// <summary>Renvoie une session du catalogue avec ses séances, ou null si elle n'est pas publiée.</summary>
    public Session? GetSessionPubliee(int id) =>
        GetSession(id) is { Statut: StatutSession.Publiee } session ? session : null;

    /// <summary>Renvoie les sessions proposées à ce formateur, en attente de sa réponse.</summary>
    public List<Session> GetPropositions(int formateurId) =>
        GetByFormateur(formateurId, StatutSession.Proposee);

    /// <summary>Enregistre la session au statut « Proposée » et renvoie son identifiant.</summary>
    /// <exception cref="ConflitException">La salle ou le formateur est déjà réservé (RG01).</exception>
    /// <exception cref="MetierException">Une valeur est invalide.</exception>
    public int PlanifierSession(Session session)
    {
        Controler(session);
        session.Statut = StatutSession.Proposee;
        return Insert(session);
    }

    /// <summary>Modifie une session refusée et la propose à nouveau au formateur.</summary>
    /// <exception cref="ConflitException">La salle ou le formateur est déjà réservé (RG01).</exception>
    /// <exception cref="MetierException">Une valeur est invalide ou la session n'est pas refusée.</exception>
    public void ModifierSession(Session session)
    {
        const string message = "Seule une session refusée peut être modifiée.";
        if (GetSession(session.Id) is not { Statut: StatutSession.Refusee })
        {
            throw new MetierException(message);
        }

        Controler(session);
        session.Statut = StatutSession.Proposee;
        if (!UpdateRefusee(session))
        {
            throw new MetierException(message);
        }
    }

    /// <summary>Le formateur accepte ou refuse une session qui lui est proposée.</summary>
    /// <exception cref="AccesInterditException">La session est affectée à un autre formateur (ENF03).</exception>
    /// <exception cref="MetierException">La session n'est plus en attente de réponse.</exception>
    public void RepondreProposition(int sessionId, int formateurId, bool accepte)
    {
        if (GetSession(sessionId) is not Session session || session.Formateur.Id != formateurId)
        {
            throw new AccesInterditException();
        }

        StatutSession reponse = accepte ? StatutSession.Acceptee : StatutSession.Refusee;
        if (!UpdateStatut(sessionId, StatutSession.Proposee, reponse))
        {
            throw new MetierException("Cette session n'est plus en attente de réponse.");
        }
    }

    /// <summary>Valide une session acceptée par le formateur et la publie au catalogue.</summary>
    /// <exception cref="MetierException">La session n'est pas au statut « Acceptée ».</exception>
    public void PublierSession(int sessionId)
    {
        // La session est déjà complète (RG02) : ses valeurs sont contrôlées avant d'être proposée au formateur.
        if (!UpdateStatut(sessionId, StatutSession.Acceptee, StatutSession.Publiee))
        {
            throw new MetierException("Seule une session acceptée par le formateur peut être publiée.");
        }
    }

    /// <summary>Vérifie que la session est complète (RG02) et que ses dates sont cohérentes.</summary>
    private void Controler(Session session)
    {
        var erreurs = new List<ErreurMetier>();

        if (new FormationService().GetFormation(session.Formation.Id) is null)
        {
            erreurs.Add(new ErreurMetier("FormationId", "Choisissez une formation de la liste."));
        }

        if (new CompteService().GetCompte(session.Formateur.Id) is not { Role: Role.Formateur, Actif: true })
        {
            erreurs.Add(new ErreurMetier("FormateurId", "Choisissez un formateur de la liste."));
        }

        if (session.DateDebut.Date < DateTime.Today)
        {
            erreurs.Add(new ErreurMetier("DateDebut", "La date de début ne peut pas être déjà passée."));
        }

        if (session.DateFin.Date < session.DateDebut.Date)
        {
            erreurs.Add(new ErreurMetier("DateFin", "La date de fin ne peut pas être avant la date de début."));
        }

        if (session.NbPlaces <= 0)
        {
            erreurs.Add(new ErreurMetier("NbPlaces", "Le nombre de places doit être supérieur à 0."));
        }

        Controles.Tarif(erreurs, session.Tarif);
        ControlerSeances(erreurs, session);
        Controles.Refuser(erreurs);
    }

    private void ControlerSeances(List<ErreurMetier> erreurs, Session session)
    {
        if (session.Seances.Count == 0)
        {
            erreurs.Add(new ErreurMetier(null, "La session doit avoir au moins une séance."));
        }

        Dictionary<int, Salle> salles = new SalleService().GetSalles().ToDictionary(salle => salle.Id);
        ControlerCapacite(erreurs, session, salles);

        for (int i = 0; i < session.Seances.Count; i++)
        {
            Seance seance = session.Seances[i];
            if (!salles.ContainsKey(seance.Salle.Id))
            {
                erreurs.Add(new ErreurMetier($"Seances[{i}].SalleId", "Choisissez une salle de la liste."));
            }

            if (seance.Fin <= seance.Debut)
            {
                erreurs.Add(new ErreurMetier($"Seances[{i}].Fin", "La fin de la séance doit être après son début."));
            }
            else if (seance.Debut.Date < session.DateDebut.Date || seance.Fin.Date > session.DateFin.Date)
            {
                erreurs.Add(new ErreurMetier($"Seances[{i}].Debut",
                    "La séance doit avoir lieu entre les dates de début et de fin de la session."));
            }
            else if (session.Seances.Take(i).Any(seance.Chevauche))
            {
                // Le formateur ne peut pas animer deux séances en même temps (RG01).
                erreurs.Add(new ErreurMetier($"Seances[{i}].Debut",
                    "Cette séance a lieu en même temps qu'une autre séance de la session."));
            }
        }
    }

    /// <summary>Le nombre de places ne dépasse pas la capacité de la plus petite salle utilisée.</summary>
    private static void ControlerCapacite(List<ErreurMetier> erreurs, Session session, Dictionary<int, Salle> salles)
    {
        Salle? plusPetite = session.Seances
            .Where(seance => salles.ContainsKey(seance.Salle.Id))
            .Select(seance => salles[seance.Salle.Id])
            .MinBy(salle => salle.Capacite);

        if (plusPetite is not null && session.NbPlaces > plusPetite.Capacite)
        {
            erreurs.Add(new ErreurMetier("NbPlaces",
                $"Le nombre de places ne peut pas dépasser la capacité de la salle « {plusPetite.Nom} » ({plusPetite.Capacite} places)."));
        }
    }

    private List<Session> GetByFormateur(int formateurId, StatutSession statut)
    {
        using var connection = GetConnection();
        using var cmd = new MySqlCommand(
            $"{Selection} WHERE se.utilisateur_id = @formateur AND se.statut = @statut ORDER BY se.date_debut, se.id",
            connection);
        cmd.Parameters.AddWithValue("@formateur", formateurId);
        cmd.Parameters.AddWithValue("@statut", statut.ToString());

        List<Session> sessions = LireSessions(cmd);
        foreach (Session session in sessions)
        {
            session.Seances = LireSeances(connection, session.Id);
        }

        return sessions;
    }

    private List<Session> GetPubliees(int decalage, int nombre)
    {
        using var connection = GetConnection();
        using var cmd = new MySqlCommand(
            $"{Selection} WHERE se.statut = 'Publiee' ORDER BY se.date_debut, se.id LIMIT @nombre OFFSET @decalage",
            connection);
        cmd.Parameters.AddWithValue("@nombre", nombre);
        cmd.Parameters.AddWithValue("@decalage", decalage);

        return LireSessions(cmd);
    }

    private int CompterPubliees()
    {
        using var connection = GetConnection();
        using var cmd = new MySqlCommand("SELECT COUNT(*) FROM session WHERE statut = 'Publiee'", connection);

        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    private int Insert(Session session)
    {
        const string sql = """
            INSERT INTO session (formation_id, utilisateur_id, date_debut, date_fin, tarif, nb_places, statut)
            VALUES (@formation, @formateur, @debut, @fin, @tarif, @places, @statut)
            """;

        using var connection = GetConnection();
        using var transaction = connection.BeginTransaction();
        ReserverOuRefuser(connection, transaction, session);

        using var cmd = new MySqlCommand(sql, connection, transaction);
        AjouterParametres(cmd, session);
        cmd.ExecuteNonQuery();
        int id = (int)cmd.LastInsertedId;

        InsererSeances(connection, transaction, id, session.Seances);
        transaction.Commit();
        return id;
    }

    private bool UpdateRefusee(Session session)
    {
        const string sql = """
            UPDATE session
            SET formation_id = @formation, utilisateur_id = @formateur, date_debut = @debut, date_fin = @fin,
                tarif = @tarif, nb_places = @places, statut = @statut
            WHERE id = @id AND statut = 'Refusee'
            """;

        using var connection = GetConnection();
        using var transaction = connection.BeginTransaction();
        ReserverOuRefuser(connection, transaction, session);

        using var cmd = new MySqlCommand(sql, connection, transaction);
        AjouterParametres(cmd, session);
        cmd.Parameters.AddWithValue("@id", session.Id);
        if (cmd.ExecuteNonQuery() == 0)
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

    private bool UpdateStatut(int id, StatutSession attendu, StatutSession nouveau)
    {
        using var connection = GetConnection();
        using var cmd = new MySqlCommand(
            "UPDATE session SET statut = @nouveau WHERE id = @id AND statut = @attendu", connection);
        cmd.Parameters.AddWithValue("@nouveau", nouveau.ToString());
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@attendu", attendu.ToString());

        return cmd.ExecuteNonQuery() == 1;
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
            throw new ConflitException(conflits);
        }
    }

    private static void Verrouiller(MySqlConnection connection, MySqlTransaction transaction, string sql, int id)
    {
        using var cmd = new MySqlCommand(sql, connection, transaction);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteScalar();
    }

    private static List<Seance> ChercherConflits(
        MySqlConnection connection, MySqlTransaction? transaction, Session session)
    {
        if (session.Seances.Count == 0)
        {
            return [];
        }

        using var cmd = new MySqlCommand { Connection = connection, Transaction = transaction };
        cmd.Parameters.AddWithValue("@session", session.Id);
        cmd.Parameters.AddWithValue("@formateur", session.Formateur.Id);

        // Seuls les noms des paramètres sont ajoutés au texte de la requête, jamais une valeur saisie.
        var conditions = new List<string>();
        for (int i = 0; i < session.Seances.Count; i++)
        {
            conditions.Add(
                $"(s.debut < @fin{i} AND s.fin > @debut{i} AND (s.salle_id = @salle{i} OR se.utilisateur_id = @formateur))");
            cmd.Parameters.AddWithValue($"@debut{i}", session.Seances[i].Debut);
            cmd.Parameters.AddWithValue($"@fin{i}", session.Seances[i].Fin);
            cmd.Parameters.AddWithValue($"@salle{i}", session.Seances[i].Salle.Id);
        }

        cmd.CommandText = $"""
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

        using var reader = cmd.ExecuteReader();
        var conflits = new List<Seance>();
        while (reader.Read())
        {
            Seance seance = ReadSeance(reader);
            seance.Session = new Session
            {
                Id = reader.GetInt32("session_id"),
                Formation = new Formation { Titre = reader.GetString("titre") },
                Formateur = ReadFormateur(reader)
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
            using var cmd = new MySqlCommand(
                "INSERT INTO seance (session_id, salle_id, debut, fin) VALUES (@session, @salle, @debut, @fin)",
                connection, transaction);
            cmd.Parameters.AddWithValue("@session", sessionId);
            cmd.Parameters.AddWithValue("@salle", seance.Salle.Id);
            cmd.Parameters.AddWithValue("@debut", seance.Debut);
            cmd.Parameters.AddWithValue("@fin", seance.Fin);
            cmd.ExecuteNonQuery();
        }
    }

    private static void AjouterParametres(MySqlCommand cmd, Session session)
    {
        cmd.Parameters.AddWithValue("@formation", session.Formation.Id);
        cmd.Parameters.AddWithValue("@formateur", session.Formateur.Id);
        cmd.Parameters.AddWithValue("@debut", session.DateDebut.Date);
        cmd.Parameters.AddWithValue("@fin", session.DateFin.Date);
        cmd.Parameters.AddWithValue("@tarif", session.Tarif);
        cmd.Parameters.AddWithValue("@places", session.NbPlaces);
        cmd.Parameters.AddWithValue("@statut", session.Statut.ToString());
    }

    private static List<Session> LireSessions(MySqlCommand cmd)
    {
        using var reader = cmd.ExecuteReader();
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
                Formateur = ReadFormateur(reader)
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

        using var cmd = new MySqlCommand(sql, connection);
        cmd.Parameters.AddWithValue("@session", sessionId);
        using var reader = cmd.ExecuteReader();
        var seances = new List<Seance>();
        while (reader.Read())
        {
            seances.Add(ReadSeance(reader));
        }

        return seances;
    }

    private static Seance ReadSeance(MySqlDataReader reader)
    {
        return new Seance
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
    }

    // L'e-mail et le mot de passe haché ne sont pas lus : une session n'en a pas besoin.
    private static Utilisateur ReadFormateur(MySqlDataReader reader)
    {
        return new Utilisateur
        {
            Id = reader.GetInt32("formateur_id"),
            Nom = reader.GetString("nom"),
            Prenom = reader.GetString("prenom"),
            Role = Role.Formateur
        };
    }
}
