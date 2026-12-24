# Cas d'utilisation : centre de formation

> **Statut : proposition à faire valider par l'enseignant.** Les codes EF, ENF et RG renvoient aux [exigences](exigences.md).

## 1. Acteurs

| Acteur | Type | Rôle |
|--------|------|------|
| Utilisateur | abstrait | Toute personne disposant d'un compte. Les cinq acteurs suivants en héritent. |
| Stagiaire | principal | Consulte le catalogue, s'inscrit, justifie ses absences, récupère ses documents. |
| Agent administratif | principal | Traite les demandes, les paiements et les absences. |
| Responsable pédagogique | principal | Gère les formations, les salles et les sessions, valide les attestations. |
| Formateur | principal | Répond aux propositions, saisit les présences et les résultats. |
| Administrateur | principal | Gère les comptes. |
| Horloge | secondaire | Déclenche les traitements automatiques à une date donnée. |

## 2. Liste des cas d'utilisation

Il y a 28 cas d'utilisation : 20 de priorité haute, 6 moyenne et 2 basse. La priorité dépend de la valeur métier.

| Code | Cas d'utilisation | Acteur | Complexité | Priorité | Valeur métier | Exigences |
|------|-------------------|--------|------------|----------|---------------|-----------|
| UC01 | S'authentifier | Utilisateur | Simple | Haute | Condition de tous les autres cas | EF01, ENF01, ENF02, ENF04 |
| UC02 | Créer son compte stagiaire | Stagiaire | Simple | Haute | Sans compte, aucune inscription en ligne | EF02, ENF04 |
| UC03 | Gérer les comptes utilisateurs | Administrateur | Moyen | Haute | Donne leurs accès aux employés et aux formateurs | EF03, ENF02 |
| UC04 | Gérer les formations | Responsable pédagogique | Simple | Haute | Base du catalogue | EF04 |
| UC05 | Gérer les salles | Responsable pédagogique | Simple | Moyenne | Des salles initiales peuvent suffire au début | EF05 |
| UC06 | Planifier une session | Responsable pédagogique | Complexe | Haute | Crée l'offre que le centre vend | EF06 |
| UC07 | Vérifier les disponibilités | *(inclus dans UC06)* | Moyen | Haute | Évite les doubles réservations | EF07, RG01 |
| UC08 | Répondre à une proposition de session | Formateur | Simple | Moyenne | L'accord peut d'abord se faire par téléphone | EF08 |
| UC09 | Valider et publier une session | Responsable pédagogique | Simple | Haute | Ouvre les inscriptions | EF09, RG02 |
| UC10 | Consulter le catalogue | Stagiaire | Simple | Haute | Point d'entrée des stagiaires | EF10, ENF10 |
| UC11 | Déposer une demande d'inscription | Stagiaire (étend UC10) | Moyen | Haute | Remplace le dossier papier | EF11, RG03 |
| UC12 | Vérifier une demande d'inscription | Agent administratif | Moyen | Haute | Garantit des dossiers conformes | EF12, ENF07 |
| UC13 | Refuser la demande | *(étend UC12)* | Simple | Haute | Informe le stagiaire du motif | EF12, RG05 |
| UC14 | Attribuer une place | *(étend UC12)* | Moyen | Haute | Évite de dépasser la capacité | EF13, RG04 |
| UC15 | Générer la facture | *(étend UC14)* | Moyen | Haute | Permet au centre d'être payé | EF14, RG06, ENF13 |
| UC16 | Enregistrer un paiement | Agent administratif | Moyen | Haute | Suit les sommes dues | EF15, RG08, RG09, ENF07, ENF08 |
| UC17 | Envoyer le reçu | *(étend UC16)* | Simple | Moyenne | Preuve de paiement pour le stagiaire | EF17, ENF13 |
| UC18 | Relancer les factures échues | Horloge | Simple | Basse | L'agent peut relancer lui-même | EF16, RG07 |
| UC19 | Consulter ses documents | Stagiaire | Simple | Moyenne | Factures, reçus et attestations au même endroit | EF14, EF17, EF26, ENF03 |
| UC20 | Générer la feuille de présence | Horloge | Simple | Haute | Nécessaire pour faire l'appel | EF18 |
| UC21 | Saisir les présences | Formateur | Moyen | Haute | Conditionne l'attestation | EF19, RG10, ENF03 |
| UC22 | Notifier une absence | *(étend UC21)* | Simple | Basse | Confort, sans blocage du processus | EF20 |
| UC23 | Déposer un justificatif d'absence | Stagiaire | Simple | Moyenne | Évite les échanges de papiers | EF21 |
| UC24 | Traiter une absence | Agent administratif | Simple | Moyenne | Fiabilise le suivi des absences | EF22, RG11 |
| UC25 | Saisir les résultats | Formateur | Moyen | Haute | Conditionne l'attestation | EF23 |
| UC26 | Vérifier les conditions de délivrance | *(inclus dans UC25)* | Moyen | Haute | Applique les mêmes règles à tous | EF24, RG12 |
| UC27 | Valider une attestation | Responsable pédagogique | Simple | Haute | Engage la responsabilité du centre | EF25, ENF07, ENF08 |
| UC28 | Générer l'attestation | *(inclus dans UC27)* | Moyen | Haute | Résultat attendu par le stagiaire | EF26, RG13, ENF13 |

