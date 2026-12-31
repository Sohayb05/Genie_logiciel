using CentreFormation.Business;
using CentreFormation.Models;

namespace CentreFormation.Tests;

[TestClass]
public class SessionServiceTests : BaseDeTest
{
    private const int Sara = 1;
    private const int Ali = 2;
    private const int FormateurInactif = 3;
    private const int Agent = 4;
    private const int SalleA = 1;
    private const int SalleB = 2;

    // Toujours un lundi à venir : une session ne peut pas commencer à une date passée.
    private static readonly DateTime Lundi = DateTime.Today.AddDays(8 - (int)DateTime.Today.DayOfWeek);

    private readonly SessionService service = new SessionService();

    [TestInitialize]
    public void Preparer()
    {
        Executer("INSERT INTO formation (id, titre, description, duree_heures, prerequis, tarif) VALUES (1, 'C#', '', 35, '', 450)");
        Executer("INSERT INTO salle (id, nom, capacite) VALUES (1, 'Salle A', 20), (2, 'Salle B', 12)");
        Executer("""
            INSERT INTO utilisateur (id, nom, prenom, email, mot_de_passe_hash, role, actif) VALUES
            (1, 'Test', 'Sara', 'sara@exemple.test', '', 'Formateur', TRUE),
            (2, 'Test', 'Ali', 'ali@exemple.test', '', 'Formateur', TRUE),
            (3, 'Test', 'Inactif', 'inactif@exemple.test', '', 'Formateur', FALSE),
            (4, 'Test', 'Agent', 'agent@exemple.test', '', 'AgentAdministratif', TRUE)
            """);
    }

    private static void AjouterSession(int id, StatutSession statut) =>
        Executer("""
            INSERT INTO session (id, formation_id, utilisateur_id, date_debut, date_fin, tarif, nb_places, statut)
            VALUES (@id, 1, 1, '2027-02-01', '2027-02-05', 450, 10, @statut)
            """, ("@id", id), ("@statut", statut.ToString()));

    private static Seance Seance(int salle, int heureDebut, int heureFin, int jour = 0) => new()
    {
        Salle = new Salle { Id = salle },
        Debut = Lundi.AddDays(jour).AddHours(heureDebut),
        Fin = Lundi.AddDays(jour).AddHours(heureFin)
    };

    private static Session Nouvelle(int formateur = Sara, params Seance[] seances) => new()
    {
        Formation = new Formation { Id = 1 },
        Formateur = new Utilisateur { Id = formateur },
        DateDebut = Lundi,
        DateFin = Lundi.AddDays(4),
        Tarif = 450,
        NbPlaces = 10,
        Seances = seances.Length > 0 ? [.. seances] : [Seance(SalleA, 9, 12)]
    };

    private void VerifierErreur(string? champ, Session session)
    {
        var exception = Assert.ThrowsExactly<MetierException>(() => service.PlanifierSession(session));
        Assert.AreEqual(champ, exception.Erreurs.Single().Champ);
        Assert.IsEmpty(service.GetSessions());
    }

    [TestMethod]
    public void PlanifierSession_SansConflit_EstProposee()
    {
        Session session = Nouvelle();
        session.Statut = StatutSession.Publiee;

        int id = service.PlanifierSession(session);

        Assert.AreEqual(id, service.GetSessions().Single().Id);
        Assert.AreEqual(StatutSession.Proposee, service.GetSessions().Single().Statut);
    }

    [TestMethod]
    [DataRow(Ali, SalleA, DisplayName = "Salle occupée")]
    [DataRow(Sara, SalleB, DisplayName = "Formateur occupé")]
    public void PlanifierSession_SalleOuFormateurOccupe_EstRefusee(int formateur, int salle)
    {
        service.PlanifierSession(Nouvelle());

        var exception = Assert.ThrowsExactly<ConflitException>(
            () => service.PlanifierSession(Nouvelle(formateur, Seance(salle, 11, 14))));

        Assert.HasCount(1, exception.Conflits);
        Assert.HasCount(1, service.GetSessions());
    }

    [TestMethod]
    [DataRow(Ali, SalleB, 9, 12, DisplayName = "Autre salle et autre formateur")]
    [DataRow(Sara, SalleA, 12, 14, DisplayName = "Séance juste après")]
    [DataRow(Sara, SalleA, 7, 9, DisplayName = "Séance juste avant")]
    public void PlanifierSession_RessourcesLibres_EstAcceptee(int formateur, int salle, int debut, int fin)
    {
        service.PlanifierSession(Nouvelle());
        service.PlanifierSession(Nouvelle(formateur, Seance(salle, debut, fin)));

        Assert.HasCount(2, service.GetSessions());
    }

