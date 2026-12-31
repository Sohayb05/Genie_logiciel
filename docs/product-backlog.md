# Product Backlog : Gestion d'un centre de formation

Source : le cahier des charges ([README](../README.md)) et l'[analyse](analyse/). Les codes UC, EF, ENF et RG renvoient à ces documents.

> **À faire valider par l'enseignant.** La consigne ne décrit pas le centre : les processus, les règles et les seuils sont des hypothèses de l'équipe.

## 1. Vision du produit

Pour un centre de formation qui veut suivre ses sessions du besoin jusqu'à l'attestation,
l'application web réunit la planification, les inscriptions, la facturation, les présences et les résultats.
Elle évite les doubles réservations, respecte la capacité des sessions et donne à chaque stagiaire ses documents en ligne.

## 2. Epics

| Epic | Objectif | UC | US | Points |
|------|----------|----|----|--------|
| Comptes et accès | Réserver l'accès à des comptes personnels avec des rôles | UC01, UC02, UC03 | 3 | 13 |
| Formations et sessions | Planifier et publier des sessions sans conflit | UC04, UC05, UC06, UC07, UC08, UC09 | 5 | 17 |
| Inscriptions | Traiter les demandes et attribuer les places | UC10, UC11, UC12, UC13, UC14 | 4 | 16 |
| Facturation | Facturer, encaisser et fournir les documents | UC15, UC16, UC17, UC18, UC19 | 5 | 15 |
| Présences | Suivre l'assiduité et les absences | UC20, UC21, UC22, UC23, UC24 | 5 | 14 |
| Évaluation et attestation | Évaluer les stagiaires et délivrer les attestations | UC25, UC26, UC27, UC28 | 4 | 13 |
| **Total** | | **28 UC** | **26** | **88** |

## 3. Tableau récapitulatif

| ID | Titre | Epic | UC | Priorité | Points | Sprint | Dépendances |
|----|-------|------|----|----------|--------|--------|-------------|
| US-01 | Se connecter à l'application | Comptes et accès | UC01 | P0 | 5 | 1 | aucune |
| US-02 | Créer son compte stagiaire | Comptes et accès | UC02 | P0 | 3 | 1 | US-01 |
| US-03 | Gérer les comptes utilisateurs | Comptes et accès | UC03 | P0 | 5 | 1 | US-01 |
| US-04 | Gérer les formations | Formations et sessions | UC04 | P0 | 3 | 1 | US-01 |
| US-05 | Gérer les salles | Formations et sessions | UC05 | P1 | 2 | 1 | US-01 |
| US-06 | Planifier une session sans conflit | Formations et sessions | UC06, UC07 | P0 | 8 | 1 | US-03, US-04, US-05 |
| US-07 | Répondre à une proposition de session | Formations et sessions | UC08 | P1 | 2 | 1 | US-06 |
| US-08 | Valider et publier une session | Formations et sessions | UC09 | P0 | 2 | 1 | US-07 |
| US-09 | Consulter le catalogue | Inscriptions | UC10 | P0 | 3 | 1 | US-08 |
| US-10 | Déposer une demande d'inscription | Inscriptions | UC11 | P0 | 5 | 2 | US-02, US-09 |
| US-11 | Vérifier ou refuser une demande | Inscriptions | UC12, UC13 | P0 | 3 | 2 | US-10 |
| US-12 | Attribuer une place | Inscriptions | UC14 | P0 | 5 | 2 | US-11 |
| US-13 | Générer la facture | Facturation | UC15 | P0 | 5 | 2 | US-12 |
| US-14 | Enregistrer un paiement | Facturation | UC16 | P0 | 3 | 2 | US-13 |
| US-15 | Envoyer le reçu | Facturation | UC17 | P1 | 2 | 2 | US-14 |
| US-16 | Relancer les factures échues | Facturation | UC18 | P2 | 2 | 3 | US-13 |
| US-17 | Consulter ses documents | Facturation | UC19 | P1 | 3 | 2 | US-13 |
| US-18 | Générer la feuille de présence | Présences | UC20 | P0 | 3 | 3 | US-12 |
| US-19 | Saisir les présences | Présences | UC21 | P0 | 5 | 3 | US-18 |
| US-20 | Notifier une absence | Présences | UC22 | P2 | 2 | 3 | US-19 |
| US-21 | Déposer un justificatif d'absence | Présences | UC23 | P1 | 2 | 3 | US-19 |
| US-22 | Traiter une absence | Présences | UC24 | P1 | 2 | 3 | US-19, US-21 |
| US-23 | Saisir les résultats | Évaluation et attestation | UC25 | P0 | 3 | 3 | US-12 |
| US-24 | Vérifier les conditions de délivrance | Évaluation et attestation | UC26 | P0 | 3 | 3 | US-19, US-23 |
| US-25 | Valider une attestation | Évaluation et attestation | UC27 | P0 | 2 | 3 | US-24 |
| US-26 | Générer l'attestation en PDF | Évaluation et attestation | UC28 | P0 | 5 | 3 | US-17, US-25 |

### Priorité selon la valeur métier

| Priorité | US | Points |
|----------|----|--------|
| P0 (Must) | 18 | 71 |
| P1 (Should) | 6 | 13 |
| P2 (Could) | 2 | 4 |

