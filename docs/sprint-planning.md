# Sprint Planning : Gestion d'un centre de formation

Les fiches complètes des US sont dans [product-backlog.md](product-backlog.md).

> Les dates sont une proposition, à ajuster à la date de rendu fixée par l'enseignant.

## 1. Équipe et rôles

| Rôle | Responsabilité | Membre |
|------|----------------|--------|
| Product Owner | Priorise le backlog et accepte les US | À attribuer |
| Scrum Master | Anime les réunions et lève les blocages | À attribuer |
| Développeurs | Conçoivent, codent et testent les US | À attribuer (4 membres) |

Le Product Owner et le Scrum Master participent aussi au développement : la capacité compte les 6 membres.

## 2. Capacité

| Donnée | Valeur |
|--------|--------|
| Membres | 6 |
| Disponibilité | 5 h par semaine et par membre |
| Capacité brute d'un sprint de 3 semaines | 6 × 5 × 3 = 90 h |
| Réunions Scrum et revues de code (20 %, hypothèse) | 18 h |
| **Capacité nette** | **72 h**, soit 12 h par membre |
| Hypothèse de départ | environ 1,6 h par story point |

Les heures sont une hypothèse, sans historique pour la confirmer. À la fin du Sprint 1, l'équipe les corrige avec sa vélocité réelle.

## 3. Vue d'ensemble

| Sprint | Dates | Thème | US | Points | Heures US | Heures techniques | Total | Marge sur 72 h |
|--------|-------|-------|----|--------|-----------|-------------------|-------|-------|
| 0 | 21/12/2026 au 27/12/2026 | Préparation | 0 | 0 | 0 | 9 | 9 | |
| 1 | 28/12/2026 au 17/01/2027 | Comptes, formations et sessions | 9 | 33 | 53 | 6 | 59 | 13 |
| 2 | 18/01/2027 au 07/02/2027 | Inscriptions et facturation | 7 | 26 | 42 | 2 | 44 | 28 |
| 3 | 08/02/2027 au 28/02/2027 | Présences, évaluation et attestations | 10 | 29 | 46 | 14 | 60 | 12 |
| **Total** | | | **26** | **88** | **141** | **31** | **172** | |

La consigne demande 2 ou 3 sprints. La semaine de préparation (Sprint 0) ne livre aucune US.

- L'ordre suit les processus métiers : une session publiée, puis des inscriptions, puis des présences et des attestations.
- Le Sprint 1 a le plus de points, car toute la suite en dépend. Il contient aussi le Nouvel An.
- Le Sprint 3 garde du temps pour les tests Selenium, la sauvegarde et la mesure de performance.
- En cas de retard, les US P2 (US-16 et US-20) sont retirées en premier.

## 4. Daily Scrum

Chaque séance de TP sert de Daily Scrum, en 15 minutes. Chaque membre répond à trois questions : ce qui est terminé, ce qui est prévu, ce qui bloque. Le GitHub Project est mis à jour pendant la séance.

| Séance de TP | Terminé | Prévu | Blocages |
|--------------|---------|-------|----------|
| À compléter | | | |

## 5. Sprint 0 : préparation

- **Objectif :** l'équipe est prête à développer dès le premier jour du Sprint 1.
- **Dates :** 21/12/2026 au 27/12/2026 (1 semaine)
- **Livrable démontrable :** analyse et modèle relus, solution .NET vide qui démarre sur chaque poste.

À faire :

- [ ] Faire valider l'analyse et les hypothèses H1 à H3 par l'enseignant
- [ ] Attribuer les rôles de Product Owner et de Scrum Master
- [ ] Estimer les US au Planning Poker
- [ ] T-01 : installer l'environnement sur les 6 postes (6 h)
- [ ] T-02 : créer la solution et ses 5 projets (3 h)

## 6. Sprint 1 : comptes, formations et sessions

### Sprint Planning

- **Objectif :** Le centre planifie une session sans conflit et la publie au catalogue.
- **Dates :** 28/12/2026 au 17/01/2027 (3 semaines)
- **Total de points :** 33
- **Charge :** 59 h sur 72 h

