-- Données de test (T-04), à lancer après 01-creation-tables.sql.
-- Toutes les données sont fictives. NE PAS utiliser ce script en production.
-- Le script peut être relancé : il n'ajoute que ce qui manque.

SET NAMES utf8mb4;

USE centre_formation;

-- Un compte par rôle. Le mot de passe commun est transmis à l'équipe hors du dépôt, qui est public.
-- Format du hash : iterations.sel.empreinte (PBKDF2-SHA256, voir HachageMotDePasse).
INSERT INTO utilisateur (nom, prenom, email, mot_de_passe_hash, role, actif)
VALUES
    ('Administrateur', 'Test', 'admin@exemple.test',
     '600000.OcTo1IO66Ie9p+6d3JnbIA==./El+njt8uSBm/wkdoPccCfgkx7/wwLmfH7bdSr7ef/M=', 'Administrateur', TRUE),
    ('Responsable', 'Test', 'responsable@exemple.test',
     '600000.jY6dOfN6KLtGIX5rwEpk9A==.CgvU5cFFkLgUAx20BHuggwF6KNL0cTPZiqMD1mhAuZ8=', 'ResponsablePedagogique', TRUE),
    ('Agent', 'Test', 'agent@exemple.test',
     '600000.t2WyB+nAKuHS5Xjx+RzUWA==.vy1qryRvvpt6YH6HtU4e6oPDDKok+uB/T6dOY0/tbK8=', 'AgentAdministratif', TRUE),
    ('Formateur', 'Test', 'formateur@exemple.test',
     '600000.31kw3Vc52DK0bIhhujx3sA==.EkbbuqnGQuDXZixvV1xeWjS2vy2v+YUDPHEyBGUQyxA=', 'Formateur', TRUE),
    ('Stagiaire', 'Test', 'stagiaire@exemple.test',
     '600000.H8pwlQPlEZoeMlz7n4BN8Q==.sQnnmcHJT68S8SSfoS+1aEweUSIsGQ4u+G2flSfesKQ=', 'Stagiaire', TRUE)
ON DUPLICATE KEY UPDATE id = id;

INSERT INTO formation (titre, description, duree_heures, prerequis, tarif)
SELECT 'Bases de la programmation C#', 'Variables, conditions, boucles, classes et premiers programmes.', 35, 'Aucun', 450.00
WHERE NOT EXISTS (SELECT 1 FROM formation WHERE titre = 'Bases de la programmation C#');

INSERT INTO formation (titre, description, duree_heures, prerequis, tarif)
SELECT 'Bases de données avec MySQL', 'Modéliser une base simple et écrire des requêtes SQL.', 21, 'Savoir utiliser un ordinateur', 300.00
WHERE NOT EXISTS (SELECT 1 FROM formation WHERE titre = 'Bases de données avec MySQL');

INSERT INTO formation (titre, description, duree_heures, prerequis, tarif)
SELECT 'Gestion de projet avec Scrum', 'Rôles, réunions, Product Backlog et planification des sprints.', 14, 'Aucun', 250.00
WHERE NOT EXISTS (SELECT 1 FROM formation WHERE titre = 'Gestion de projet avec Scrum');

INSERT INTO salle (nom, capacite)
SELECT 'Salle A', 20
WHERE NOT EXISTS (SELECT 1 FROM salle WHERE nom = 'Salle A');

INSERT INTO salle (nom, capacite)
SELECT 'Salle B', 12
WHERE NOT EXISTS (SELECT 1 FROM salle WHERE nom = 'Salle B');

INSERT INTO salle (nom, capacite)
SELECT 'Salle informatique', 16
WHERE NOT EXISTS (SELECT 1 FROM salle WHERE nom = 'Salle informatique');