| US | Priorité | Valeur métier |
|----|----------|---------------|
| US-01 Se connecter à l'application | P0 | Condition de tous les autres cas |
| US-02 Créer son compte stagiaire | P0 | Sans compte, aucune inscription en ligne |
| US-03 Gérer les comptes utilisateurs | P0 | Donne leurs accès aux employés et aux formateurs |
| US-04 Gérer les formations | P0 | Base du catalogue |
| US-06 Planifier une session sans conflit | P0 | Crée l'offre que le centre vend |
| US-08 Valider et publier une session | P0 | Ouvre les inscriptions |
| US-09 Consulter le catalogue | P0 | Point d'entrée des stagiaires |
| US-10 Déposer une demande d'inscription | P0 | Remplace le dossier papier |
| US-11 Vérifier ou refuser une demande | P0 | Garantit des dossiers conformes |
| US-12 Attribuer une place | P0 | Évite de dépasser la capacité |
| US-13 Générer la facture | P0 | Permet au centre d'être payé |
| US-14 Enregistrer un paiement | P0 | Suit les sommes dues |
| US-18 Générer la feuille de présence | P0 | Nécessaire pour faire l'appel |
| US-19 Saisir les présences | P0 | Conditionne l'attestation |
| US-23 Saisir les résultats | P0 | Conditionne l'attestation |
| US-24 Vérifier les conditions de délivrance | P0 | Applique les mêmes règles à tous |
| US-25 Valider une attestation | P0 | Engage la responsabilité du centre |
| US-26 Générer l'attestation en PDF | P0 | Résultat attendu par le stagiaire |
| US-05 Gérer les salles | P1 | Des salles initiales peuvent suffire au début |
| US-07 Répondre à une proposition de session | P1 | L'accord peut d'abord se faire par téléphone |
| US-15 Envoyer le reçu | P1 | Preuve de paiement pour le stagiaire |
| US-17 Consulter ses documents | P1 | Factures, reçus et attestations au même endroit |
| US-21 Déposer un justificatif d'absence | P1 | Évite les échanges de papiers |
| US-22 Traiter une absence | P1 | Fiabilise le suivi des absences |
| US-16 Relancer les factures échues | P2 | L'agent peut relancer lui-même |
| US-20 Notifier une absence | P2 | Confort, sans blocage du processus |

### Estimation

Les story points sont une **proposition de départ**. L'équipe doit les confirmer au Planning Poker : chaque membre vote avec une carte (1, 2, 3, 5, 8, 13), les votes extrêmes s'expliquent, puis l'équipe revote. Une US estimée à 13 est découpée. US de référence proposée : US-05 = 2 points.

## 4. Fiches des user stories

## Epic : Comptes et accès

### US-01 : Se connecter à l'application
**En tant qu**'utilisateur, **je veux** me connecter avec mon e-mail et mon mot de passe **afin d**'accéder uniquement aux fonctions de mon rôle.
- Epic : Comptes et accès
- Cas d'utilisation et exigences liés : UC01, EF01, ENF01, ENF02, ENF04
- Priorité : P0 (Must)
- Story points : 5
- Sprint : 1
- Dépendances : aucune
- Critères d'acceptation :
  - **Étant donné** un compte actif, **quand** je saisis un e-mail et un mot de passe corrects, **alors** ma session s'ouvre et j'arrive sur la page d'accueil de mon rôle
  - **Étant donné** un e-mail ou un mot de passe incorrect, **quand** je valide le formulaire, **alors** un message d'erreur s'affiche, sans préciser lequel des deux est faux, et aucune session n'est ouverte
  - **Étant donné** un utilisateur connecté, **quand** il ouvre une page réservée à un autre rôle, **alors** l'accès est refusé
- Tâches techniques (8 h) :
  - Pages (présentation) : page de connexion, accueil par rôle, authentification par cookie, autorisation par rôle (2 h)
  - Service (métier) : `ICompteService.Authentifier`, hachage salé des mots de passe (2,5 h)
  - Data en ADO.NET (données) : `IUtilisateurRepository.GetByEmail` (1,5 h)
  - Base MySQL : table `utilisateur` (0,5 h)
  - Tests : connexion réussie, mauvais mot de passe, compte inactif, accès interdit (1,5 h)

### US-02 : Créer son compte stagiaire
**En tant que** stagiaire, **je veux** créer mon compte en ligne **afin de** demander une inscription sans me déplacer.
- Epic : Comptes et accès
- Cas d'utilisation et exigences liés : UC02, EF02, ENF04
- Priorité : P0 (Must)
- Story points : 3
- Sprint : 1
- Dépendances : US-01
- Critères d'acceptation :
  - **Étant donné** un visiteur sans compte, **quand** il saisit son nom, son prénom, un e-mail et un mot de passe d'au moins 8 caractères, **alors** un compte actif au rôle stagiaire est créé et il peut se connecter
  - **Étant donné** un e-mail déjà utilisé, **quand** il valide le formulaire, **alors** la création est refusée avec un message clair
  - **Étant donné** un mot de passe de moins de 8 caractères, **quand** il valide le formulaire, **alors** la création est refusée et la règle est affichée
- Tâches techniques (5 h) :
  - Pages (présentation) : formulaire public de création de compte (1,5 h)
  - Service (métier) : `ICompteService.CreerCompteStagiaire` et contrôles (1 h)
  - Data en ADO.NET (données) : `IUtilisateurRepository.Insert` (1 h)
  - Base MySQL : unicité de l'e-mail dans `utilisateur` (0,5 h)
  - Tests : création valide, e-mail en double, mot de passe trop court (1 h)

### US-03 : Gérer les comptes utilisateurs
**En tant qu**'administrateur, **je veux** créer, modifier et désactiver des comptes et leur attribuer un rôle **afin de** donner à chaque personne l'accès adapté à son travail.
- Epic : Comptes et accès
- Cas d'utilisation et exigences liés : UC03, EF03, ENF02, ENF04
- Priorité : P0 (Must)
- Story points : 5
- Sprint : 1
- Dépendances : US-01
- Critères d'acceptation :
  - **Étant donné** un administrateur connecté, **quand** il crée un compte avec un e-mail, un mot de passe conforme et un rôle, **alors** le compte apparaît dans la liste et son propriétaire peut se connecter
  - **Étant donné** un compte désactivé, **quand** son propriétaire tente de se connecter, **alors** la connexion est refusée
  - **Étant donné** un e-mail déjà utilisé, **quand** l'administrateur enregistre, **alors** l'enregistrement est refusé avec un message clair
- Tâches techniques (8 h) :
  - Pages (présentation) : liste des comptes, formulaires de création et de modification, confirmation avant désactivation (2 h)
  - Service (métier) : création, modification et désactivation dans `ICompteService` (2,5 h)
  - Data en ADO.NET (données) : `GetAll`, `Insert` et `Update` dans `IUtilisateurRepository` (1,5 h)
  - Base MySQL : colonnes `role` et `actif` de `utilisateur` (0,5 h)
  - Tests : création, changement de rôle, désactivation, e-mail en double (1,5 h)