| Ordre | US | Titre | Priorité | Points | Heures | Dépendances |
|-------|----|-------|----------|--------|--------|-------------|
| 1 | US-01 | Se connecter à l'application | P0 | 5 | 8 | aucune |
| 2 | US-03 | Gérer les comptes utilisateurs | P0 | 5 | 8 | US-01 |
| 3 | US-02 | Créer son compte stagiaire | P0 | 3 | 5 | US-01 |
| 4 | US-04 | Gérer les formations | P0 | 3 | 5 | US-01 |
| 5 | US-05 | Gérer les salles | P1 | 2 | 3 | US-01 |
| 6 | US-06 | Planifier une session sans conflit | P0 | 8 | 13 | US-03, US-04, US-05 |
| 7 | US-07 | Répondre à une proposition de session | P1 | 2 | 3 | US-06 |
| 8 | US-08 | Valider et publier une session | P0 | 2 | 3 | US-07 |
| 9 | US-09 | Consulter le catalogue | P0 | 3 | 5 | US-08 |

### Sprint Backlog

| US ou tâche | Travail | Heures | Responsable | État |
|-------------|---------|--------|-------------|------|
| T-03 | Créer le script SQL versionné, complété à chaque sprint avec les tables nécessaires | 3 | À définir | À faire |
| T-04 | Insérer un compte par rôle, des formations et des salles de test | 1 | À définir | À faire |
| T-05 | Créer la mise en page Bootstrap 5 en français, le menu par rôle et la redirection HTTPS | 2 | À définir | À faire |
| US-01 | Pages (présentation) : page de connexion, accueil par rôle, authentification par cookie, autorisation par rôle | 2 | À définir | À faire |
| US-01 | Service (métier) : `ICompteService.Authentifier`, hachage salé des mots de passe | 2,5 | À définir | À faire |
| US-01 | Data en ADO.NET (données) : `IUtilisateurRepository.GetByEmail` | 1,5 | À définir | À faire |
| US-01 | Base MySQL : table `utilisateur` | 0,5 | À définir | À faire |
| US-01 | Tests : connexion réussie, mauvais mot de passe, compte inactif, accès interdit | 1,5 | À définir | À faire |
| US-03 | Pages (présentation) : liste des comptes, formulaires de création et de modification, confirmation avant désactivation | 2 | À définir | À faire |
| US-03 | Service (métier) : création, modification et désactivation dans `ICompteService` | 2,5 | À définir | À faire |
| US-03 | Data en ADO.NET (données) : `GetAll`, `Insert` et `Update` dans `IUtilisateurRepository` | 1,5 | À définir | À faire |
| US-03 | Base MySQL : colonnes `role` et `actif` de `utilisateur` | 0,5 | À définir | À faire |
| US-03 | Tests : création, changement de rôle, désactivation, e-mail en double | 1,5 | À définir | À faire |
| US-02 | Pages (présentation) : formulaire public de création de compte | 1,5 | À définir | À faire |
| US-02 | Service (métier) : `ICompteService.CreerCompteStagiaire` et contrôles | 1 | À définir | À faire |
| US-02 | Data en ADO.NET (données) : `IUtilisateurRepository.Insert` | 1 | À définir | À faire |
| US-02 | Base MySQL : unicité de l'e-mail dans `utilisateur` | 0,5 | À définir | À faire |
| US-02 | Tests : création valide, e-mail en double, mot de passe trop court | 1 | À définir | À faire |
| US-04 | Pages (présentation) : liste et formulaire des formations | 1,5 | À définir | À faire |
| US-04 | Service (métier) : `IFormationService` : ajout, modification, contrôles | 1 | À définir | À faire |
| US-04 | Data en ADO.NET (données) : `IFormationRepository` | 1 | À définir | À faire |
| US-04 | Base MySQL : table `formation` | 0,5 | À définir | À faire |
| US-04 | Tests : ajout, modification, valeurs invalides | 1 | À définir | À faire |
| US-05 | Pages (présentation) : liste et formulaire des salles | 1 | À définir | À faire |
| US-05 | Service (métier) : `ISalleService` : ajout, modification, contrôles | 0,5 | À définir | À faire |
| US-05 | Data en ADO.NET (données) : `ISalleRepository` | 0,5 | À définir | À faire |
| US-05 | Base MySQL : table `salle` | 0,5 | À définir | À faire |
| US-05 | Tests : ajout, modification, capacité invalide | 0,5 | À définir | À faire |
| US-06 | Pages (présentation) : formulaire de session avec ses séances et affichage des conflits | 3 | À définir | À faire |
| US-06 | Service (métier) : `ISessionService.PlanifierSession` et `GetConflits` | 4 | À définir | À faire |
| US-06 | Data en ADO.NET (données) : `ISessionRepository` : recherche des conflits, insertion en transaction | 3 | À définir | À faire |
| US-06 | Base MySQL : tables `session` et `seance` | 1 | À définir | À faire |
| US-06 | Tests : sans conflit, salle occupée, formateur occupé, dates invalides | 2 | À définir | À faire |
| US-07 | Pages (présentation) : page des sessions proposées, boutons Accepter et Refuser | 1 | À définir | À faire |
| US-07 | Service (métier) : `ISessionService.RepondreProposition` | 0,5 | À définir | À faire |
| US-07 | Data en ADO.NET (données) : `ISessionRepository.UpdateStatut` | 0,5 | À définir | À faire |
| US-07 | Base MySQL : colonne `statut` de `session` | 0,5 | À définir | À faire |
| US-07 | Tests : acceptation, refus, formateur non affecté | 0,5 | À définir | À faire |
| US-08 | Pages (présentation) : bouton de publication avec confirmation | 1 | À définir | À faire |
| US-08 | Service (métier) : `ISessionService.PublierSession` | 0,5 | À définir | À faire |
| US-08 | Data en ADO.NET (données) : `ISessionRepository.UpdateStatut` | 0,5 | À définir | À faire |
| US-08 | Base MySQL : statut « Publiée » dans `session` | 0,5 | À définir | À faire |
| US-08 | Tests : publication, session non acceptée | 0,5 | À définir | À faire |
| US-09 | Pages (présentation) : catalogue public paginé et détail d'une session | 1,5 | À définir | À faire |
| US-09 | Service (métier) : `ISessionService.GetCatalogue` | 1 | À définir | À faire |
| US-09 | Data en ADO.NET (données) : `ISessionRepository.GetPubliees` | 1 | À définir | À faire |
| US-09 | Base MySQL : index sur le statut et les dates de `session` | 0,5 | À définir | À faire |
| US-09 | Tests : sessions publiées seulement, catalogue vide | 1 | À définir | À faire |
| | **Total** | **59** | | |