## 3. Diagrammes de cas d'utilisation

« include » : le cas est toujours exécuté. « extend » : il l'est seulement si la condition est remplie. Sauf UC02 et UC10, tous les cas déclenchés par une personne demandent d'être connecté (UC01).

### Comptes et accès

```mermaid
flowchart LR
    A0["👤 Utilisateur"]
    A1["👤 Stagiaire"]
    A2["👤 Administrateur"]
    subgraph SYS["Comptes et accès"]
        UC01(["UC01 S'authentifier"])
        UC02(["UC02 Créer son compte stagiaire"])
        UC03(["UC03 Gérer les comptes utilisateurs"])
    end
    A0 --- UC01
    A1 --- UC02
    A2 --- UC03
    H0["👤 Agent administratif"] --> A0
    H1["👤 Responsable pédagogique"] --> A0
    H2["👤 Formateur"] --> A0
    A1 --> A0
    A2 --> A0
```

### Formations et sessions

```mermaid
flowchart LR
    A0["👤 Responsable pédagogique"]
    A1["👤 Formateur"]
    subgraph SYS["Formations et sessions"]
        UC04(["UC04 Gérer les formations"])
        UC05(["UC05 Gérer les salles"])
        UC06(["UC06 Planifier une session"])
        UC07(["UC07 Vérifier les disponibilités"])
        UC08(["UC08 Répondre à une proposition de session"])
        UC09(["UC09 Valider et publier une session"])
    end
    A0 --- UC04
    A0 --- UC05
    A0 --- UC06
    UC06 -. "«include»" .-> UC07
    A1 --- UC08
    A0 --- UC09
```

### Inscriptions

```mermaid
flowchart LR
    A0["👤 Stagiaire"]
    A1["👤 Agent administratif"]
    subgraph SYS["Inscriptions"]
        UC10(["UC10 Consulter le catalogue"])
        UC11(["UC11 Déposer une demande d'inscription"])
        UC12(["UC12 Vérifier une demande d'inscription"])
        UC13(["UC13 Refuser la demande"])
        UC14(["UC14 Attribuer une place"])
    end
    A0 --- UC10
    A0 --- UC11
    UC11 -. "«extend» [session choisie]" .-> UC10
    A1 --- UC12
    UC13 -. "«extend» [dossier non valide]" .-> UC12
    UC14 -. "«extend» [dossier valide]" .-> UC12
```

### Facturation

```mermaid
flowchart LR
    A0["👤 Agent administratif"]
    A1["⏱ Horloge"]
    A2["👤 Stagiaire"]
    subgraph SYS["Facturation"]
        UC15(["UC15 Générer la facture"])
        UC16(["UC16 Enregistrer un paiement"])
        UC17(["UC17 Envoyer le reçu"])
        UC18(["UC18 Relancer les factures échues"])
        UC19(["UC19 Consulter ses documents"])
        UC14(["UC14 Attribuer une place"])
    end
    UC15 -. "«extend» [place libre]" .-> UC14
    A0 --- UC16
    UC17 -. "«extend» [facture soldée]" .-> UC16
    A1 --- UC18
    A2 --- UC19
```

### Présences

```mermaid
flowchart LR
    A0["⏱ Horloge"]
    A1["👤 Formateur"]
    A2["👤 Stagiaire"]
    A3["👤 Agent administratif"]
    subgraph SYS["Présences"]
        UC20(["UC20 Générer la feuille de présence"])
        UC21(["UC21 Saisir les présences"])
        UC22(["UC22 Notifier une absence"])
        UC23(["UC23 Déposer un justificatif d'absence"])
        UC24(["UC24 Traiter une absence"])
    end
    A0 --- UC20
    A1 --- UC21
    UC22 -. "«extend» [absence constatée]" .-> UC21
    A2 --- UC23
    A3 --- UC24
```