## Epic : Formations et sessions

### US-04 : Gérer les formations
**En tant que** responsable pédagogique, **je veux** créer et modifier une formation **afin de** proposer une offre à jour.
- Epic : Formations et sessions
- Cas d'utilisation et exigences liés : UC04, EF04
- Priorité : P0 (Must)
- Story points : 3
- Sprint : 1
- Dépendances : US-01
- Critères d'acceptation :
  - **Étant donné** un responsable connecté, **quand** il saisit un titre, une description, une durée, des prérequis et un tarif, **alors** la formation est enregistrée et apparaît dans la liste
  - **Étant donné** un titre vide, une durée nulle ou un tarif négatif, **quand** il enregistre, **alors** l'enregistrement est refusé et le champ en erreur est signalé
- Tâches techniques (5 h) :
  - Pages (présentation) : liste et formulaire des formations (1,5 h)
  - Service (métier) : `IFormationService` : ajout, modification, contrôles (1 h)
  - Data en ADO.NET (données) : `IFormationRepository` (1 h)
  - Base MySQL : table `formation` (0,5 h)
  - Tests : ajout, modification, valeurs invalides (1 h)

### US-05 : Gérer les salles
**En tant que** responsable pédagogique, **je veux** créer et modifier les salles et leur capacité **afin de** planifier les séances dans des lieux adaptés.
- Epic : Formations et sessions
- Cas d'utilisation et exigences liés : UC05, EF05
- Priorité : P1 (Should)
- Story points : 2
- Sprint : 1
- Dépendances : US-01
- Critères d'acceptation :
  - **Étant donné** un responsable connecté, **quand** il saisit un nom et une capacité, **alors** la salle est enregistrée et peut être choisie pour une session
  - **Étant donné** une capacité nulle ou négative, **quand** il enregistre, **alors** l'enregistrement est refusé avec un message clair
- Tâches techniques (3 h) :
  - Pages (présentation) : liste et formulaire des salles (1 h)
  - Service (métier) : `ISalleService` : ajout, modification, contrôles (0,5 h)
  - Data en ADO.NET (données) : `ISalleRepository` (0,5 h)
  - Base MySQL : table `salle` (0,5 h)
  - Tests : ajout, modification, capacité invalide (0,5 h)

### US-06 : Planifier une session sans conflit

  - **Étant donné** une salle de 12 places, **quand** le responsable saisit une session de plus de 12 places, **alors** l'enregistrement est refusé avec un message clair
  - **Étant donné** une date de début déjà passée, **quand** il enregistre, **alors** l'enregistrement est refusé avec un message clair
**En tant que** responsable pédagogique, **je veux** planifier une session avec une salle et un formateur disponibles **afin d**'éviter toute double réservation.
- Epic : Formations et sessions
- Cas d'utilisation et exigences liés : UC06, UC07, EF06, EF07, RG01, RG02
- Priorité : P0 (Must)
- Story points : 8
- Sprint : 1
- Dépendances : US-03, US-04, US-05
- Critères d'acceptation :
  - **Étant donné** une salle et un formateur libres, **quand** le responsable saisit la formation, les dates, les séances, le tarif et le nombre de places, **alors** la session est enregistrée au statut « Proposée » et transmise au formateur
  - **Étant donné** une salle ou un formateur déjà réservé à ces dates, **quand** il enregistre, **alors** l'enregistrement est refusé et le conflit est affiché (RG01)
  - **Étant donné** une date de fin avant la date de début ou un nombre de places nul, **quand** il enregistre, **alors** l'enregistrement est refusé et le champ en erreur est signalé
- Tâches techniques (13 h) :
  - Pages (présentation) : formulaire de session avec ses séances et affichage des conflits (3 h)
  - Service (métier) : `ISessionService.PlanifierSession` et `GetConflits` (4 h)
  - Data en ADO.NET (données) : `ISessionRepository` : recherche des conflits, insertion en transaction (3 h)
  - Base MySQL : tables `session` et `seance` (1 h)
  - Tests : sans conflit, salle occupée, formateur occupé, dates invalides (2 h)

### US-07 : Répondre à une proposition de session
**En tant que** formateur, **je veux** accepter ou refuser une session proposée **afin de** n'animer que les sessions pour lesquelles je suis disponible.
- Epic : Formations et sessions
- Cas d'utilisation et exigences liés : UC08, EF08, ENF03
- Priorité : P1 (Should)
- Story points : 2
- Sprint : 1
- Dépendances : US-06
- Critères d'acceptation :
  - **Étant donné** une session « Proposée » qui m'est affectée, **quand** je l'accepte, **alors** elle passe à « Acceptée » et le responsable peut la valider
  - **Étant donné** une session « Proposée » qui m'est affectée, **quand** je la refuse, **alors** elle passe à « Refusée » et le responsable doit la modifier
  - **Étant donné** une session proposée à un autre formateur, **quand** j'essaie d'y répondre, **alors** l'accès est refusé
- Tâches techniques (3 h) :
  - Pages (présentation) : page des sessions proposées, boutons Accepter et Refuser (1 h)
  - Service (métier) : `ISessionService.RepondreProposition` (0,5 h)
  - Data en ADO.NET (données) : `ISessionRepository.UpdateStatut` (0,5 h)
  - Base MySQL : colonne `statut` de `session` (0,5 h)
  - Tests : acceptation, refus, formateur non affecté (0,5 h)

### US-08 : Valider et publier une session
**En tant que** responsable pédagogique, **je veux** valider une session acceptée et la publier **afin d**'ouvrir les inscriptions.
- Epic : Formations et sessions
- Cas d'utilisation et exigences liés : UC09, EF09, RG02
- Priorité : P0 (Must)
- Story points : 2
- Sprint : 1
- Dépendances : US-07
- Critères d'acceptation :
  - **Étant donné** une session « Acceptée », **quand** le responsable la valide, **alors** elle passe à « Publiée » et apparaît au catalogue
  - **Étant donné** une session que le formateur n'a pas acceptée, **quand** il tente de la publier, **alors** la publication est refusée avec un message clair