### Sprint Review

- **Démonstration prévue :** L'administrateur crée un formateur. Le responsable crée une formation et une salle, puis planifie une session : un conflit est refusé, puis la session est proposée. Le formateur accepte, le responsable publie et un visiteur la voit au catalogue.
- **À remplir le jour de la revue :**

| Élément | Résultat |
|---------|----------|
| US terminées et acceptées | |
| US non terminées, renvoyées au backlog | |
| Vélocité réelle, sur 33 points prévus | |
| Retours de l'enseignant | |

## 7. Sprint 2 : inscriptions et facturation

### Sprint Planning

- **Objectif :** Un stagiaire s'inscrit en ligne, reçoit sa facture et la règle.
- **Dates :** 18/01/2027 au 07/02/2027 (3 semaines)
- **Total de points :** 26
- **Charge :** 44 h sur 72 h

| Ordre | US | Titre | Priorité | Points | Heures | Dépendances |
|-------|----|-------|----------|--------|--------|-------------|
| 1 | US-10 | Déposer une demande d'inscription | P0 | 5 | 8 | US-02, US-09 |
| 2 | US-11 | Vérifier ou refuser une demande | P0 | 3 | 5 | US-10 |
| 3 | US-12 | Attribuer une place | P0 | 5 | 8 | US-11 |
| 4 | US-13 | Générer la facture | P0 | 5 | 8 | US-12 |
| 5 | US-14 | Enregistrer un paiement | P0 | 3 | 5 | US-13 |
| 6 | US-15 | Envoyer le reçu | P1 | 2 | 3 | US-14 |
| 7 | US-17 | Consulter ses documents | P1 | 3 | 5 | US-13 |

### Sprint Backlog