    [TestMethod]
    public void PlanifierSession_EnMemeTemps_UneSeuleEstEnregistree()
    {
        int refus = 0;
        Parallel.For(0, 8, _ =>
        {
            try
            {
                new SessionService().PlanifierSession(Nouvelle());
            }
            catch (ConflitException)
            {
                Interlocked.Increment(ref refus);
            }
        });

        Assert.AreEqual(7, refus);
        Assert.HasCount(1, service.GetSessions());
    }

    [TestMethod]
    public void PlanifierSession_DateDeFinAvantLeDebut_SignaleLeChamp()
    {
        Session session = Nouvelle();
        session.DateFin = Lundi.AddDays(-1);

        var exception = Assert.ThrowsExactly<MetierException>(() => service.PlanifierSession(session));

        Assert.Contains("DateFin", exception.Erreurs.Select(erreur => erreur.Champ));
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public void PlanifierSession_SansPlace_SignaleLeChamp(int places)
    {
        Session session = Nouvelle();
        session.NbPlaces = places;
        VerifierErreur("NbPlaces", session);
    }

    [TestMethod]
    public void PlanifierSession_PlusDePlacesQueLaSalle_SignaleLeChamp()
    {
        Session session = Nouvelle(Sara, Seance(SalleB, 9, 12));
        session.NbPlaces = 13;
        VerifierErreur("NbPlaces", session);
    }

    [TestMethod]
    public void PlanifierSession_PlusieursSalles_LaPlusPetiteLimiteLesPlaces()
    {
        Session session = Nouvelle(Sara, Seance(SalleA, 9, 12), Seance(SalleB, 13, 16));
        session.NbPlaces = 13;
        VerifierErreur("NbPlaces", session);
    }

    [TestMethod]
    public void PlanifierSession_AutantDePlacesQueLaSalle_EstAcceptee()
    {
        Session session = Nouvelle(Sara, Seance(SalleB, 9, 12));
        session.NbPlaces = 12;

        Assert.IsGreaterThan(0, service.PlanifierSession(session));
    }

    [TestMethod]
    public void PlanifierSession_DateDeDebutPassee_SignaleLeChamp()
    {
        Session session = Nouvelle();
        session.DateDebut = DateTime.Today.AddDays(-1);
        VerifierErreur("DateDebut", session);
    }

    [TestMethod]
    public void PlanifierSession_DateDeDebutAujourdhui_EstAcceptee()
    {
        Session session = Nouvelle();
        session.DateDebut = DateTime.Today;

        Assert.IsGreaterThan(0, service.PlanifierSession(session));
    }

    [TestMethod]
    [DataRow(FormateurInactif)]
    [DataRow(Agent)]
    [DataRow(99)]
    public void PlanifierSession_FormateurNonValide_EstRefusee(int formateur) =>
        VerifierErreur("FormateurId", Nouvelle(formateur));

    [TestMethod]
    public void PlanifierSession_FormationInconnue_EstRefusee()
    {
        Session session = Nouvelle();
        session.Formation.Id = 99;
        VerifierErreur("FormationId", session);
    }

    [TestMethod]
    public void PlanifierSession_TarifNegatif_EstRefusee()
    {
        Session session = Nouvelle();
        session.Tarif = -1;
        VerifierErreur("Tarif", session);
    }

    [TestMethod]
    public void PlanifierSession_SansSeance_EstRefusee()
    {
        Session session = Nouvelle();
        session.Seances.Clear();
        VerifierErreur(null, session);
    }

    [TestMethod]
    public void PlanifierSession_SalleInconnue_EstRefusee() =>
        VerifierErreur("Seances[0].SalleId", Nouvelle(Sara, Seance(99, 9, 12)));

    [TestMethod]
    public void PlanifierSession_SeanceQuiFinitAvantSonDebut_EstRefusee() =>
        VerifierErreur("Seances[0].Fin", Nouvelle(Sara, Seance(SalleA, 12, 9)));

    [TestMethod]
    [DataRow(-1)]
    [DataRow(5)]
    public void PlanifierSession_SeanceHorsDesDates_EstRefusee(int jour) =>
        VerifierErreur("Seances[0].Debut", Nouvelle(Sara, Seance(SalleA, 9, 12, jour)));

    [TestMethod]
    public void PlanifierSession_SeancesSimultanees_EstRefusee() =>
        VerifierErreur("Seances[1].Debut", Nouvelle(Sara, Seance(SalleA, 9, 12), Seance(SalleB, 10, 11)));

    [TestMethod]
    [DataRow(true, StatutSession.Acceptee)]
    [DataRow(false, StatutSession.Refusee)]
    public void RepondreProposition_FormateurAffecte_ChangeLeStatut(bool accepte, StatutSession attendu)
    {
        int id = service.PlanifierSession(Nouvelle());

        service.RepondreProposition(id, Sara, accepte);

        Assert.AreEqual(attendu, service.GetSession(id)?.Statut);
        Assert.IsEmpty(service.GetPropositions(Sara));
    }

    [TestMethod]
    public void RepondreProposition_FormateurNonAffecte_EstInterdit()
    {
        int id = service.PlanifierSession(Nouvelle());

        Assert.ThrowsExactly<AccesInterditException>(() => service.RepondreProposition(id, Ali, true));
        Assert.AreEqual(StatutSession.Proposee, service.GetSession(id)?.Statut);
        Assert.IsEmpty(service.GetPropositions(Ali));
    }

    [TestMethod]
    public void RepondreProposition_SessionInconnue_EstInterdit() =>
        Assert.ThrowsExactly<AccesInterditException>(() => service.RepondreProposition(99, Sara, true));

    [TestMethod]
    public void RepondreProposition_DejaTraitee_EstRefusee()
    {
        int id = service.PlanifierSession(Nouvelle());
        service.RepondreProposition(id, Sara, true);

        Assert.ThrowsExactly<MetierException>(() => service.RepondreProposition(id, Sara, false));
        Assert.AreEqual(StatutSession.Acceptee, service.GetSession(id)?.Statut);
    }

    [TestMethod]
    public void SessionRefusee_NeReserveRien()
    {
        int id = service.PlanifierSession(Nouvelle());
        service.RepondreProposition(id, Sara, false);

        service.PlanifierSession(Nouvelle());

        Assert.HasCount(2, service.GetSessions());
    }

    [TestMethod]
    public void ModifierSession_Refusee_EstProposeeANouveau()
    {
        int id = service.PlanifierSession(Nouvelle());
        service.RepondreProposition(id, Sara, false);
        Session modifiee = Nouvelle(Ali);
        modifiee.Id = id;

        service.ModifierSession(modifiee);

        Assert.AreEqual(id, service.GetPropositions(Ali).Single().Id);
    }

    [TestMethod]
    public void ModifierSession_NonRefusee_EstBloquee()
    {
        Session modifiee = Nouvelle(Ali);
        modifiee.Id = service.PlanifierSession(Nouvelle());

        Assert.ThrowsExactly<MetierException>(() => service.ModifierSession(modifiee));
        Assert.IsEmpty(service.GetPropositions(Ali));
    }

    [TestMethod]
    public void PublierSession_Acceptee_EstPubliee()
    {
        int id = service.PlanifierSession(Nouvelle());
        service.RepondreProposition(id, Sara, true);

        service.PublierSession(id);

        Assert.AreEqual(StatutSession.Publiee, service.GetSession(id)?.Statut);
    }

    [TestMethod]
    [DataRow(StatutSession.Proposee)]
    [DataRow(StatutSession.Refusee)]
    [DataRow(StatutSession.Publiee)]
    [DataRow(StatutSession.Terminee)]
    public void PublierSession_NonAcceptee_EstBloquee(StatutSession statut)
    {
        int id = service.PlanifierSession(Nouvelle());
        Executer("UPDATE session SET statut = @statut", ("@statut", statut.ToString()));

        Assert.ThrowsExactly<MetierException>(() => service.PublierSession(id));
        Assert.AreEqual(statut, service.GetSession(id)?.Statut);
    }

    [TestMethod]
    public void GetCatalogue_NeRenvoieQueLesSessionsPubliees()
    {
        foreach (StatutSession statut in Enum.GetValues<StatutSession>())
        {
            AjouterSession((int)statut + 1, statut);
        }

        Session publiee = service.GetCatalogue(1).Sessions.Single();

        Assert.AreEqual(StatutSession.Publiee, publiee.Statut);
        Assert.AreEqual(10, publiee.PlacesRestantes());
        Assert.IsNotNull(service.GetSessionPubliee(publiee.Id));
        Assert.IsNull(service.GetSessionPubliee((int)StatutSession.Acceptee + 1));
    }

    [TestMethod]
    public void GetCatalogue_Vide_RenvoieUnePageVide()
    {
        PageCatalogue catalogue = service.GetCatalogue(1);

        Assert.IsEmpty(catalogue.Sessions);
        Assert.AreEqual(1, catalogue.NombrePages);
    }

    [TestMethod]
    [DataRow(1, 1, 10)]
    [DataRow(3, 3, 1)]
    [DataRow(-5, 1, 10)]
    [DataRow(int.MaxValue, 3, 1)]
    public void GetCatalogue_EstDecoupeEnPages(int demandee, int obtenue, int nombreSessions)
    {
        for (int i = 1; i <= 21; i++)
        {
            AjouterSession(i, StatutSession.Publiee);
        }

        PageCatalogue catalogue = service.GetCatalogue(demandee);

        Assert.AreEqual(obtenue, catalogue.Numero);
        Assert.AreEqual(3, catalogue.NombrePages);
        Assert.HasCount(nombreSessions, catalogue.Sessions);
    }

    [TestMethod]
    public void PlanifierSession_DerniereJournee_EstAcceptee() =>
        Assert.IsGreaterThan(0, service.PlanifierSession(Nouvelle(Sara, Seance(SalleA, 9, 12, jour: 4))));
}