- Tâches techniques (3 h) :
  - Pages (présentation) : bouton de publication avec confirmation (1 h)
  - Service (métier) : `ISessionService.PublierSession` (0,5 h)
  - Data en ADO.NET (données) : `ISessionRepository.UpdateStatut` (0,5 h)
  - Base MySQL : statut « Publiée » dans `session` (0,5 h)
  - Tests : publication, session non acceptée (0,5 h)

## Epic : Inscriptions

### US-09 : Consulter le catalogue
**En tant que** stagiaire, **je veux** consulter les sessions publiées **afin de** choisir une formation qui me convient.
- Epic : Inscriptions
- Cas d'utilisation et exigences liés : UC10, EF10, ENF10
- Priorité : P0 (Must)
- Story points : 3
- Sprint : 1
- Dépendances : US-08
- Critères d'acceptation :
  - **Étant donné** des sessions publiées, **quand** j'ouvre le catalogue, **alors** je vois la formation, les dates, le tarif et les places restantes de chaque session
  - **Étant donné** aucune session publiée, **quand** j'ouvre le catalogue, **alors** un message indique qu'aucune session n'est disponible
  - **Étant donné** une base de données inaccessible, **quand** j'ouvre le catalogue, **alors** un message d'erreur clair s'affiche, sans détail technique
- Tâches techniques (5 h) :
  - Pages (présentation) : catalogue public paginé et détail d'une session (1,5 h)
  - Service (métier) : `ISessionService.GetCatalogue` (1 h)
  - Data en ADO.NET (données) : `ISessionRepository.GetPubliees` (1 h)
  - Base MySQL : index sur le statut et les dates de `session` (0,5 h)
  - Tests : sessions publiées seulement, catalogue vide (1 h)

### US-10 : Déposer une demande d'inscription
**En tant que** stagiaire, **je veux** demander mon inscription à une session et joindre mon dossier **afin de** réserver ma place à distance.
- Epic : Inscriptions
- Cas d'utilisation et exigences liés : UC11, EF11, RG03, ENF03
- Priorité : P0 (Must)
- Story points : 5
- Sprint : 2
- Dépendances : US-02, US-09
- Critères d'acceptation :
  - **Étant donné** un stagiaire connecté et une session publiée, **quand** il joint ses pièces et envoie sa demande, **alors** la demande est enregistrée au statut « Déposée » et visible dans son espace
  - **Étant donné** un stagiaire déjà inscrit à cette session ou avec une demande en cours, **quand** il envoie une nouvelle demande, **alors** elle est refusée avec un message clair (RG03)
  - **Étant donné** un fichier de type ou de taille non autorisé, **quand** il envoie sa demande, **alors** le fichier est refusé et la règle est affichée
- Tâches techniques (8 h) :
  - Pages (présentation) : formulaire de demande avec envoi de fichiers, page « Mes demandes » (2 h)
  - Service (métier) : `IInscriptionService.DeposerDemande`, contrôle RG03 et contrôle des fichiers (2,5 h)
  - Data en ADO.NET (données) : `IDemandeRepository` : demande et pièces en transaction (1,5 h)
  - Base MySQL : tables `demande_inscription` et `piece_dossier` (0,5 h)
  - Tests : demande valide, doublon, fichier refusé (1,5 h)

### US-11 : Vérifier ou refuser une demande
**En tant qu**'agent administratif, **je veux** vérifier le dossier d'une demande et la refuser avec un motif si besoin **afin de** n'accepter que des stagiaires qui remplissent les prérequis.
- Epic : Inscriptions
- Cas d'utilisation et exigences liés : UC12, UC13, EF12, ENF07, RG05
- Priorité : P0 (Must)
- Story points : 3
- Sprint : 2
- Dépendances : US-10
- Critères d'acceptation :
  - **Étant donné** une demande « Déposée », **quand** l'agent l'ouvre, **alors** il voit le stagiaire, les pièces du dossier et les prérequis de la formation
  - **Étant donné** un dossier non valide, **quand** l'agent refuse la demande avec un motif, **alors** elle passe à « Refusée » et le stagiaire voit le motif dans son espace
  - **Étant donné** un refus sans motif, **quand** l'agent valide, **alors** le refus est bloqué et le motif est demandé (RG05)
- Tâches techniques (5 h) :
  - Pages (présentation) : liste des demandes, détail du dossier, formulaire de refus, avis dans l'espace du stagiaire (1,5 h)
  - Service (métier) : `IInscriptionService.RefuserDemande`, `INotificationService` (1 h)
  - Data en ADO.NET (données) : `IDemandeRepository.UpdateStatut`, `INotificationRepository` (1 h)
  - Base MySQL : colonnes `motif_refus`, `date_decision` et auteur de `demande_inscription`, table `notification` (0,5 h)
  - Tests : refus motivé, refus sans motif, notification créée (1 h)

### US-12 : Attribuer une place
**En tant qu**'agent administratif, **je veux** accepter une demande valide pour que la place soit attribuée automatiquement **afin de** respecter la capacité de la session.
- Epic : Inscriptions
- Cas d'utilisation et exigences liés : UC14, EF13, RG04, ENF07
- Priorité : P0 (Must)
- Story points : 5
- Sprint : 2
- Dépendances : US-11
- Critères d'acceptation :
  - **Étant donné** un dossier valide et une place libre, **quand** l'agent accepte la demande, **alors** l'inscription est créée, la demande passe à « Confirmée » et le stagiaire est prévenu
  - **Étant donné** un dossier valide et une session complète, **quand** l'agent accepte la demande, **alors** elle passe à « En attente » et le stagiaire est prévenu
  - **Étant donné** une seule place et deux acceptations simultanées, **quand** les deux sont traitées, **alors** une seule inscription est créée (RG04)
- Tâches techniques (8 h) :
  - Pages (présentation) : bouton d'acceptation et affichage du résultat (2 h)
  - Service (métier) : `IInscriptionService.AttribuerPlace` et avis au stagiaire (2,5 h)
  - Data en ADO.NET (données) : `IInscriptionRepository` : comptage et insertion dans une transaction avec verrou (1,5 h)
  - Base MySQL : table `inscription` (0,5 h)
  - Tests : place libre, session complète, acceptations simultanées (1,5 h)