| US ou tâche | Travail | Heures | Responsable | État |
|-------------|---------|--------|-------------|------|
| T-03 | Créer le script SQL versionné, complété à chaque sprint avec les tables nécessaires | 2 | À définir | À faire |
| US-10 | Pages (présentation) : formulaire de demande avec envoi de fichiers, page « Mes demandes » | 2 | À définir | À faire |
| US-10 | Service (métier) : `IInscriptionService.DeposerDemande`, contrôle RG03 et contrôle des fichiers | 2,5 | À définir | À faire |
| US-10 | Data en ADO.NET (données) : `IDemandeRepository` : demande et pièces en transaction | 1,5 | À définir | À faire |
| US-10 | Base MySQL : tables `demande_inscription` et `piece_dossier` | 0,5 | À définir | À faire |
| US-10 | Tests : demande valide, doublon, fichier refusé | 1,5 | À définir | À faire |
| US-11 | Pages (présentation) : liste des demandes, détail du dossier, formulaire de refus, avis dans l'espace du stagiaire | 1,5 | À définir | À faire |
| US-11 | Service (métier) : `IInscriptionService.RefuserDemande`, `INotificationService` | 1 | À définir | À faire |
| US-11 | Data en ADO.NET (données) : `IDemandeRepository.UpdateStatut`, `INotificationRepository` | 1 | À définir | À faire |
| US-11 | Base MySQL : colonnes `motif_refus`, `date_decision` et auteur de `demande_inscription`, table `notification` | 0,5 | À définir | À faire |
| US-11 | Tests : refus motivé, refus sans motif, notification créée | 1 | À définir | À faire |
| US-12 | Pages (présentation) : bouton d'acceptation et affichage du résultat | 2 | À définir | À faire |
| US-12 | Service (métier) : `IInscriptionService.AttribuerPlace` et avis au stagiaire | 2,5 | À définir | À faire |
| US-12 | Data en ADO.NET (données) : `IInscriptionRepository` : comptage et insertion dans une transaction avec verrou | 1,5 | À définir | À faire |
| US-12 | Base MySQL : table `inscription` | 0,5 | À définir | À faire |
| US-12 | Tests : place libre, session complète, acceptations simultanées | 1,5 | À définir | À faire |
| US-13 | Pages (présentation) : lien de téléchargement de la facture | 2 | À définir | À faire |
| US-13 | Service (métier) : `IFactureService.Generer`, numérotation et PDF | 2,5 | À définir | À faire |
| US-13 | Data en ADO.NET (données) : `IFactureRepository.Insert` | 1,5 | À définir | À faire |
| US-13 | Base MySQL : table `facture`, unicité de l'inscription et du numéro | 0,5 | À définir | À faire |
| US-13 | Tests : facture créée, liste d'attente, doublon | 1,5 | À définir | À faire |
| US-14 | Pages (présentation) : liste des factures et formulaire de paiement | 1,5 | À définir | À faire |
| US-14 | Service (métier) : `IFactureService.EnregistrerPaiement` et calcul du reste à payer | 1 | À définir | À faire |
| US-14 | Data en ADO.NET (données) : `IPaiementRepository` en transaction | 1 | À définir | À faire |
| US-14 | Base MySQL : table `paiement` | 0,5 | À définir | À faire |
| US-14 | Tests : paiement partiel, solde, montant trop élevé | 1 | À définir | À faire |
| US-15 | Pages (présentation) : lien de téléchargement du reçu | 1 | À définir | À faire |
| US-15 | Service (métier) : génération du reçu dans `IFactureService` | 0,5 | À définir | À faire |
| US-15 | Data en ADO.NET (données) : `IRecuRepository` | 0,5 | À définir | À faire |
| US-15 | Base MySQL : table `recu` | 0,5 | À définir | À faire |
| US-15 | Tests : facture soldée, facture partiellement payée | 0,5 | À définir | À faire |
| US-17 | Pages (présentation) : page « Mes documents » et téléchargement | 1,5 | À définir | À faire |
| US-17 | Service (métier) : `IDocumentService` et contrôle du propriétaire | 1 | À définir | À faire |
| US-17 | Data en ADO.NET (données) : lecture des documents par stagiaire | 1 | À définir | À faire |
| US-17 | Base MySQL : aucune nouvelle table | 0,5 | À définir | À faire |
| US-17 | Tests : liste, document d'une autre personne, liste vide | 1 | À définir | À faire |
| | **Total** | **44** | | |

### Sprint Review

- **Démonstration prévue :** Un stagiaire dépose une demande. L'agent en refuse une avec un motif et en accepte une autre : la facture est créée. Deux paiements la soldent et le reçu apparaît. Une demande sur une session complète passe en attente.
- **À remplir le jour de la revue :**