### Évaluation et attestation

```mermaid
flowchart LR
    A0["👤 Formateur"]
    A1["👤 Responsable pédagogique"]
    subgraph SYS["Évaluation et attestation"]
        UC25(["UC25 Saisir les résultats"])
        UC26(["UC26 Vérifier les conditions de délivrance"])
        UC27(["UC27 Valider une attestation"])
        UC28(["UC28 Générer l'attestation"])
    end
    A0 --- UC25
    UC25 -. "«include»" .-> UC26
    A1 --- UC27
    UC27 -. "«include»" .-> UC28
```

Dans le premier diagramme, les flèches pleines entre acteurs indiquent l'héritage.

## 4. Fiches détaillées

Une fiche pour le cas central de chaque processus.

### UC06 Planifier une session

- **Acteur :** Responsable pédagogique
- **Objectif :** Créer une session avec une salle et un formateur libres.
- **Précondition :** Au moins une formation, une salle et un formateur existent.
- **Scénario nominal :**
  1. Le responsable choisit une formation.
  2. Il saisit les dates, la salle, le formateur, le tarif et le nombre de places.
  3. Le système vérifie les disponibilités (UC07).
  4. Le système enregistre la session au statut *Proposée* et la transmet au formateur (UC08).
- **Scénarios alternatifs :**
  - 3a. Salle ou formateur occupé : le système indique le conflit et revient à l'étape 2 (RG01).
  - 2a. Date de fin avant la date de début, ou nombre de places nul : l'enregistrement est refusé.
- **Critère d'acceptation :** **Étant donné** une salle déjà réservée aux mêmes dates, **quand** le responsable enregistre la session, **alors** l'enregistrement est refusé et le conflit est affiché.

### UC12 Vérifier une demande d'inscription

- **Acteur :** Agent administratif
- **Objectif :** Accepter ou refuser une demande d'inscription.
- **Précondition :** Une demande est au statut *Déposée*.
- **Scénario nominal :**
  1. L'agent ouvre une demande.
  2. Le système affiche le dossier et les prérequis de la formation.
  3. L'agent déclare le dossier valide.
  4. Le système attribue une place (UC14) et génère la facture (UC15).
- **Scénarios alternatifs :**
  - 3a. Dossier non valide : l'agent saisit un motif et la demande passe à *Refusée* (UC13, RG05).
  - 4a. Plus de place : la demande passe à *En attente* et aucune facture n'est créée (RG04).
- **Critère d'acceptation :** **Étant donné** un dossier valide et une place libre, **quand** l'agent valide la demande, **alors** l'inscription est confirmée et la facture est créée.

### UC16 Enregistrer un paiement

- **Acteur :** Agent administratif
- **Objectif :** Enregistrer un paiement et mettre à jour le reste à payer.
- **Précondition :** Une facture non soldée existe.
- **Scénario nominal :**
  1. L'agent recherche la facture.
  2. Il saisit le montant, la date et le mode de paiement.
  3. Le système enregistre le paiement et recalcule le reste à payer.
  4. Si le reste est nul, la facture passe à *Soldée* et le reçu est généré (UC17).
- **Scénarios alternatifs :**
  - 2a. Montant nul, négatif ou supérieur au reste à payer : le paiement est refusé (RG08).
- **Critère d'acceptation :** **Étant donné** une facture de 300 dont 100 sont payés, **quand** l'agent saisit un paiement de 200, **alors** la facture passe à « Soldée » et le reçu est disponible.

### UC21 Saisir les présences

- **Acteur :** Formateur
- **Objectif :** Enregistrer les présences d'une séance.
- **Précondition :** La feuille de la séance existe et le formateur est affecté à la session.
- **Scénario nominal :**
  1. Le formateur ouvre la feuille de la séance.
  2. Il marque chaque stagiaire présent ou absent.
  3. Il valide la feuille.
  4. Le système recalcule les taux d'assiduité et notifie les absents (UC22).
- **Scénarios alternatifs :**
  - 1a. Le formateur n'est pas affecté à la session : l'accès est refusé (RG10).
  - 3a. Un stagiaire n'est ni présent ni absent : la validation est refusée.
- **Critère d'acceptation :** **Étant donné** une feuille entièrement remplie, **quand** le formateur la valide, **alors** les présences sont enregistrées et les taux recalculés.

