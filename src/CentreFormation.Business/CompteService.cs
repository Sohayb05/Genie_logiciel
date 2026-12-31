using System.Net.Mail;
using CentreFormation.Models;
using MySql.Data.MySqlClient;

namespace CentreFormation.Business;

public class CompteService
{
    public const int LongueurMinimaleMotDePasse = 8;

    private const int LongueurMaximaleNom = 100;
    private const int LongueurMaximaleEmail = 255;

    // Vérifié quand l'e-mail est inconnu : la réponse prend le même temps
    // et ne révèle donc pas si le compte existe.
    private static readonly string HashFactice = HachageMotDePasse.Hacher("compte-inexistant");

    private const string Selection = """
        SELECT id, nom, prenom, email, mot_de_passe_hash, role, actif
        FROM utilisateur
        """;

    // Initialisée au démarrage dans Program.cs
    public static string ConnectionString { get; set; } = "";

    private MySqlConnection GetConnection()
    {
        var connection = new MySqlConnection(ConnectionString);
        connection.Open();
        return connection;
    }

    /// <summary>
    /// Renvoie l'utilisateur si l'e-mail et le mot de passe sont corrects et si le compte est actif.
    /// Renvoie null dans tous les autres cas, sans en préciser la raison.
    /// </summary>
    public Utilisateur? Authentifier(string email, string motDePasse)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(motDePasse))
        {
            return null;
        }

        Utilisateur? utilisateur = GetCompteByEmail(email.Trim());
        if (utilisateur is null)
        {
            HachageMotDePasse.Verifier(motDePasse, HashFactice);
            return null;
        }

        bool motDePasseCorrect = utilisateur.VerifierMotDePasse(motDePasse);
        return motDePasseCorrect && utilisateur.Actif ? utilisateur : null;
    }

    public List<Utilisateur> GetComptes()
    {
        using var connection = GetConnection();
        using var cmd = new MySqlCommand($"{Selection} ORDER BY nom, prenom, id", connection);

        using var reader = cmd.ExecuteReader();
        var utilisateurs = new List<Utilisateur>();
        while (reader.Read())
        {
            utilisateurs.Add(ReadUtilisateur(reader));
        }

        return utilisateurs;
    }

    /// <summary>Renvoie le compte, ou null s'il n'existe pas.</summary>
    public Utilisateur? GetCompte(int id)
    {
        using var connection = GetConnection();
        using var cmd = new MySqlCommand($"{Selection} WHERE id = @id", connection);
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? ReadUtilisateur(reader) : null;
    }

    /// <summary>Renvoie les formateurs dont le compte est actif.</summary>
    public List<Utilisateur> GetFormateurs()
    {
        return GetComptes().Where(compte => compte.Role == Role.Formateur && compte.Actif).ToList();
    }

    /// <summary>Crée un compte actif avec le rôle choisi et renvoie son identifiant.</summary>
    /// <exception cref="MetierException">Une valeur est invalide ou l'e-mail est déjà utilisé.</exception>
    public int CreerCompte(Utilisateur utilisateur, string motDePasse)
    {
        var erreurs = Controler(utilisateur);
        if (string.IsNullOrWhiteSpace(motDePasse) || motDePasse.Length < LongueurMinimaleMotDePasse)
        {
            erreurs.Add(new ErreurMetier("MotDePasse",
                $"Le mot de passe doit contenir au moins {LongueurMinimaleMotDePasse} caractères."));
        }

        Controles.Refuser(erreurs);

        utilisateur.MotDePasseHash = HachageMotDePasse.Hacher(motDePasse);
        utilisateur.Actif = true;
        return Insert(utilisateur);
    }

    /// <summary>Crée le compte d'un visiteur, actif et toujours au rôle stagiaire.</summary>
    /// <exception cref="MetierException">Une valeur est invalide ou l'e-mail est déjà utilisé.</exception>
    public int CreerCompteStagiaire(string nom, string prenom, string email, string motDePasse) =>
        CreerCompte(
            new Utilisateur { Nom = nom, Prenom = prenom, Email = email, Role = Role.Stagiaire },
            motDePasse);

    /// <summary>Modifie le nom, le prénom, l'e-mail et le rôle d'un compte.</summary>
    /// <exception cref="MetierException">Une valeur est invalide ou l'e-mail est déjà utilisé.</exception>
    public void ModifierCompte(Utilisateur utilisateur)
    {
        Utilisateur existant = GetExistant(utilisateur.Id);
        Controles.Refuser(Controler(utilisateur));

        existant.Nom = utilisateur.Nom;
        existant.Prenom = utilisateur.Prenom;
        existant.Email = utilisateur.Email;
        existant.Role = utilisateur.Role;
        Update(existant);
    }

    /// <summary>Désactive un compte : son propriétaire ne peut plus se connecter.</summary>
    public void DesactiverCompte(int id)
    {
        Utilisateur compte = GetExistant(id);
        compte.Actif = false;
        Update(compte);
    }

    private Utilisateur GetExistant(int id) =>
        GetCompte(id) ?? throw new MetierException("Ce compte n'existe pas.");

    private List<ErreurMetier> Controler(Utilisateur utilisateur)
    {
        utilisateur.Nom = utilisateur.Nom.Trim();
        utilisateur.Prenom = utilisateur.Prenom.Trim();
        utilisateur.Email = utilisateur.Email.Trim();

        var erreurs = new List<ErreurMetier>();
        ControlerNom(erreurs, nameof(Utilisateur.Nom), "Le nom", utilisateur.Nom);
        ControlerNom(erreurs, nameof(Utilisateur.Prenom), "Le prénom", utilisateur.Prenom);

        if (!EstEmailValide(utilisateur.Email))
        {
            erreurs.Add(new ErreurMetier(nameof(Utilisateur.Email), "L'adresse e-mail n'est pas valide."));
        }
        else if (GetCompteByEmail(utilisateur.Email) is Utilisateur autre && autre.Id != utilisateur.Id)
        {
            erreurs.Add(ErreurEmailDejaUtilise());
        }

        if (!Enum.IsDefined(utilisateur.Role))
        {
            erreurs.Add(new ErreurMetier(nameof(Utilisateur.Role), "Choisissez un rôle de la liste."));
        }

        return erreurs;
    }

    private static void ControlerNom(List<ErreurMetier> erreurs, string champ, string libelle, string valeur)
    {
        if (valeur.Length == 0)
        {
            erreurs.Add(new ErreurMetier(champ, $"{libelle} est obligatoire."));
        }
        else if (valeur.Length > LongueurMaximaleNom)
        {
            erreurs.Add(new ErreurMetier(champ, $"{libelle} ne doit pas dépasser {LongueurMaximaleNom} caractères."));
        }
    }

    private static bool EstEmailValide(string email) =>
        email.Length <= LongueurMaximaleEmail
        && MailAddress.TryCreate(email, out MailAddress? adresse)
        && adresse.Address == email;

    private static ErreurMetier ErreurEmailDejaUtilise() =>
        new(nameof(Utilisateur.Email), "Cette adresse e-mail est déjà utilisée par un autre compte.");

    private Utilisateur? GetCompteByEmail(string email)
    {
        using var connection = GetConnection();
        using var cmd = new MySqlCommand($"{Selection} WHERE email = @email", connection);
        cmd.Parameters.AddWithValue("@email", email);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? ReadUtilisateur(reader) : null;
    }

    private int Insert(Utilisateur utilisateur)
    {
        const string sql = """
            INSERT INTO utilisateur (nom, prenom, email, mot_de_passe_hash, role, actif)
            VALUES (@nom, @prenom, @email, @hash, @role, @actif)
            """;

        using var connection = GetConnection();
        using var cmd = new MySqlCommand(sql, connection);
        AjouterParametres(cmd, utilisateur);
        cmd.Parameters.AddWithValue("@hash", utilisateur.MotDePasseHash);

        Executer(cmd);
        return (int)cmd.LastInsertedId;
    }

    private void Update(Utilisateur utilisateur)
    {
        const string sql = """
            UPDATE utilisateur
            SET nom = @nom, prenom = @prenom, email = @email, role = @role, actif = @actif
            WHERE id = @id
            """;

        using var connection = GetConnection();
        using var cmd = new MySqlCommand(sql, connection);
        AjouterParametres(cmd, utilisateur);
        cmd.Parameters.AddWithValue("@id", utilisateur.Id);

        Executer(cmd);
    }

    private static void AjouterParametres(MySqlCommand cmd, Utilisateur utilisateur)
    {
        cmd.Parameters.AddWithValue("@nom", utilisateur.Nom);
        cmd.Parameters.AddWithValue("@prenom", utilisateur.Prenom);
        cmd.Parameters.AddWithValue("@email", utilisateur.Email);
        cmd.Parameters.AddWithValue("@role", utilisateur.Role.ToString());
        cmd.Parameters.AddWithValue("@actif", utilisateur.Actif);
    }

    // Le contrôle du service ne suffit pas si deux personnes utilisent le même e-mail au même moment :
    // la contrainte d'unicité de la base tranche.
    private static void Executer(MySqlCommand cmd)
    {
        try
        {
            cmd.ExecuteNonQuery();
        }
        catch (MySqlException exception) when (exception.Number == (int)MySqlErrorCode.DuplicateKeyEntry)
        {
            throw new MetierException([ErreurEmailDejaUtilise()]);
        }
    }

    private static Utilisateur ReadUtilisateur(MySqlDataReader reader)
    {
        return new Utilisateur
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
}