## Epic : Facturation

### US-13 : Générer la facture
**En tant que** stagiaire, **je veux** recevoir ma facture dès que mon inscription est confirmée **afin de** connaître le montant et l'échéance à respecter.
- Epic : Facturation
- Cas d'utilisation et exigences liés : UC15, EF14, RG06, ENF13
- Priorité : P0 (Must)
- Story points : 5
- Sprint : 2
- Dépendances : US-12
- Critères d'acceptation :
  - **Étant donné** une inscription qui vient d'être confirmée, **quand** le système traite la confirmation, **alors** une facture numérotée est créée avec le tarif de la session et une échéance, et son PDF A4 est disponible
  - **Étant donné** une demande mise en liste d'attente, **quand** le système traite la demande, **alors** aucune facture n'est créée
  - **Étant donné** une inscription déjà facturée, **quand** une nouvelle génération est demandée, **alors** aucune seconde facture n'est créée (RG06)
- Tâches techniques (8 h) :
  - Pages (présentation) : lien de téléchargement de la facture (2 h)
  - Service (métier) : `IFactureService.Generer`, numérotation et PDF (2,5 h)
  - Data en ADO.NET (données) : `IFactureRepository.Insert` (1,5 h)
  - Base MySQL : table `facture`, unicité de l'inscription et du numéro (0,5 h)
  - Tests : facture créée, liste d'attente, doublon (1,5 h)

### US-14 : Enregistrer un paiement
**En tant qu**'agent administratif, **je veux** enregistrer un paiement total ou partiel **afin de** suivre ce qu'il reste à payer.
- Epic : Facturation
- Cas d'utilisation et exigences liés : UC16, EF15, RG08, RG09, ENF07, ENF08
- Priorité : P0 (Must)
- Story points : 3
- Sprint : 2
- Dépendances : US-13
- Critères d'acceptation :
  - **Étant donné** une facture non soldée, **quand** l'agent saisit un montant et un mode de paiement, **alors** le paiement est enregistré avec sa date et son auteur, et le reste à payer est recalculé
  - **Étant donné** un paiement égal au reste à payer, **quand** il est enregistré, **alors** la facture passe à « Soldée »
  - **Étant donné** un montant nul ou supérieur au reste à payer, **quand** l'agent valide, **alors** le paiement est refusé et le reste à payer est affiché (RG08)
- Tâches techniques (5 h) :
  - Pages (présentation) : liste des factures et formulaire de paiement (1,5 h)
  - Service (métier) : `IFactureService.EnregistrerPaiement` et calcul du reste à payer (1 h)
  - Data en ADO.NET (données) : `IPaiementRepository` en transaction (1 h)
  - Base MySQL : table `paiement` (0,5 h)
  - Tests : paiement partiel, solde, montant trop élevé (1 h)

### US-15 : Envoyer le reçu
**En tant que** stagiaire, **je veux** recevoir un reçu quand ma facture est soldée **afin de** prouver mon paiement.
- Epic : Facturation
- Cas d'utilisation et exigences liés : UC17, EF17, ENF13
- Priorité : P1 (Should)
- Story points : 2
- Sprint : 2
- Dépendances : US-14
- Critères d'acceptation :
  - **Étant donné** une facture qui vient d'être soldée, **quand** le paiement est enregistré, **alors** un reçu PDF numéroté est disponible dans mon espace
  - **Étant donné** une facture partiellement payée, **quand** le paiement est enregistré, **alors** aucun reçu n'est créé
- Tâches techniques (3 h) :
  - Pages (présentation) : lien de téléchargement du reçu (1 h)
  - Service (métier) : génération du reçu dans `IFactureService` (0,5 h)
  - Data en ADO.NET (données) : `IRecuRepository` (0,5 h)
  - Base MySQL : table `recu` (0,5 h)
  - Tests : facture soldée, facture partiellement payée (0,5 h)

### US-16 : Relancer les factures échues
**En tant qu**'agent administratif, **je veux** que les factures échues soient relancées automatiquement **afin de** réduire les retards de paiement.
- Epic : Facturation
- Cas d'utilisation et exigences liés : UC18, EF16, RG07
- Priorité : P2 (Could)
- Story points : 2
- Sprint : 3
- Dépendances : US-13
- Critères d'acceptation :
  - **Étant donné** une facture non soldée dont l'échéance est dépassée, **quand** le traitement quotidien s'exécute, **alors** le stagiaire reçoit une relance dans son espace
  - **Étant donné** une facture soldée, **quand** le traitement s'exécute, **alors** aucune relance n'est envoyée
  - **Étant donné** une relance déjà envoyée pour cette facture, **quand** le traitement s'exécute à nouveau, **alors** aucune relance en double n'est créée
- Tâches techniques (3 h) :
  - Pages (présentation) : affichage de la relance dans l'espace du stagiaire (1 h)
  - Service (métier) : tâche planifiée et `IFactureService.RelancerEchues` (0,5 h)
  - Data en ADO.NET (données) : `IFactureRepository.GetEchues` (0,5 h)
  - Base MySQL : date de relance dans `facture` (0,5 h)
  - Tests : facture échue, soldée, déjà relancée (0,5 h)

### US-17 : Consulter ses documents
**En tant que** stagiaire, **je veux** retrouver mes factures, reçus et attestations dans mon espace **afin de** les télécharger quand j'en ai besoin.
- Epic : Facturation
- Cas d'utilisation et exigences liés : UC19, EF14, EF17, EF26, ENF03
- Priorité : P1 (Should)
- Story points : 3
- Sprint : 2
- Dépendances : US-13
- Critères d'acceptation :
  - **Étant donné** un stagiaire qui a des documents, **quand** il ouvre « Mes documents », **alors** il voit leur liste et peut télécharger chaque PDF
  - **Étant donné** un stagiaire connecté, **quand** il ouvre l'adresse du document d'une autre personne, **alors** l'accès est refusé (ENF03)
  - **Étant donné** un stagiaire sans document, **quand** il ouvre « Mes documents », **alors** un message indique que la liste est vide
