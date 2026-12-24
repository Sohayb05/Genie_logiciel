# Gestion d'un centre de formation

Application web pour un centre de formation : planification des sessions, inscriptions, facturation, présences et attestations.

> Projet du module **Génie Logiciel** : architecture **3-tiers**, **ASP.NET Core Razor Pages (.NET 10)**, base de données **MySQL**, analyse **BPMN / UML** puis démarche **Scrum**.

> **Statut : proposition à faire valider par l'enseignant.** La consigne ne décrit pas le centre. Les processus, les règles et les seuils sont des hypothèses de l'équipe.

Ce document est le cahier des charges du projet. Le modèle correspondant est dans [`modele/`](modele/) et s'ouvre avec **Enterprise Architect** (voir [§ 12](#12-ouvrir-le-modèle-dans-enterprise-architect)).

| Document | Contenu |
|----------|---------|
| [Processus métiers](docs/analyse/processus-metiers.md) | 5 processus BPMN, activités automatisables, data objects |
| [Exigences](docs/analyse/exigences.md) | Exigences, diagrammes, traçabilité depuis les activités |
| [Cas d'utilisation](docs/analyse/cas-utilisation.md) | Diagrammes, fiches, matrice de couverture |
| [Product Backlog](docs/product-backlog.md) | User stories, critères d'acceptation, Definition of Done |
| [Sprint Planning](docs/sprint-planning.md) | 3 sprints, capacité, tâches et heures |

## Sommaire

1. [Contexte du projet](#1-contexte-du-projet)
2. [Acteurs](#2-acteurs)
3. [Processus métiers](#3-processus-métiers)
4. [Exigences](#4-exigences)
5. [Cas d'utilisation](#5-cas-dutilisation)
6. [Modèle du domaine](#6-modèle-du-domaine-diagramme-de-classes)
7. [Architecture logicielle 3-tiers](#7-architecture-logicielle-3-tiers)
8. [Conception détaillée](#8-conception-détaillée-exemple-du-module-session)
9. [Déploiement](#9-déploiement)
10. [Estimation du coût (Use Case Points)](#10-estimation-du-coût-use-case-points-de-karner)
11. [Planification, risques et maintenance](#11-planification-risques-et-maintenance)
12. [Ouvrir le modèle dans Enterprise Architect](#12-ouvrir-le-modèle-dans-enterprise-architect)

---

## 1. Contexte du projet

Un centre de formation organise des sessions pour des stagiaires, animées par des formateurs. L'application doit suivre une session du début à la fin :

- le **responsable pédagogique** planifie une session avec une salle et un **formateur** disponibles, puis la publie ;
- le **stagiaire** demande son inscription en ligne, et l'**agent administratif** vérifie son dossier ;
- l'inscription confirmée produit une facture, dont les paiements sont suivis jusqu'au solde ;
- le formateur saisit les présences et les résultats ;
- le stagiaire qui remplit les conditions reçoit son attestation.

### Objectifs du système

| # | Objectif |
|---|----------|
| O1 | Planifier les sessions sans double réservation de salle ou de formateur. |
| O2 | Dématérialiser les inscriptions et respecter la capacité des sessions. |
| O3 | Suivre les factures et les paiements. |
| O4 | Fiabiliser les présences et la délivrance des attestations. |
| O5 | Sécuriser l'accès avec des comptes personnels et des rôles. |

---

## 2. Acteurs

| Acteur | Type | Rôle |
|--------|------|------|
| **Utilisateur** | abstrait | Acteur abstrait : toute personne disposant d'un compte. |
| **Stagiaire** | principal | Consulte le catalogue, s'inscrit, justifie ses absences, récupère ses documents. |
| **Agent administratif** | principal | Traite les demandes d'inscription, les paiements et les absences. |
| **Responsable pédagogique** | principal | Gère les formations, les salles et les sessions, valide les attestations. |
| **Formateur** | principal | Répond aux propositions de session, saisit les présences et les résultats. |
| **Administrateur** | principal | Gère les comptes utilisateurs et les rôles. |
| **Horloge** | secondaire | Acteur secondaire : déclenche les traitements automatiques à une date donnée. |

Les cinq acteurs principaux héritent d'*Utilisateur*.

---

## 3. Processus métiers

Les processus sont modélisés en **BPMN 2.0**. Le détail des activités, des règles et des data objects est dans [processus-metiers.md](docs/analyse/processus-metiers.md).

### 3.1 Planifier une session de formation

Proposer au catalogue une session avec un formateur et une salle disponibles.

![Diagramme BPMN : Planifier une session de formation](docs/analyse/bpmn/01-planifier-session.svg)

### 3.2 Inscrire un stagiaire

Traiter une demande d'inscription jusqu'à sa confirmation, son refus ou sa mise en attente.

![Diagramme BPMN : Inscrire un stagiaire](docs/analyse/bpmn/02-inscrire-stagiaire.svg)

### 3.3 Facturer et encaisser

Facturer chaque inscription et suivre les paiements jusqu'au solde.

![Diagramme BPMN : Facturer et encaisser](docs/analyse/bpmn/03-facturer-encaisser.svg)

### 3.4 Suivre les présences

Enregistrer la présence de chaque stagiaire à chaque séance et traiter les absences.

![Diagramme BPMN : Suivre les présences](docs/analyse/bpmn/04-suivre-presences.svg)

### 3.5 Évaluer et délivrer l'attestation

Évaluer les stagiaires et délivrer une attestation à ceux qui remplissent les conditions.

![Diagramme BPMN : Évaluer et délivrer l'attestation](docs/analyse/bpmn/05-evaluer-certifier.svg)

---

## 4. Exigences

Les exigences sont des éléments *Requirement* dans Enterprise Architect (paquetage `2. Exigences`), avec un diagramme par domaine. Chaque cas d'utilisation est relié aux exigences qu'il réalise par une relation de **réalisation**.

### 4.1 Exigences fonctionnelles

| Code | Exigence | Détail |
|------|----------|--------|
| **EF01** | S'authentifier | Chaque utilisateur se connecte avec un compte personnel. |
| **EF02** | Créer son compte stagiaire | Une personne crée son compte pour demander une inscription en ligne. |
| **EF03** | Gérer les comptes et les rôles | L'administrateur crée, modifie et désactive les comptes, et attribue les rôles. |
| **EF04** | Gérer les formations | Créer et modifier une formation : titre, description, durée, prérequis, tarif. |
| **EF05** | Gérer les salles | Créer et modifier les salles et leur capacité, nécessaires au planning. |
| **EF06** | Définir une session | Choisir une formation, des dates, une salle, un formateur, un tarif et un nombre de places. |
| **EF07** | Vérifier les disponibilités | Contrôler que la salle et le formateur sont libres aux dates choisies. |
| **EF08** | Répondre à une proposition de session | Le formateur accepte ou refuse la session proposée. |
| **EF09** | Valider et publier une session | Le responsable valide la session acceptée, qui apparaît au catalogue. |
| **EF10** | Consulter le catalogue | Afficher les sessions publiées, avec leurs dates, tarif et places restantes. |
| **EF11** | Déposer une demande d'inscription | Le stagiaire choisit une session et joint les pièces de son dossier. |
| **EF12** | Vérifier une demande | L'agent contrôle le dossier et les prérequis. Un refus est motivé et notifié. |
| **EF13** | Attribuer une place | Confirmer l'inscription s'il reste une place, sinon mettre la demande en liste d'attente. |
| **EF14** | Générer et envoyer la facture | Créer la facture dès l'inscription confirmée et la mettre à disposition du stagiaire. |
| **EF15** | Enregistrer un paiement | L'agent saisit un paiement total ou partiel, et le reste à payer est recalculé. |
| **EF16** | Relancer une facture échue | Notifier le stagiaire quand une facture n'est pas soldée à l'échéance. |
| **EF17** | Envoyer le reçu | Générer le reçu quand la facture est soldée. |
| **EF18** | Générer la feuille de présence | Créer la feuille de chaque séance à partir des inscriptions confirmées. |
| **EF19** | Saisir les présences | Le formateur marque les présents et les absents, et le taux d'assiduité est recalculé. |
| **EF20** | Notifier une absence | Prévenir le stagiaire absent. |
| **EF21** | Déposer un justificatif | Le stagiaire joint un document pour une absence. |
| **EF22** | Traiter une absence | L'agent classe l'absence comme justifiée ou non justifiée. |
| **EF23** | Saisir les résultats | Le formateur saisit la note et l'appréciation de chaque stagiaire. |
| **EF24** | Vérifier les conditions de délivrance | Contrôler l'assiduité et la note. La non-délivrance est notifiée. |
| **EF25** | Valider une attestation | Le responsable valide l'attestation d'un stagiaire qui remplit les conditions. |
| **EF26** | Générer et envoyer l'attestation | Créer un PDF numéroté et le mettre à disposition du stagiaire. |

### 4.2 Exigences non fonctionnelles

| Code | Exigence | Détail |
|------|----------|--------|
| **ENF01** | Authentification obligatoire | Toutes les pages l'exigent, sauf la connexion, la création de compte et le catalogue. |
| **ENF02** | Contrôle d'accès par rôle | Cinq rôles : stagiaire, agent administratif, responsable pédagogique, formateur, administrateur. |
| **ENF03** | Confidentialité | Un stagiaire ne voit que ses propres données. Un formateur ne voit que ses sessions. |
| **ENF04** | Mots de passe protégés | Au moins 8 caractères, stockés hachés et salés, jamais en clair. |
| **ENF05** | Protection contre l'injection SQL | Toutes les requêtes sont paramétrées. |
| **ENF06** | Communication sécurisée | Accès uniquement en HTTPS. |
| **ENF07** | Traçabilité | Chaque paiement, décision d'inscription et validation d'attestation garde sa date et son auteur. |
| **ENF08** | Conservation | Les factures, paiements et attestations ne sont jamais supprimés de la base. |
| **ENF09** | Sauvegarde | La base de données est sauvegardée chaque jour. |
| **ENF10** | Performance | Le catalogue s'affiche en moins de 2 secondes avec 500 sessions. |
| **ENF11** | Interface adaptable | Utilisable sur PC et tablette. |
| **ENF12** | Ergonomie | Interface en français, erreurs claires, confirmation avant toute action définitive. |
| **ENF13** | Documents imprimables | Factures, reçus et attestations en PDF au format A4. |

### 4.3 Règles de gestion

| Code | Exigence | Détail |
|------|----------|--------|
| **RG01** | Pas de double réservation | Un formateur ou une salle ne peut pas être affecté à deux sessions en même temps. |
| **RG02** | Session complète | Une session a des dates, une salle, un formateur proposé, un tarif et un nombre de places maximum. |
| **RG03** | Inscription unique | Une personne ne peut pas être inscrite deux fois à la même session. |
| **RG04** | Capacité respectée | Le nombre d'inscrits ne dépasse jamais le nombre de places. |
| **RG05** | Refus motivé | Un refus est toujours motivé. |
| **RG06** | Une facture par inscription | Une facture correspond à une seule inscription. |
| **RG07** | Relance à l'échéance | À l'échéance, une facture non soldée déclenche une relance, même si aucun paiement n'a été reçu. |
| **RG08** | Paiement fractionné | Le paiement peut se faire en plusieurs fois, sans dépasser le montant dû. |
| **RG09** | Paiement saisi par l'agent | L'agent enregistre les paiements reçus : pas de paiement en ligne. |
| **RG10** | Formateur affecté | Seul le formateur affecté à la session saisit les présences. |
| **RG11** | Absence sans justificatif | Sans justificatif, l'agent classe l'absence comme non justifiée. |
| **RG12** | Conditions de délivrance | Une attestation exige au moins 80 % d'assiduité et une note d'au moins 10 sur 20. |
| **RG13** | Attestation unique | Une attestation porte un numéro unique et n'est générée qu'une fois. |

### 4.4 Exigences d'architecture

| Code | Exigence | Détail |
|------|----------|--------|
| **EA01** | Architecture 3-tiers | Présentation / Métier / Données, chaque couche dans un projet séparé. |
| **EA02** | Couche présentation Razor Pages | Pages .cshtml + PageModel (un fichier .cs par page). |
| **EA03** | Couche métier en services | Services exposés par des interfaces (ISessionService, ...). |
| **EA04** | Couche données ADO.NET | Repositories utilisant MySqlConnection / MySqlCommand. |
| **EA05** | SGBD MySQL | Base relationnelle centre_formation sur MySQL 8. |
| **EA06** | Injection de dépendances | Les services et repositories sont enregistrés dans Program.cs. |

### 4.5 Exigences d'implémentation

| Code | Exigence | Détail |
|------|----------|--------|
| **EI01** | C# / .NET 10 | Langage C#, framework .NET 10 (LTS). |
| **EI02** | ASP.NET Core Razor Pages | Moteur de vues Razor. |
| **EI03** | MySQL 8 + MySql.Data | Connecteur ADO.NET officiel MySql.Data. |
| **EI04** | Bootstrap 5 | Template et composants adaptables. |
| **EI05** | Visual Studio 2026 / VS Code | Environnement de développement. |
| **EI06** | Git et GitHub | Gestion de versions et travail collaboratif. |
| **EI07** | MSTest et Selenium | Tests unitaires et tests d'interface. |
| **EI08** | Serveur Kestrel / IIS | Hébergement de l'application web. |

---

## 5. Cas d'utilisation

Le système compte **28 cas d'utilisation**, répartis en 6 paquetages. La complexité sert au calcul des Use Case Points (§ 10). La priorité sert à ordonner le Product Backlog.

| Code | Cas d'utilisation | Acteur(s) | Complexité | Priorité | Exigences réalisées |
|------|-------------------|-----------|------------|----------|---------------------|
| UC01 | S'authentifier | Utilisateur | Simple | Haute | EF01, ENF01, ENF02, ENF04 |
| UC02 | Créer son compte stagiaire | Stagiaire | Simple | Haute | EF02, ENF04 |
| UC03 | Gérer les comptes utilisateurs | Administrateur | Moyen | Haute | EF03, ENF02 |
| UC04 | Gérer les formations | Responsable pédagogique | Simple | Haute | EF04 |
| UC05 | Gérer les salles | Responsable pédagogique | Simple | Moyenne | EF05 |
| UC06 | Planifier une session | Responsable pédagogique | Complexe | Haute | EF06 |
| UC07 | Vérifier les disponibilités | *(inclus dans UC06)* | Moyen | Haute | EF07, RG01 |
| UC08 | Répondre à une proposition de session | Formateur | Simple | Moyenne | EF08 |
| UC09 | Valider et publier une session | Responsable pédagogique | Simple | Haute | EF09, RG02 |
| UC10 | Consulter le catalogue | Stagiaire | Simple | Haute | EF10, ENF10 |
| UC11 | Déposer une demande d'inscription | Stagiaire | Moyen | Haute | EF11, RG03 |
| UC12 | Vérifier une demande d'inscription | Agent administratif | Moyen | Haute | EF12, ENF07 |
| UC13 | Refuser la demande | *(étend UC12)* | Simple | Haute | EF12, RG05 |
| UC14 | Attribuer une place | *(étend UC12)* | Moyen | Haute | EF13, RG04 |
| UC15 | Générer la facture | *(étend UC14)* | Moyen | Haute | EF14, RG06, ENF13 |
| UC16 | Enregistrer un paiement | Agent administratif | Moyen | Haute | EF15, RG08, RG09, ENF07, ENF08 |
| UC17 | Envoyer le reçu | *(étend UC16)* | Simple | Moyenne | EF17, ENF13 |
| UC18 | Relancer les factures échues | Horloge | Simple | Basse | EF16, RG07 |
| UC19 | Consulter ses documents | Stagiaire | Simple | Moyenne | EF14, EF17, EF26, ENF03 |
| UC20 | Générer la feuille de présence | Horloge | Simple | Haute | EF18 |
| UC21 | Saisir les présences | Formateur | Moyen | Haute | EF19, RG10, ENF03 |
| UC22 | Notifier une absence | *(étend UC21)* | Simple | Basse | EF20 |
| UC23 | Déposer un justificatif d'absence | Stagiaire | Simple | Moyenne | EF21 |
| UC24 | Traiter une absence | Agent administratif | Simple | Moyenne | EF22, RG11 |
| UC25 | Saisir les résultats | Formateur | Moyen | Haute | EF23 |
| UC26 | Vérifier les conditions de délivrance | *(inclus dans UC25)* | Moyen | Haute | EF24, RG12 |
| UC27 | Valider une attestation | Responsable pédagogique | Simple | Haute | EF25, ENF07, ENF08 |
| UC28 | Générer l'attestation | *(inclus dans UC27)* | Moyen | Haute | EF26, RG13, ENF13 |

### 5.1 Comptes et accès

```mermaid
flowchart LR
    a_user["👤 Utilisateur"]
    a_stag["👤 Stagiaire"]
    a_agent["👤 Agent administratif"]
    a_resp["👤 Responsable pédagogique"]
    a_form["👤 Formateur"]
    a_admin["👤 Administrateur"]
    subgraph S["Comptes et accès"]
        uc01(["UC01 S'authentifier"])
        uc02(["UC02 Créer son compte stagiaire"])
        uc03(["UC03 Gérer les comptes utilisateurs"])
    end
    a_user --- uc01
    a_stag --- uc02
    a_admin --- uc03
    a_stag --> a_user
    a_agent --> a_user
    a_resp --> a_user
    a_form --> a_user
    a_admin --> a_user
```

### 5.2 Formations et sessions

```mermaid
flowchart LR
    a_resp["👤 Responsable pédagogique"]
    a_form["👤 Formateur"]
    subgraph S["Formations et sessions"]
        uc04(["UC04 Gérer les formations"])
        uc05(["UC05 Gérer les salles"])
        uc06(["UC06 Planifier une session"])
        uc07(["UC07 Vérifier les disponibilités"])
        uc08(["UC08 Répondre à une proposition de session"])
        uc09(["UC09 Valider et publier une session"])
    end
    a_resp --- uc04
    a_resp --- uc05
    a_resp --- uc06
    a_form --- uc08
    a_resp --- uc09
    uc06 -. "«include»" .-> uc07
```

### 5.3 Inscriptions

```mermaid
flowchart LR
    a_stag["👤 Stagiaire"]
    a_agent["👤 Agent administratif"]
    subgraph S["Inscriptions"]
        uc10(["UC10 Consulter le catalogue"])
        uc11(["UC11 Déposer une demande d'inscription"])
        uc12(["UC12 Vérifier une demande d'inscription"])
        uc13(["UC13 Refuser la demande"])
        uc14(["UC14 Attribuer une place"])
    end
    a_stag --- uc10
    a_stag --- uc11
    a_agent --- uc12
    uc11 -. "«extend» [session choisie]" .-> uc10
    uc13 -. "«extend» [dossier non valide]" .-> uc12
    uc14 -. "«extend» [dossier valide]" .-> uc12
```

### 5.4 Facturation

```mermaid
flowchart LR
    a_agent["👤 Agent administratif"]
    a_horl["👤 Horloge"]
    a_stag["👤 Stagiaire"]
    subgraph S["Facturation"]
        uc15(["UC15 Générer la facture"])
        uc16(["UC16 Enregistrer un paiement"])
        uc17(["UC17 Envoyer le reçu"])
        uc18(["UC18 Relancer les factures échues"])
        uc19(["UC19 Consulter ses documents"])
        uc14(["UC14 Attribuer une place"])
    end
    a_agent --- uc16
    a_horl --- uc18
    a_stag --- uc19
    uc15 -. "«extend» [place libre]" .-> uc14
    uc17 -. "«extend» [facture soldée]" .-> uc16
```

### 5.5 Présences

```mermaid
flowchart LR
    a_horl["👤 Horloge"]
    a_form["👤 Formateur"]
    a_stag["👤 Stagiaire"]
    a_agent["👤 Agent administratif"]
    subgraph S["Présences"]
        uc20(["UC20 Générer la feuille de présence"])
        uc21(["UC21 Saisir les présences"])
        uc22(["UC22 Notifier une absence"])
        uc23(["UC23 Déposer un justificatif d'absence"])
        uc24(["UC24 Traiter une absence"])
    end
    a_horl --- uc20
    a_form --- uc21
    a_stag --- uc23
    a_agent --- uc24
    uc22 -. "«extend» [absence constatée]" .-> uc21
```

### 5.6 Évaluation et attestation

```mermaid
flowchart LR
    a_form["👤 Formateur"]
    a_resp["👤 Responsable pédagogique"]
    subgraph S["Évaluation et attestation"]
        uc25(["UC25 Saisir les résultats"])
        uc26(["UC26 Vérifier les conditions de délivrance"])
        uc27(["UC27 Valider une attestation"])
        uc28(["UC28 Générer l'attestation"])
    end
    a_form --- uc25
    a_resp --- uc27
    uc25 -. "«include»" .-> uc26
    uc27 -. "«include»" .-> uc28
```

### 5.7 Fiches détaillées des cas d'utilisation principaux

#### UC06 Planifier une session
| | |
|---|---|
| **Acteur** | Responsable pédagogique |
| **Objectif** | Créer une session avec une salle et un formateur libres. |
| **Précondition** | Au moins une formation, une salle et un formateur existent. |
| **Scénario nominal** | 1. Le responsable choisit une formation. 2. Il saisit les dates, la salle, le formateur, le tarif et le nombre de places. 3. Le système vérifie les disponibilités (UC07). 4. Le système enregistre la session au statut *Proposée* et la transmet au formateur (UC08). |
| **Alternatifs** | 3a. Salle ou formateur occupé : le système indique le conflit et revient à l'étape 2 (RG01). 2a. Date de fin avant la date de début, ou nombre de places nul : l'enregistrement est refusé. |
| **Critère d'acceptation** | *Étant donné* une salle déjà réservée aux mêmes dates, *quand* le responsable enregistre la session, *alors* l'enregistrement est refusé et le conflit est affiché. |

#### UC12 Vérifier une demande d'inscription
| | |
|---|---|
| **Acteur** | Agent administratif |
| **Objectif** | Accepter ou refuser une demande d'inscription. |
| **Précondition** | Une demande est au statut *Déposée*. |
| **Scénario nominal** | 1. L'agent ouvre une demande. 2. Le système affiche le dossier et les prérequis de la formation. 3. L'agent déclare le dossier valide. 4. Le système attribue une place (UC14) et génère la facture (UC15). |
| **Alternatifs** | 3a. Dossier non valide : l'agent saisit un motif et la demande passe à *Refusée* (UC13, RG05). 4a. Plus de place : la demande passe à *En attente* et aucune facture n'est créée (RG04). |
| **Critère d'acceptation** | *Étant donné* un dossier valide et une place libre, *quand* l'agent valide la demande, *alors* l'inscription est confirmée et la facture est créée. |

#### UC16 Enregistrer un paiement
| | |
|---|---|
| **Acteur** | Agent administratif |
| **Objectif** | Enregistrer un paiement et mettre à jour le reste à payer. |
| **Précondition** | Une facture non soldée existe. |
| **Scénario nominal** | 1. L'agent recherche la facture. 2. Il saisit le montant, la date et le mode de paiement. 3. Le système enregistre le paiement et recalcule le reste à payer. 4. Si le reste est nul, la facture passe à *Soldée* et le reçu est généré (UC17). |
| **Alternatifs** | 2a. Montant nul, négatif ou supérieur au reste à payer : le paiement est refusé (RG08). |
| **Critère d'acceptation** | *Étant donné* une facture de 300 dont 100 sont payés, *quand* l'agent saisit un paiement de 200, *alors* la facture passe à « Soldée » et le reçu est disponible. |

#### UC21 Saisir les présences
| | |
|---|---|
| **Acteur** | Formateur |
| **Objectif** | Enregistrer les présences d'une séance. |
| **Précondition** | La feuille de la séance existe et le formateur est affecté à la session. |
| **Scénario nominal** | 1. Le formateur ouvre la feuille de la séance. 2. Il marque chaque stagiaire présent ou absent. 3. Il valide la feuille. 4. Le système recalcule les taux d'assiduité et notifie les absents (UC22). |
| **Alternatifs** | 1a. Le formateur n'est pas affecté à la session : l'accès est refusé (RG10). 3a. Un stagiaire n'est ni présent ni absent : la validation est refusée. |
| **Critère d'acceptation** | *Étant donné* une feuille entièrement remplie, *quand* le formateur la valide, *alors* les présences sont enregistrées et les taux recalculés. |

#### UC27 Valider une attestation
| | |
|---|---|
| **Acteur** | Responsable pédagogique |
| **Objectif** | Délivrer une attestation à un stagiaire qui remplit les conditions. |
| **Précondition** | Les résultats sont saisis et les conditions sont vérifiées (UC26). |
| **Scénario nominal** | 1. Le responsable ouvre la liste des attestations à valider. 2. Le système affiche l'assiduité et la note. 3. Le responsable valide. 4. Le système génère le PDF numéroté (UC28), visible par le stagiaire (UC19). |
| **Alternatifs** | 1a. Un stagiaire sous les seuils n'apparaît pas dans la liste (RG12). 3a. Une attestation existe déjà : aucune autre n'est générée (RG13). |
| **Critère d'acceptation** | *Étant donné* un stagiaire avec 85 % d'assiduité et 12 sur 20, *quand* le responsable valide l'attestation, *alors* un PDF avec un numéro unique est disponible. |

---

## 6. Modèle du domaine (diagramme de classes)

Les entités se trouvent dans le paquetage `4. Modèle du domaine`. Elles deviendront les classes du projet `CentreFormation.Models` et les tables MySQL.

```mermaid
classDiagram
    direction LR
    class Utilisateur {
        -int id
        -string nom
        -string prenom
        -string email
        -string motDePasseHash
        -Role role
        -bool actif
        +VerifierMotDePasse(string motDePasse) bool
    }
    class Formation {
        -int id
        -string titre
        -string description
        -int dureeHeures
        -string prerequis
        -decimal tarif
    }
    class Salle {
        -int id
        -string nom
        -int capacite
    }
    class Session {
        -int id
        -DateTime dateDebut
        -DateTime dateFin
        -decimal tarif
        -int nbPlaces
        -StatutSession statut
        +PlacesRestantes() int
    }
    class Seance {
        -int id
        -DateTime debut
        -DateTime fin
    }
    class DemandeInscription {
        -int id
        -DateTime dateDemande
        -StatutDemande statut
        -string motifRefus
        -DateTime dateDecision
    }
    class PieceDossier {
        -int id
        -string nomFichier
        -DateTime dateDepot
    }
    class Inscription {
        -int id
        -DateTime dateConfirmation
        +TauxAssiduite() decimal
    }
    class Facture {
        -int id
        -string numero
        -DateTime dateFacture
        -DateTime dateEcheance
        -decimal montant
        -StatutFacture statut
        +ResteAPayer() decimal
        +EstEchue() bool
    }
    class Paiement {
        -int id
        -DateTime datePaiement
        -decimal montant
        -ModePaiement mode
    }
    class Recu {
        -int id
        -string numero
        -DateTime dateRecu
    }
    class Presence {
        -int id
        -StatutPresence statut
    }
    class Justificatif {
        -int id
        -string nomFichier
        -DateTime dateDepot
    }
    class Evaluation {
        -int id
        -decimal note
        -string appreciation
    }
    class Attestation {
        -int id
        -string numero
        -DateTime dateDelivrance
    }
    class Notification {
        -int id
        -string message
        -DateTime dateEnvoi
        -bool lue
    }
    class Role {
        <<enumeration>>
        Stagiaire
        AgentAdministratif
        ResponsablePedagogique
        Formateur
        Administrateur
    }
    class StatutSession {
        <<enumeration>>
        Proposee
        Acceptee
        Refusee
        Publiee
        Terminee
    }
    class StatutDemande {
        <<enumeration>>
        Deposee
        Refusee
        EnAttente
        Confirmee
    }
    class StatutFacture {
        <<enumeration>>
        Emise
        Soldee
    }
    class ModePaiement {
        <<enumeration>>
        Especes
        Cheque
        Virement
        Carte
    }
    class StatutPresence {
        <<enumeration>>
        NonSaisi
        Present
        Absent
        AbsentJustifie
        AbsentNonJustifie
    }
    Session "0..*" --> "1" Formation : porte sur
    Session "0..*" --> "1" Utilisateur : animée par
    Session "1" *-- "1..*" Seance : se compose de
    Seance "0..*" --> "1" Salle : a lieu dans
    DemandeInscription "0..*" --> "1" Utilisateur : déposée par
    DemandeInscription "0..*" --> "1" Session : vise
    DemandeInscription "1" *-- "0..*" PieceDossier : contient
    Inscription "0..1" --> "1" DemandeInscription : confirme
    Facture "1" --> "1" Inscription : facture
    Facture "1" *-- "0..*" Paiement : est réglée par
    Paiement "0..*" --> "1" Utilisateur : enregistré par
    Recu "0..1" --> "1" Facture : solde
    Presence "0..*" --> "1" Seance : concerne
    Presence "0..*" --> "1" Inscription : suit
    Justificatif "0..1" --> "1" Presence : justifie
    Evaluation "0..1" --> "1" Inscription : évalue
    Attestation "0..1" --> "1" Inscription : certifie
    Attestation "0..*" --> "1" Utilisateur : validée par
    Notification "0..*" --> "1" Utilisateur : destinée à
```

**Choix de modélisation**

- **Session / Seance** : une session se compose de séances. La salle est portée par la séance, ce qui permet de contrôler les conflits (RG01).
- **DemandeInscription / Inscription** : une demande peut être refusée ou en attente. L'inscription n'existe que si la demande est confirmée.
- **Facture / Paiement** : le reste à payer est calculé à partir des paiements (RG08).
- **Presence** : une ligne par stagiaire et par séance. Le taux d'assiduité est calculé.
- **Notification** : les avis et relances sont visibles dans l'espace du stagiaire.
- Les **statuts** sont des énumérations, ce qui rend les transitions explicites.

### Modèle logique (tables MySQL prévues)

| Table | Clé primaire | Clés étrangères |
|-------|--------------|-----------------|
| `utilisateur` | id |  |
| `formation` | id |  |
| `salle` | id |  |
| `session` | id | formation_id, utilisateur_id |
| `seance` | id | session_id, salle_id |
| `demande_inscription` | id | utilisateur_id, session_id |
| `piece_dossier` | id | demande_inscription_id |
| `inscription` | id | demande_inscription_id (unique) |
| `facture` | id | inscription_id (unique) |
| `paiement` | id | facture_id, utilisateur_id |
| `recu` | id | facture_id (unique) |
| `presence` | id | seance_id, inscription_id |
| `justificatif` | id | presence_id (unique) |
| `evaluation` | id | inscription_id (unique) |
| `attestation` | id | inscription_id (unique), utilisateur_id |
| `notification` | id | utilisateur_id |

Dans `session`, `utilisateur_id` désigne le formateur. Dans `paiement`, il désigne l'agent, et dans `attestation`, le responsable qui valide. Les énumérations sont stockées en `ENUM` MySQL ou en `VARCHAR` contrôlé par la couche métier.

---

## 7. Architecture logicielle 3-tiers

La solution Visual Studio est découpée en projets, un par couche. C'est la méthode du cours (dossiers `Pages`, `services`, `Data`, `models`) poussée jusqu'à des projets séparés, pour que chaque couche ne dépende que de la couche du dessous.

```mermaid
flowchart TB
    subgraph T1["Tier 1 : Présentation"]
        WEB["CentreFormation.Web<br/>Razor Pages (.cshtml + PageModel)<br/>Bootstrap 5"]
    end
    subgraph T2["Tier 2 : Métier"]
        BLL["CentreFormation.Business<br/>Services + interfaces<br/>Règles de gestion"]
    end
    subgraph T3["Tier 3 : Données"]
        DAL["CentreFormation.Data<br/>Repositories ADO.NET<br/>MySql.Data"]
        DB[("MySQL 8<br/>centre_formation")]
    end
    MOD["CentreFormation.Models<br/>Entités + énumérations"]
    TEST["CentreFormation.Tests<br/>MSTest + Selenium"]
    WEB --> BLL --> DAL --> DB
    WEB -.-> MOD
    BLL -.-> MOD
    DAL -.-> MOD
    TEST -.-> BLL
    TEST -.-> WEB
```

| Projet | Couche | Contenu | Dépend de |
|--------|--------|---------|-----------|
| `CentreFormation.Web` | Présentation | Pages Razor, PageModels, authentification par cookie, `Program.cs` (injection de dépendances) | Business, Models |
| `CentreFormation.Business` | Métier | `ISessionService`, `SessionService`, `IFactureService`, ... ; validation des règles RG01 à RG13 | Data, Models |
| `CentreFormation.Data` | Données | `ISessionRepository`, `SessionRepositoryMySql`, ... ; requêtes SQL paramétrées | Models, MySql.Data |
| `CentreFormation.Models` | Transverse | `Session`, `Inscription`, `Facture`, énumérations | |
| `CentreFormation.Tests` | Tests | Tests unitaires des services (repositories simulés), tests Selenium des pages | Business, Web |

**Principes appliqués**

- **Inversion de dépendances (SOLID)** : la page dépend de `ISessionService`, le service dépend de `ISessionRepository`. Les implémentations sont injectées dans `Program.cs` (`builder.Services.AddScoped<ISessionService, SessionService>()`), au lieu du `new AccountServiceDB()` de l'exemple du cours. Les services deviennent ainsi testables avec de faux repositories.
- **Requêtes paramétrées** : `command.Parameters.AddWithValue("@email", email)` à la place de la concaténation de chaînes, pour éviter l'injection SQL (ENF05).
- **Chaîne de connexion** dans `appsettings.json` (section `ConnectionStrings`), et non en dur dans le code.

---

## 8. Conception détaillée (exemple du module Session)

Le paquetage `5. Conception détaillée` montre le découpage d'un module à travers les trois couches. Les autres modules suivent le même schéma.

```mermaid
classDiagram
    direction TB
    class PlanifierSessionModel {
        <<RazorPage>>
        -Session Session
        -List~Seance~ Conflits
        +OnGet() void
        +OnPost() IActionResult
    }
    class ISessionService {
        <<interface>>
        +GetSessions() List~Session~
        +PlanifierSession(Session session) int
        +GetConflits(Session session) List~Seance~
        +RepondreProposition(int sessionId, bool accepte) void
        +PublierSession(int sessionId) void
    }
    class SessionService {
        <<service>>
        -ISessionRepository repository
    }
    class ISessionRepository {
        <<interface>>
        +GetAll() List~Session~
        +GetById(int id) Session
        +GetSeancesEnConflit(Session session) List~Seance~
        +Insert(Session session) int
        +UpdateStatut(int id, StatutSession statut) void
    }
    class SessionRepositoryMySql {
        <<repository>>
        -string connectionString
    }
    PlanifierSessionModel ..> ISessionService : utilise
    SessionService ..|> ISessionService
    SessionService ..> ISessionRepository : utilise
    SessionRepositoryMySql ..|> ISessionRepository
    SessionRepositoryMySql ..> Session : mappe
    SessionService ..> Session : manipule
```

Séquence de la planification d'une session à travers les couches (UC06) :

```mermaid
sequenceDiagram
    actor Resp as Responsable pédagogique
    participant Page as PlanifierSessionModel
    participant Svc as SessionService
    participant Repo as SessionRepositoryMySql
    participant DB as MySQL
    Resp->>Page: Enregistrer (session)
    Page->>Svc: PlanifierSession(session)
    Svc->>Repo: GetSeancesEnConflit(session)
    Repo->>DB: SELECT ... WHERE salle_id = @salle OR formateur = @formateur
    DB-->>Repo: séances
    Repo-->>Svc: conflits
    alt aucun conflit (RG01)
        Svc->>Repo: Insert(session)
        Repo->>DB: INSERT session / INSERT seance (transaction)
        Svc-->>Page: identifiant de la session
        Page-->>Resp: session proposée au formateur
    else salle ou formateur occupé
        Svc-->>Page: liste des conflits
        Page-->>Resp: message d'erreur
    end
```

---

## 9. Déploiement

```mermaid
flowchart LR
    subgraph C["Poste utilisateur (PC / tablette)"]
        NAV["Navigateur web"]
    end
    subgraph A["Serveur d'application"]
        RT["Kestrel / IIS<br/>ASP.NET Core Runtime 10"]
        APP["CentreFormation.Web.dll"]
    end
    subgraph D["Serveur de base de données"]
        MY["MySQL Server 8"]
        SC[("centre_formation")]
    end
    NAV -- "HTTPS (443)" --> RT
    RT --- APP
    APP -- "TCP/IP (3306)" --> MY
    MY --- SC
```

| Nœud | Configuration minimale |
|------|------------------------|
| Poste utilisateur | Navigateur récent (Chrome, Edge, Firefox), résolution ≥ 1280×720 ou tablette |
| Serveur d'application | Windows Server ou Linux, 4 vCPU, 8 Go RAM, ASP.NET Core Runtime 10 |
| Serveur de base de données | MySQL 8, 4 vCPU, 8 Go RAM, 100 Go SSD, sauvegarde quotidienne (ENF09) |
| Réseau | Réseau local de l'entreprise ; HTTPS entre le navigateur et le serveur |

En développement, les trois nœuds tournent sur le même poste (Visual Studio + MySQL local).

---

## 10. Estimation du coût (Use Case Points de Karner)

### Poids des acteurs (UAW)

| Acteur | Type | Poids |
|--------|------|-------|
| Stagiaire | complexe (interface graphique) | 3 |
| Agent administratif | complexe (interface graphique) | 3 |
| Responsable pédagogique | complexe (interface graphique) | 3 |
| Formateur | complexe (interface graphique) | 3 |
| Administrateur | complexe (interface graphique) | 3 |
| Horloge | simple (déclencheur automatique) | 1 |
| **UAW** | | **16** |

### Poids des cas d'utilisation (UUCW)

| Complexité | Poids | Nombre | Total |
|------------|-------|--------|-------|
| Simple | 5 | 16 | 80 |
| Moyen | 10 | 11 | 110 |
| Complexe | 15 | 1 | 15 |
| **UUCW** | | **28** | **205** |

**UUCP = UAW + UUCW = 16 + 205 = 221**

### Facteur de complexité technique (TCF)

| Code | Facteur | Poids | Valeur (0-5) | Pondéré |
|------|---------|-------|--------------|---------|
| T1 | Système distribué (client / serveur web / BD) | 2,0 | 3 | 6,0 |
| T2 | Exigences de performance | 1,0 | 2 | 2,0 |
| T3 | Efficacité pour l'utilisateur final | 1,0 | 3 | 3,0 |
| T4 | Complexité des traitements internes | 1,0 | 2 | 2,0 |
| T5 | Réutilisabilité du code | 1,0 | 3 | 3,0 |
| T6 | Facilité d'installation | 0,5 | 2 | 1,0 |
| T7 | Facilité d'utilisation | 0,5 | 4 | 2,0 |
| T8 | Portabilité | 2,0 | 2 | 4,0 |
| T9 | Facilité de modification | 1,0 | 3 | 3,0 |
| T10 | Accès concurrents | 1,0 | 2 | 2,0 |
| T11 | Sécurité | 1,0 | 4 | 4,0 |
| T12 | Accès pour des tiers | 1,0 | 0 | 0,0 |
| T13 | Formation des utilisateurs | 1,0 | 1 | 1,0 |

TFactor = 33,0 → **TCF = 0,6 + 0,01 × 33,0 = 0,930**

### Facteur environnemental (ECF)

| Code | Facteur | Poids | Valeur (0-5) | Pondéré |
|------|---------|-------|--------------|---------|
| E1 | Familiarité avec UML et le processus | 1,5 | 3 | 4,5 |
| E2 | Expérience du domaine (centre de formation) | 0,5 | 2 | 1,0 |
| E3 | Expérience en programmation orientée objet | 1,0 | 3 | 3,0 |
| E4 | Compétence de l'analyste principal | 0,5 | 3 | 1,5 |
| E5 | Motivation de l'équipe | 1,0 | 4 | 4,0 |
| E6 | Stabilité des exigences | 2,0 | 3 | 6,0 |
| E7 | Personnel à temps partiel | -1,0 | 3 | -3,0 |
| E8 | Difficulté du langage de programmation | -1,0 | 2 | -2,0 |

EFactor = 15,0 → **ECF = 1,4 − 0,03 × 15,0 = 0,950**

### Résultat

**UCP = UUCP × TCF × ECF = 221 × 0,930 × 0,950 ≈ 195,3**

| Équipe | Heures / UCP | Effort total |
|--------|--------------|--------------|
| Expérimentée | 15 h | ≈ 2 929 h |
| Moyenne (valeur du cours) | 20 h | ≈ 3 905 h |
| Débutante | 25 h | ≈ 4 881 h |

Les valeurs des facteurs sont des hypothèses de l'équipe et sont à ajuster en séance. Pour une équipe étudiante, il faut ensuite réduire le périmètre par priorité : les cas d'utilisation de priorité **Haute** forment le produit minimum viable.

---

## 11. Planification, risques et maintenance

### Planification (Scrum)

Le projet suit Scrum avec 3 sprints de 3 semaines, précédés d'une semaine de préparation. Chaque séance de TP sert de Daily Scrum. Les dates sont indicatives. Le détail est dans [sprint-planning.md](docs/sprint-planning.md).

```mermaid
gantt
    title Planification du projet
    dateFormat YYYY-MM-DD
    axisFormat %d/%m
    section Préparation
    Sprint 0 - analyse, modèle, environnement :s0, 2026-12-21, 7d
    section Développement
    Sprint 1 - comptes, formations, sessions :s1, after s0, 21d
    Sprint 2 - inscriptions, facturation :s2, after s1, 21d
    Sprint 3 - présences, attestations, tests :s3, after s2, 21d
```

### Risques

| Risque | Probabilité | Impact | Mesure |
|--------|-------------|--------|--------|
| Exigences mal comprises (énoncé incomplet) | Moyenne | Élevé | Validation du modèle avec l'enseignant avant le Sprint 1 ; revue à chaque fin de sprint |
| Retard dû à la charge des autres modules | Élevée | Moyen | Priorisation stricte du backlog (priorité Haute d'abord) |
| Conflits Git entre membres | Moyenne | Moyen | Branches par fonctionnalité, pull requests, petits commits |
| Problèmes d'installation (MySQL, .NET 10) | Moyenne | Moyen | Procédure d'installation commune ; script SQL de création versionné |
| Faille de sécurité (injection SQL, mots de passe) | Faible | Élevé | Requêtes paramétrées, hachage, revue de code |
| Perte de données | Faible | Élevé | Dépôt Git distant, sauvegarde quotidienne de la base |

### Maintenance

- **Corrective** : correction des anomalies signalées en recette, suivies dans les *Issues* GitHub.
- **Adaptative** : mises à jour de .NET et de MySQL, adaptation à un nouveau serveur.
- **Perfective** : évolutions possibles comme l'envoi des avis par e-mail ou le paiement en ligne, hors du périmètre actuel.

---

## 12. Ouvrir le modèle dans Enterprise Architect

- **Directement** : ouvrir `modele/CentreFormation.eap`. Ce fichier a été produit et vérifié avec EA Local ; son ouverture dans Enterprise Architect reste à tester.
- **Par import** : créer un projet, clic droit sur *Model* > **Import Package from XMI/XML…**, puis choisir `modele/CentreFormation.xml` (XMI 2.1).

| Paquetage EA | Contenu | Diagrammes |
|--------------|---------|------------|
| 1. Processus métiers | 5 processus | 5 diagrammes BPMN 2.0 |
| 2. Exigences | 66 exigences (EF, ENF, RG, EA, EI) | 11 diagrammes d'exigences |
| 3. Cas d'utilisation | 7 acteurs, 28 cas d'utilisation | 6 diagrammes de cas d'utilisation |
| 4. Modèle du domaine | 16 classes, 6 énumérations, 19 associations | Diagramme de classes |
| 5. Conception détaillée | Page, service et repository du module Session | 1 diagramme de classes |
| 6. Architecture logicielle | 6 composants | Architecture 3-tiers |
| 7. Déploiement | Nœuds, environnements d'exécution, artefacts | Diagramme de déploiement |

---

## Structure du dépôt

```
Genie_logiciel/
├── README.md              ← ce document
├── docs/
│   ├── analyse/           ← processus BPMN, exigences, cas d'utilisation
│   ├── product-backlog.md
│   └── sprint-planning.md
├── modele/                ← modèle Enterprise Architect (.eap) et XMI (.xml)
├── database/              ← scripts SQL (Sprint 1)
└── src/                   ← solution .NET (Sprint 1)
```