### UC27 Valider une attestation

- **Acteur :** Responsable pédagogique
- **Objectif :** Délivrer une attestation à un stagiaire qui remplit les conditions.
- **Précondition :** Les résultats sont saisis et les conditions sont vérifiées (UC26).
- **Scénario nominal :**
  1. Le responsable ouvre la liste des attestations à valider.
  2. Le système affiche l'assiduité et la note.
  3. Le responsable valide.
  4. Le système génère le PDF numéroté (UC28), visible par le stagiaire (UC19).
- **Scénarios alternatifs :**
  - 1a. Un stagiaire sous les seuils n'apparaît pas dans la liste (RG12).
  - 3a. Une attestation existe déjà : aucune autre n'est générée (RG13).
- **Critère d'acceptation :** **Étant donné** un stagiaire avec 85 % d'assiduité et 12 sur 20, **quand** le responsable valide l'attestation, **alors** un PDF avec un numéro unique est disponible.

## 5. Matrice de traçabilité : exigence vers cas d'utilisation

| Exigence | Intitulé | Cas d'utilisation |
|----------|----------|-------------------|
| EF01 | S'authentifier | UC01 |
| EF02 | Créer son compte stagiaire | UC02 |
| EF03 | Gérer les comptes et les rôles | UC03 |
| EF04 | Gérer les formations | UC04 |
| EF05 | Gérer les salles | UC05 |
| EF06 | Définir une session | UC06 |
| EF07 | Vérifier les disponibilités | UC07 |
| EF08 | Répondre à une proposition de session | UC08 |
| EF09 | Valider et publier une session | UC09 |
| EF10 | Consulter le catalogue | UC10 |
| EF11 | Déposer une demande d'inscription | UC11 |
| EF12 | Vérifier une demande | UC12, UC13 |
| EF13 | Attribuer une place | UC14 |
| EF14 | Générer et envoyer la facture | UC15, UC19 |
| EF15 | Enregistrer un paiement | UC16 |
| EF16 | Relancer une facture échue | UC18 |
| EF17 | Envoyer le reçu | UC17, UC19 |
| EF18 | Générer la feuille de présence | UC20 |
| EF19 | Saisir les présences | UC21 |
| EF20 | Notifier une absence | UC22 |
| EF21 | Déposer un justificatif | UC23 |
| EF22 | Traiter une absence | UC24 |
| EF23 | Saisir les résultats | UC25 |
| EF24 | Vérifier les conditions de délivrance | UC26 |
| EF25 | Valider une attestation | UC27 |
| EF26 | Générer et envoyer l'attestation | UC19, UC28 |
| RG01 | Un formateur ou une salle ne peut pas être affecté à deux sessions en même temps. | UC07 |
| RG02 | Une session a des dates, une salle, un formateur proposé, un tarif et un nombre de places maximum. | UC09 |
| RG03 | Une personne ne peut pas être inscrite deux fois à la même session. | UC11 |
| RG04 | Le nombre d'inscrits ne dépasse jamais le nombre de places. | UC14 |
| RG05 | Un refus est toujours motivé. | UC13 |
| RG06 | Une facture correspond à une seule inscription. | UC15 |
| RG07 | À l'échéance, une facture non soldée déclenche une relance, même si aucun paiement n'a été reçu. | UC18 |
| RG08 | Le paiement peut se faire en plusieurs fois, sans dépasser le montant dû. | UC16 |
| RG09 | L'agent enregistre les paiements reçus : pas de paiement en ligne. | UC16 |
| RG10 | Seul le formateur affecté à la session saisit les présences. | UC21 |
| RG11 | Sans justificatif, l'agent classe l'absence comme non justifiée. | UC24 |
| RG12 | Une attestation exige au moins 80 % d'assiduité et une note d'au moins 10 sur 20. | UC26 |
| RG13 | Une attestation porte un numéro unique et n'est générée qu'une fois. | UC28 |

**Résultat : les 26 EF et les 13 RG sont couvertes.** Les exigences ENF05, ENF06, ENF09, ENF11, ENF12 concernent toute l'application et seront vérifiées dans la Definition of Done ou par des tâches techniques.

## 6. Points à faire valider par l'enseignant

1. Le stagiaire crée-t-il lui-même son compte ? Proposition : oui.
2. Les documents et avis visibles dans l'espace du stagiaire suffisent-ils, sans e-mail ? Proposition : oui.
3. Le nombre de cas d'utilisation (28) convient-il pour 2 ou 3 sprints ?