| Élément | Résultat |
|---------|----------|
| US terminées et acceptées | |
| US non terminées, renvoyées au backlog | |
| Vélocité réelle, sur 26 points prévus | |
| Retours de l'enseignant | |

## 8. Sprint 3 : présences, évaluation et attestations

### Sprint Planning

- **Objectif :** Le parcours est complet jusqu'à l'attestation, et l'application est testée.
- **Dates :** 08/02/2027 au 28/02/2027 (3 semaines)
- **Total de points :** 29
- **Charge :** 60 h sur 72 h

| Ordre | US | Titre | Priorité | Points | Heures | Dépendances |
|-------|----|-------|----------|--------|--------|-------------|
| 1 | US-18 | Générer la feuille de présence | P0 | 3 | 5 | US-12 |
| 2 | US-19 | Saisir les présences | P0 | 5 | 8 | US-18 |
| 3 | US-23 | Saisir les résultats | P0 | 3 | 5 | US-12 |
| 4 | US-21 | Déposer un justificatif d'absence | P1 | 2 | 3 | US-19 |
| 5 | US-22 | Traiter une absence | P1 | 2 | 3 | US-19, US-21 |
| 6 | US-24 | Vérifier les conditions de délivrance | P0 | 3 | 5 | US-19, US-23 |
| 7 | US-25 | Valider une attestation | P0 | 2 | 3 | US-24 |
| 8 | US-26 | Générer l'attestation en PDF | P0 | 5 | 8 | US-17, US-25 |
| 9 | US-20 | Notifier une absence | P2 | 2 | 3 | US-19 |
| 10 | US-16 | Relancer les factures échues | P2 | 2 | 3 | US-13 |

### Sprint Backlog