- Tâches techniques (5 h) :
  - Pages (présentation) : page « Mes documents » et téléchargement (1,5 h)
  - Service (métier) : `IDocumentService` et contrôle du propriétaire (1 h)
  - Data en ADO.NET (données) : lecture des documents par stagiaire (1 h)
  - Base MySQL : aucune nouvelle table (0,5 h)
  - Tests : liste, document d'une autre personne, liste vide (1 h)

## Epic : Présences

### US-18 : Générer la feuille de présence
**En tant que** formateur, **je veux** trouver la feuille de présence prête le jour de la séance **afin de** faire l'appel sans préparer de liste.
- Epic : Présences
- Cas d'utilisation et exigences liés : UC20, EF18
- Priorité : P0 (Must)
- Story points : 3
- Sprint : 3
- Dépendances : US-12
- Critères d'acceptation :
  - **Étant donné** une séance prévue aujourd'hui, **quand** le traitement quotidien s'exécute, **alors** une feuille est créée avec tous les stagiaires inscrits, au statut « Non saisi »
  - **Étant donné** une feuille déjà créée, **quand** le traitement s'exécute à nouveau, **alors** aucun doublon n'est créé
  - **Étant donné** une session sans inscrit, **quand** le traitement s'exécute, **alors** aucune ligne n'est créée et le formateur voit un message
- Tâches techniques (5 h) :
  - Pages (présentation) : liste des séances du formateur et feuille de présence (1,5 h)
  - Service (métier) : tâche planifiée et `IPresenceService.GenererFeuilles` (1 h)
  - Data en ADO.NET (données) : `IPresenceRepository.InsertFeuille` (1 h)
  - Base MySQL : table `presence`, unicité séance et inscription (0,5 h)
  - Tests : génération, second passage, session sans inscrit (1 h)

### US-19 : Saisir les présences
**En tant que** formateur, **je veux** marquer les présents et les absents **afin de** suivre l'assiduité de chaque stagiaire.
- Epic : Présences
- Cas d'utilisation et exigences liés : UC21, EF19, RG10, ENF03
- Priorité : P0 (Must)
- Story points : 5
- Sprint : 3
- Dépendances : US-18
- Critères d'acceptation :
  - **Étant donné** une feuille de présence de ma session, **quand** je marque chaque stagiaire et je valide, **alors** les présences sont enregistrées et le taux d'assiduité est recalculé
  - **Étant donné** un stagiaire sans statut, **quand** je valide la feuille, **alors** la validation est refusée et la ligne manquante est signalée
  - **Étant donné** une session d'un autre formateur, **quand** j'ouvre sa feuille, **alors** l'accès est refusé (RG10)
- Tâches techniques (8 h) :
  - Pages (présentation) : feuille de présence avec saisie par ligne, utilisable sur tablette (2 h)
  - Service (métier) : `IPresenceService.Valider` et calcul du taux (2,5 h)
  - Data en ADO.NET (données) : `IPresenceRepository.UpdateStatuts` en transaction (1,5 h)
  - Base MySQL : statuts de `presence` (0,5 h)
  - Tests : validation, ligne manquante, calcul du taux, formateur non affecté (1,5 h)

### US-20 : Notifier une absence
**En tant que** stagiaire, **je veux** être prévenu quand je suis marqué absent **afin de** pouvoir justifier mon absence.
- Epic : Présences
- Cas d'utilisation et exigences liés : UC22, EF20
- Priorité : P2 (Could)
- Story points : 2
- Sprint : 3
- Dépendances : US-19
- Critères d'acceptation :
  - **Étant donné** une feuille validée où je suis absent, **quand** le système traite la validation, **alors** je reçois un avis d'absence dans mon espace
  - **Étant donné** une feuille validée où je suis présent, **quand** le système traite la validation, **alors** je ne reçois aucun avis
- Tâches techniques (3 h) :
  - Pages (présentation) : affichage de l'avis dans l'espace du stagiaire (1 h)
  - Service (métier) : appel de `INotificationService` après la validation (0,5 h)
  - Data en ADO.NET (données) : `INotificationRepository.Insert` (0,5 h)
  - Base MySQL : table `notification` existante (0,5 h)
  - Tests : absent notifié, présent non notifié (0,5 h)

### US-21 : Déposer un justificatif d'absence
**En tant que** stagiaire, **je veux** joindre un justificatif à une absence **afin de** faire reconnaître mon absence comme justifiée.
- Epic : Présences
- Cas d'utilisation et exigences liés : UC23, EF21, ENF03
- Priorité : P1 (Should)
- Story points : 2
- Sprint : 3
- Dépendances : US-19
- Critères d'acceptation :
  - **Étant donné** une absence non traitée, **quand** je joins un fichier autorisé, **alors** le justificatif est enregistré et l'agent peut le consulter
  - **Étant donné** un fichier de type ou de taille non autorisé, **quand** je l'envoie, **alors** il est refusé et la règle est affichée
- Tâches techniques (3 h) :
  - Pages (présentation) : page « Mes absences » et envoi de fichier (1 h)
  - Service (métier) : `IPresenceService.DeposerJustificatif` et contrôle du fichier (0,5 h)
  - Data en ADO.NET (données) : `IJustificatifRepository.Insert` (0,5 h)
  - Base MySQL : table `justificatif` (0,5 h)
  - Tests : dépôt valide, fichier refusé (0,5 h)

### US-22 : Traiter une absence
**En tant qu**'agent administratif, **je veux** classer une absence comme justifiée ou non justifiée **afin de** tenir un suivi d'assiduité fiable.
- Epic : Présences
- Cas d'utilisation et exigences liés : UC24, EF22, RG11
- Priorité : P1 (Should)
- Story points : 2
- Sprint : 3
- Dépendances : US-19, US-21
- Critères d'acceptation :
  - **Étant donné** une absence avec un justificatif, **quand** l'agent l'accepte, **alors** elle passe à « Absent justifié »
  - **Étant donné** une absence sans justificatif, **quand** l'agent tente de la classer comme justifiée, **alors** l'action est refusée : elle ne peut être que « Absent non justifié » (RG11)
