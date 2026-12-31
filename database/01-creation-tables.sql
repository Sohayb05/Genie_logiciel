-- Création de la base centre_formation (T-03), sur MySQL 8.
-- Le script peut être relancé : il ne supprime et ne modifie aucune donnée.
-- Sprint 1 : utilisateur, formation, salle, session et seance.
-- Les tables des sprints 2 et 3 seront ajoutées à la suite.

SET NAMES utf8mb4;

CREATE DATABASE IF NOT EXISTS centre_formation
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_0900_ai_ci;

USE centre_formation;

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
) ENGINE = InnoDB;

CREATE TABLE IF NOT EXISTS formation (
    id           INT            NOT NULL AUTO_INCREMENT,
    titre        VARCHAR(150)   NOT NULL,
    description  TEXT           NOT NULL,
    duree_heures INT            NOT NULL,
    prerequis    TEXT           NOT NULL,
    tarif        DECIMAL(10, 2) NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT ck_formation_duree CHECK (duree_heures > 0),
    CONSTRAINT ck_formation_tarif CHECK (tarif >= 0)
) ENGINE = InnoDB;

CREATE TABLE IF NOT EXISTS salle (
    id       INT          NOT NULL AUTO_INCREMENT,
    nom      VARCHAR(100) NOT NULL,
    capacite INT          NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT ck_salle_capacite CHECK (capacite > 0)
) ENGINE = InnoDB;

-- utilisateur_id désigne le formateur de la session.
CREATE TABLE IF NOT EXISTS session (
    id             INT            NOT NULL AUTO_INCREMENT,
    formation_id   INT            NOT NULL,
    utilisateur_id INT            NOT NULL,
    date_debut     DATE           NOT NULL,
    date_fin       DATE           NOT NULL,
    tarif          DECIMAL(10, 2) NOT NULL,
    nb_places      INT            NOT NULL,
    statut         ENUM('Proposee', 'Acceptee', 'Refusee', 'Publiee', 'Terminee')
                                  NOT NULL DEFAULT 'Proposee',
    PRIMARY KEY (id),
    CONSTRAINT fk_session_formation FOREIGN KEY (formation_id) REFERENCES formation (id),
    CONSTRAINT fk_session_formateur FOREIGN KEY (utilisateur_id) REFERENCES utilisateur (id),
    CONSTRAINT ck_session_dates CHECK (date_fin >= date_debut),
    CONSTRAINT ck_session_tarif CHECK (tarif >= 0),
    CONSTRAINT ck_session_places CHECK (nb_places > 0),
    INDEX ix_session_statut_dates (statut, date_debut, date_fin)
) ENGINE = InnoDB;

CREATE TABLE IF NOT EXISTS seance (
    id         INT      NOT NULL AUTO_INCREMENT,
    session_id INT      NOT NULL,
    salle_id   INT      NOT NULL,
    debut      DATETIME NOT NULL,
    fin        DATETIME NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT fk_seance_session FOREIGN KEY (session_id) REFERENCES session (id),
    CONSTRAINT fk_seance_salle FOREIGN KEY (salle_id) REFERENCES salle (id),
    CONSTRAINT ck_seance_horaires CHECK (fin > debut),
    INDEX ix_seance_salle_horaires (salle_id, debut, fin)
) ENGINE = InnoDB;