| US ou tâche | Travail | Heures | Responsable | État |
|-------------|---------|--------|-------------|------|
| T-03 | Créer le script SQL versionné, complété à chaque sprint avec les tables nécessaires | 2 | À définir | À faire |
| T-06 | Planifier une sauvegarde quotidienne avec mysqldump et tester une restauration | 2 | À définir | À faire |
| T-07 | Mesurer l'affichage du catalogue avec 500 sessions (moins de 2 s) | 2 | À définir | À faire |
| T-08 | Automatiser les scénarios principaux des 5 processus métiers | 8 | À définir | À faire |
| US-18 | Pages (présentation) : liste des séances du formateur et feuille de présence | 1,5 | À définir | À faire |
| US-18 | Service (métier) : tâche planifiée et `IPresenceService.GenererFeuilles` | 1 | À définir | À faire |
| US-18 | Data en ADO.NET (données) : `IPresenceRepository.InsertFeuille` | 1 | À définir | À faire |
| US-18 | Base MySQL : table `presence`, unicité séance et inscription | 0,5 | À définir | À faire |
| US-18 | Tests : génération, second passage, session sans inscrit | 1 | À définir | À faire |
| US-19 | Pages (présentation) : feuille de présence avec saisie par ligne, utilisable sur tablette | 2 | À définir | À faire |
| US-19 | Service (métier) : `IPresenceService.Valider` et calcul du taux | 2,5 | À définir | À faire |
| US-19 | Data en ADO.NET (données) : `IPresenceRepository.UpdateStatuts` en transaction | 1,5 | À définir | À faire |
| US-19 | Base MySQL : statuts de `presence` | 0,5 | À définir | À faire |
| US-19 | Tests : validation, ligne manquante, calcul du taux, formateur non affecté | 1,5 | À définir | À faire |
| US-23 | Pages (présentation) : tableau de saisie des résultats | 1,5 | À définir | À faire |
| US-23 | Service (métier) : `IEvaluationService.Enregistrer` et contrôles | 1 | À définir | À faire |
| US-23 | Data en ADO.NET (données) : `IEvaluationRepository` | 1 | À définir | À faire |
| US-23 | Base MySQL : table `evaluation` | 0,5 | À définir | À faire |
| US-23 | Tests : note valide, note hors limites, formateur non affecté | 1 | À définir | À faire |
| US-21 | Pages (présentation) : page « Mes absences » et envoi de fichier | 1 | À définir | À faire |
| US-21 | Service (métier) : `IPresenceService.DeposerJustificatif` et contrôle du fichier | 0,5 | À définir | À faire |
| US-21 | Data en ADO.NET (données) : `IJustificatifRepository.Insert` | 0,5 | À définir | À faire |
| US-21 | Base MySQL : table `justificatif` | 0,5 | À définir | À faire |
| US-21 | Tests : dépôt valide, fichier refusé | 0,5 | À définir | À faire |
| US-22 | Pages (présentation) : liste des absences à traiter et consultation du justificatif | 1 | À définir | À faire |
| US-22 | Service (métier) : `IPresenceService.TraiterAbsence` | 0,5 | À définir | À faire |
| US-22 | Data en ADO.NET (données) : `IPresenceRepository.UpdateStatut` | 0,5 | À définir | À faire |
| US-22 | Base MySQL : statuts de `presence` | 0,5 | À définir | À faire |
| US-22 | Tests : absence justifiée, absence sans justificatif | 0,5 | À définir | À faire |
| US-24 | Pages (présentation) : liste des attestations à valider | 1,5 | À définir | À faire |
| US-24 | Service (métier) : `IAttestationService.VerifierConditions`, seuils dans la configuration | 1 | À définir | À faire |
| US-24 | Data en ADO.NET (données) : lecture du taux et de la note | 1 | À définir | À faire |
| US-24 | Base MySQL : aucune nouvelle table | 0,5 | À définir | À faire |
| US-24 | Tests : valeurs aux seuils exacts, sous les seuils, feuille manquante | 1 | À définir | À faire |
| US-25 | Pages (présentation) : bouton de validation avec confirmation | 1 | À définir | À faire |
| US-25 | Service (métier) : `IAttestationService.Valider` | 0,5 | À définir | À faire |
| US-25 | Data en ADO.NET (données) : `IAttestationRepository.Insert` | 0,5 | À définir | À faire |
| US-25 | Base MySQL : table `attestation` | 0,5 | À définir | À faire |
| US-25 | Tests : validation, conditions non remplies | 0,5 | À définir | À faire |
| US-26 | Pages (présentation) : téléchargement depuis « Mes documents » | 2 | À définir | À faire |
| US-26 | Service (métier) : `IAttestationService.Generer`, numérotation et PDF | 2,5 | À définir | À faire |
| US-26 | Data en ADO.NET (données) : `IAttestationRepository` : lecture et mise à jour | 1,5 | À définir | À faire |
| US-26 | Base MySQL : unicité du numéro dans `attestation` | 0,5 | À définir | À faire |
| US-26 | Tests : génération, second appel, erreur PDF | 1,5 | À définir | À faire |
| US-20 | Pages (présentation) : affichage de l'avis dans l'espace du stagiaire | 1 | À définir | À faire |
| US-20 | Service (métier) : appel de `INotificationService` après la validation | 0,5 | À définir | À faire |
| US-20 | Data en ADO.NET (données) : `INotificationRepository.Insert` | 0,5 | À définir | À faire |
| US-20 | Base MySQL : table `notification` existante | 0,5 | À définir | À faire |
| US-20 | Tests : absent notifié, présent non notifié | 0,5 | À définir | À faire |
| US-16 | Pages (présentation) : affichage de la relance dans l'espace du stagiaire | 1 | À définir | À faire |
| US-16 | Service (métier) : tâche planifiée et `IFactureService.RelancerEchues` | 0,5 | À définir | À faire |
| US-16 | Data en ADO.NET (données) : `IFactureRepository.GetEchues` | 0,5 | À définir | À faire |
| US-16 | Base MySQL : date de relance dans `facture` | 0,5 | À définir | À faire |
| US-16 | Tests : facture échue, soldée, déjà relancée | 0,5 | À définir | À faire |
| | **Total** | **60** | | |

### Sprint Review

- **Démonstration prévue :** Le formateur fait l'appel et saisit les résultats. Une absence est justifiée. Le responsable valide une attestation et le stagiaire télécharge le PDF. Un stagiaire sous les seuils reçoit un avis de non-délivrance. Les tests Selenium passent.
- **À remplir le jour de la revue :**

| Élément | Résultat |
|---------|----------|
| US terminées et acceptées | |
| US non terminées, renvoyées au backlog | |
| Vélocité réelle, sur 29 points prévus | |
| Retours de l'enseignant | |