- Tâches techniques (3 h) :
  - Pages (présentation) : liste des absences à traiter et consultation du justificatif (1 h)
  - Service (métier) : `IPresenceService.TraiterAbsence` (0,5 h)
  - Data en ADO.NET (données) : `IPresenceRepository.UpdateStatut` (0,5 h)
  - Base MySQL : statuts de `presence` (0,5 h)
  - Tests : absence justifiée, absence sans justificatif (0,5 h)

## Epic : Évaluation et attestation

### US-23 : Saisir les résultats
**En tant que** formateur, **je veux** saisir la note et l'appréciation de chaque stagiaire **afin de** rendre compte du niveau atteint.
- Epic : Évaluation et attestation
- Cas d'utilisation et exigences liés : UC25, EF23, ENF03
- Priorité : P0 (Must)
- Story points : 3
- Sprint : 3
- Dépendances : US-12
- Critères d'acceptation :
  - **Étant donné** une session terminée qui m'est affectée, **quand** je saisis une note entre 0 et 20 et une appréciation, **alors** le résultat est enregistré
  - **Étant donné** une note hors de 0 à 20, **quand** j'enregistre, **alors** la saisie est refusée avec un message clair
  - **Étant donné** une session d'un autre formateur, **quand** j'ouvre la page des résultats, **alors** l'accès est refusé
- Tâches techniques (5 h) :
  - Pages (présentation) : tableau de saisie des résultats (1,5 h)
  - Service (métier) : `IEvaluationService.Enregistrer` et contrôles (1 h)
  - Data en ADO.NET (données) : `IEvaluationRepository` (1 h)
  - Base MySQL : table `evaluation` (0,5 h)
  - Tests : note valide, note hors limites, formateur non affecté (1 h)

### US-24 : Vérifier les conditions de délivrance
**En tant que** responsable pédagogique, **je veux** que l'assiduité et la note soient vérifiées automatiquement **afin de** ne traiter que les attestations justifiées.
- Epic : Évaluation et attestation
- Cas d'utilisation et exigences liés : UC26, EF24, RG12
- Priorité : P0 (Must)
- Story points : 3
- Sprint : 3
- Dépendances : US-19, US-23
- Critères d'acceptation :
  - **Étant donné** un stagiaire avec au moins 80 % d'assiduité et 10 sur 20, **quand** son résultat est enregistré, **alors** son attestation apparaît dans la liste à valider
  - **Étant donné** un stagiaire sous l'un des deux seuils, **quand** son résultat est enregistré, **alors** il n'apparaît pas dans la liste et reçoit un avis de non-délivrance avec la raison
  - **Étant donné** une feuille de présence non validée, **quand** le résultat est enregistré, **alors** la vérification est bloquée et la feuille manquante est signalée
- Tâches techniques (5 h) :
  - Pages (présentation) : liste des attestations à valider (1,5 h)
  - Service (métier) : `IAttestationService.VerifierConditions`, seuils dans la configuration (1 h)
  - Data en ADO.NET (données) : lecture du taux et de la note (1 h)
  - Base MySQL : aucune nouvelle table (0,5 h)
  - Tests : valeurs aux seuils exacts, sous les seuils, feuille manquante (1 h)

### US-25 : Valider une attestation
**En tant que** responsable pédagogique, **je veux** valider l'attestation d'un stagiaire qui remplit les conditions **afin de** garantir sa valeur.
- Epic : Évaluation et attestation
- Cas d'utilisation et exigences liés : UC27, EF25, ENF07, ENF08, RG12
- Priorité : P0 (Must)
- Story points : 2
- Sprint : 3
- Dépendances : US-24
- Critères d'acceptation :
  - **Étant donné** une attestation à valider, **quand** le responsable la valide, **alors** la validation est enregistrée avec sa date et son auteur
  - **Étant donné** un stagiaire qui ne remplit pas les conditions, **quand** une validation est tentée, **alors** elle est refusée (RG12)
- Tâches techniques (3 h) :
  - Pages (présentation) : bouton de validation avec confirmation (1 h)
  - Service (métier) : `IAttestationService.Valider` (0,5 h)
  - Data en ADO.NET (données) : `IAttestationRepository.Insert` (0,5 h)
  - Base MySQL : table `attestation` (0,5 h)
  - Tests : validation, conditions non remplies (0,5 h)

### US-26 : Générer l'attestation en PDF
**En tant que** stagiaire, **je veux** recevoir mon attestation en PDF **afin de** prouver que j'ai suivi la formation.
- Epic : Évaluation et attestation
- Cas d'utilisation et exigences liés : UC28, EF26, RG13, ENF13
- Priorité : P0 (Must)
- Story points : 5
- Sprint : 3
- Dépendances : US-17, US-25
- Critères d'acceptation :
  - **Étant donné** une attestation validée, **quand** le système la génère, **alors** un PDF A4 avec un numéro unique est disponible dans « Mes documents »
  - **Étant donné** une attestation déjà générée, **quand** une nouvelle génération est demandée, **alors** le document existant est renvoyé, sans nouveau numéro (RG13)
  - **Étant donné** une erreur pendant la création du PDF, **quand** le système la détecte, **alors** un message clair s'affiche et la génération peut être relancée
- Tâches techniques (8 h) :
  - Pages (présentation) : téléchargement depuis « Mes documents » (2 h)
  - Service (métier) : `IAttestationService.Generer`, numérotation et PDF (2,5 h)
  - Data en ADO.NET (données) : `IAttestationRepository` : lecture et mise à jour (1,5 h)
  - Base MySQL : unicité du numéro dans `attestation` (0,5 h)
  - Tests : génération, second appel, erreur PDF (1,5 h)

## 5. Tâches techniques transverses

Ce ne sont pas des user stories : elles n'ont pas de story points et sont comptées en heures.

