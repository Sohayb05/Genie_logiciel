-- US-01 : comptes de l'application.
-- À intégrer au script de création de la base (T-03).
CREATE TABLE IF NOT EXISTS utilisateur (
    id                INT          NOT NULL AUTO_INCREMENT,
    nom               VARCHAR(100) NOT NULL,
    prenom            VARCHAR(100) NOT NULL,
    email             VARCHAR(255) NOT NULL,
    mot_de_passe_hash VARCHAR(255) NOT NULL,
    role              ENUM('Stagiaire', 'AgentAdministratif', 'ResponsablePedagogique',
                           'Formateur', 'Administrateur') NOT NULL,
    actif             BOOLEAN      NOT NULL DEFAULT TRUE,
    PRIMARY KEY (id),
    CONSTRAINT uq_utilisateur_email UNIQUE (email)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4;