| ID | Tâche | Exigences | Sprint | Heures |
|----|-------|-----------|--------|--------|
| T-01 | Installer .NET 10, MySQL 8, Git et l'IDE sur les 6 postes : 3 avec Visual Studio 2026, 3 avec VS Code et C# Dev Kit. Ajouter `.gitignore`, `.gitattributes` et `global.json` | EI01, EI03, EI05, EI06 | 0 | 6 |
| T-02 | Créer Web, Business, Data, Models et Tests, avec l'injection de dépendances | EA01 à EA06, EI02 | 0 | 3 |
| T-03 | Créer le script SQL versionné, complété à chaque sprint avec les tables nécessaires | EA05 | 1, 2, 3 | 7 |
| T-04 | Insérer un compte par rôle, des formations et des salles de test | EF03, EF04, EF05 | 1 | 1 |
| T-05 | Créer la mise en page Bootstrap 5 en français, le menu par rôle et la redirection HTTPS | ENF06, ENF11, ENF12, EI04 | 1 | 2 |
| T-06 | Planifier une sauvegarde quotidienne avec mysqldump et tester une restauration | ENF09 | 3 | 2 |
| T-07 | Mesurer l'affichage du catalogue avec 500 sessions (moins de 2 s) | ENF10 | 3 | 2 |
| T-08 | Automatiser les scénarios principaux des 5 processus métiers | EI07 | 3 | 8 |

ENF05 (requêtes paramétrées) s'applique à toutes les US et figure dans la Definition of Done.

## 6. Definition of Ready

Une US peut entrer dans un sprint si :

- [ ] elle suit le format « En tant que, je veux, afin de » et cite ses UC et exigences ;
- [ ] ses critères d'acceptation sont écrits, dont au moins un cas d'erreur ;
- [ ] elle est estimée par l'équipe au Planning Poker et vaut 8 points au maximum ;
- [ ] ses dépendances sont terminées ou planifiées plus tôt dans le même sprint ;
- [ ] les hypothèses qui la concernent (section 8) sont validées ;
- [ ] ses tâches techniques sont identifiées et estimées en heures.

## 7. Definition of Done

Une US est terminée si :

- [ ] tous ses critères d'acceptation sont vérifiés ;
- [ ] le code respecte les 3 couches : la page appelle un service, le service appelle un repository ;
- [ ] toutes les requêtes SQL sont paramétrées (ENF05) ;
- [ ] les pages exigent une connexion et le bon rôle, sauf les pages publiques (ENF01, ENF02) ;
- [ ] les tests unitaires MSTest du service passent ;
- [ ] l'interface est en français, avec des erreurs claires, et utilisable sur PC et tablette (ENF11, ENF12) ;
- [ ] le script SQL versionné est à jour ;
- [ ] la pull request est relue par un autre membre et fusionnée ;
- [ ] la fonction est démontrable en Sprint Review.

## 8. Hypothèses à valider

| N° | Hypothèse retenue | US | À valider avant |
|----|-------------------|----|-----------------|
| H1 | Les 5 processus couvrent le périmètre attendu | toutes | Sprint 1 |
| H2 | .NET Razor Pages, ADO.NET et MySQL sont autorisés | toutes | Sprint 1 |
| H3 | Le stagiaire crée son compte et s'inscrit lui-même en ligne | US-02, US-10 | Sprint 1 |
| H4 | Les paiements sont enregistrés par l'agent, sans paiement en ligne | US-14 | Sprint 2 |
| H5 | Les avis et documents sont dans l'espace du stagiaire, sans e-mail | US-11, US-13, US-15, US-16, US-20 | Sprint 2 |
| H6 | Le délai d'échéance d'une facture est configurable : l'équipe doit fixer sa valeur | US-13, US-16 | Sprint 2 |
| H7 | L'attestation exige 80 % d'assiduité et 10 sur 20 | US-24 | Sprint 3 |

**Question ouverte pour US-24 :** une absence justifiée compte-t-elle dans le taux d'assiduité ? À trancher avant le Sprint 3.

### Hors périmètre

- Annulation d'une inscription ou d'une session.
- Passage automatique de la liste d'attente à l'inscription.
- Paiement en ligne et envoi d'e-mails.
- Déconnexion : absente des cas d'utilisation. À ajouter à UC01 si l'équipe la veut.

## 9. Matrice de couverture UC -> US

| UC | Cas d'utilisation | US | Couvert |
|----|-------------------|----|---------|
| UC01 | S'authentifier | US-01 | Oui |
| UC02 | Créer son compte stagiaire | US-02 | Oui |
| UC03 | Gérer les comptes utilisateurs | US-03 | Oui |
| UC04 | Gérer les formations | US-04 | Oui |
| UC05 | Gérer les salles | US-05 | Oui |
| UC06 | Planifier une session | US-06 | Oui |
| UC07 | Vérifier les disponibilités | US-06 | Oui |
| UC08 | Répondre à une proposition de session | US-07 | Oui |
| UC09 | Valider et publier une session | US-08 | Oui |
| UC10 | Consulter le catalogue | US-09 | Oui |
| UC11 | Déposer une demande d'inscription | US-10 | Oui |
| UC12 | Vérifier une demande d'inscription | US-11 | Oui |
| UC13 | Refuser la demande | US-11 | Oui |
| UC14 | Attribuer une place | US-12 | Oui |
| UC15 | Générer la facture | US-13 | Oui |
| UC16 | Enregistrer un paiement | US-14 | Oui |
| UC17 | Envoyer le reçu | US-15 | Oui |
| UC18 | Relancer les factures échues | US-16 | Oui |
| UC19 | Consulter ses documents | US-17 | Oui |
| UC20 | Générer la feuille de présence | US-18 | Oui |
| UC21 | Saisir les présences | US-19 | Oui |
| UC22 | Notifier une absence | US-20 | Oui |
| UC23 | Déposer un justificatif d'absence | US-21 | Oui |
| UC24 | Traiter une absence | US-22 | Oui |
| UC25 | Saisir les résultats | US-23 | Oui |
| UC26 | Vérifier les conditions de délivrance | US-24 | Oui |
| UC27 | Valider une attestation | US-25 | Oui |
| UC28 | Générer l'attestation | US-26 | Oui |

**Résultat : 28 UC couverts sur 28, 0 non couvert.**
