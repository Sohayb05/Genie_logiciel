# Analyse des processus métiers : centre de formation

> **Statut : hypothèses à faire valider par l'enseignant.** La consigne ne décrit pas le centre. Les processus, les acteurs, les règles et les seuils ci-dessous sont une proposition.

## 1. Contexte proposé

Un centre de formation organise des sessions pour des stagiaires, animées par des formateurs. L'application doit suivre une session du début à la fin : planification, inscriptions, paiements, présences et attestations.

## 2. Acteurs

| Acteur | Rôle dans les processus |
|--------|-------------------------|
| Stagiaire | Demande une inscription, paie, justifie ses absences, reçoit son attestation. Externe au centre. |
| Agent administratif | Vérifie les dossiers, enregistre les paiements, traite les absences. |
| Responsable pédagogique | Gère les formations, planifie les sessions, valide les attestations. |
| Formateur | Accepte les sessions, saisit les présences et les résultats. |
| Application | Exécute les activités automatiques. Ce n'est pas une personne. |

Un administrateur gérera aussi les comptes. Il n'apparaît pas ici, car ce n'est pas un processus métier du centre.

## 3. Enchaînement des processus

```mermaid
flowchart LR
    P1["P1 Planifier une session"] --> P2["P2 Inscrire un stagiaire"]
    P2 --> P3["P3 Facturer et encaisser"]
    P2 --> P4["P4 Suivre les présences"]
    P4 --> P5["P5 Évaluer et délivrer l'attestation"]
```

## 4. Lire les diagrammes

Les fichiers `.bpmn` sont au format BPMN 2.0, modifiables sur [bpmn.io](https://demo.bpmn.io).

| Symbole | Type d'activité | Automatisable ? | Nombre |
|---------|-----------------|-----------------|--------|
| Engrenages | Automatique : l'application la fait seule | Oui | 19 |
| Personne | Assistée : une personne la fait dans l'application | Oui, en partie | 10 |
| Main | Manuelle : faite hors de l'application | Non | 3 |

Sur 32 activités, 29 sont donc prises en charge par l'application.

## 5. P1 : Planifier une session de formation

- **But :** Proposer au catalogue une session avec un formateur et une salle disponibles.
- **Début :** Un besoin de formation est identifié.
- **Fin :** La session est publiée et ouverte aux inscriptions.

![Diagramme BPMN du processus P1](bpmn/01-planifier-session.svg)

[Fichier BPMN](bpmn/01-planifier-session.bpmn)

| Activité | Réalisée par | Type | Data objects lus | Data objects créés ou modifiés |
|----------|--------------|------|------------------|--------------------------------|
| Analyser le besoin | Responsable pédagogique | Manuelle | - | - |
| Créer ou choisir la formation | Responsable pédagogique | Assistée | - | Formation |
| Définir la session | Responsable pédagogique | Assistée | Formation | Session |
| Vérifier les disponibilités | Application | Automatique | Planning | - |
| Répondre à la proposition | Formateur | Assistée | Session | - |
| Valider la session | Responsable pédagogique | Assistée | - | Session |
| Publier la session au catalogue | Application | Automatique | Session | Planning |

Règles proposées :

- Un formateur ou une salle ne peut pas être affecté à deux sessions en même temps.
- Une session a des dates, une salle, un formateur proposé, un tarif et un nombre de places maximum.

## 6. P2 : Inscrire un stagiaire

- **But :** Traiter une demande d'inscription jusqu'à sa confirmation, son refus ou sa mise en attente.
- **Début :** Une personne dépose une demande pour une session publiée.
- **Fin :** Le stagiaire est inscrit, en liste d'attente ou refusé.

![Diagramme BPMN du processus P2](bpmn/02-inscrire-stagiaire.svg)

[Fichier BPMN](bpmn/02-inscrire-stagiaire.bpmn)

| Activité | Réalisée par | Type | Data objects lus | Data objects créés ou modifiés |
|----------|--------------|------|------------------|--------------------------------|
| Enregistrer la demande | Application | Automatique | - | Demande d'inscription |
| Vérifier le dossier et les prérequis | Agent administratif | Assistée | Demande d'inscription | - |
| Notifier le refus | Application | Automatique | - | Demande d'inscription |
| Vérifier les places restantes | Application | Automatique | Session | - |
| Mettre en liste d'attente | Application | Automatique | - | Demande d'inscription |
| Confirmer l'inscription | Application | Automatique | - | Inscription |

Règles proposées :

- Une personne ne peut pas être inscrite deux fois à la même session.
- Le nombre d'inscrits ne dépasse jamais le nombre de places.
- Un refus est toujours motivé.

## 7. P3 : Facturer et encaisser

- **But :** Facturer chaque inscription et suivre les paiements jusqu'au solde.
- **Début :** Une inscription est confirmée.
- **Fin :** La facture est soldée et le reçu est envoyé.

![Diagramme BPMN du processus P3](bpmn/03-facturer-encaisser.svg)

[Fichier BPMN](bpmn/03-facturer-encaisser.bpmn)

| Activité | Réalisée par | Type | Data objects lus | Data objects créés ou modifiés |
|----------|--------------|------|------------------|--------------------------------|
| Générer la facture | Application | Automatique | Inscription | Facture |
| Envoyer la facture | Application | Automatique | Facture | - |
| Enregistrer le paiement à l'échéance | Agent administratif | Assistée | Facture | Paiement |
| Calculer le reste à payer | Application | Automatique | Paiement | Facture |
| Envoyer une relance | Application | Automatique | - | - |
| Envoyer le reçu | Application | Automatique | Paiement | Reçu |

Règles proposées :

- Une facture correspond à une seule inscription.
- À l'échéance, une facture non soldée déclenche une relance, même si aucun paiement n'a été reçu.
- Le paiement peut se faire en plusieurs fois, sans dépasser le montant dû.
- L'agent enregistre les paiements reçus : pas de paiement en ligne.

## 8. P4 : Suivre les présences

- **But :** Enregistrer la présence de chaque stagiaire à chaque séance et traiter les absences.
- **Début :** Le jour d'une séance arrive.
- **Fin :** Les présences sont enregistrées et les absences traitées.

![Diagramme BPMN du processus P4](bpmn/04-suivre-presences.svg)

[Fichier BPMN](bpmn/04-suivre-presences.bpmn)

| Activité | Réalisée par | Type | Data objects lus | Data objects créés ou modifiés |
|----------|--------------|------|------------------|--------------------------------|
| Générer la feuille de présence | Application | Automatique | Inscription | Feuille de présence |
| Animer la séance et faire l'appel | Formateur | Manuelle | - | - |
| Saisir et valider les présences | Formateur | Assistée | - | Feuille de présence |
| Calculer le taux d'assiduité | Application | Automatique | Feuille de présence | - |
| Notifier l'absence | Application | Automatique | - | - |
| Traiter le justificatif d'absence | Agent administratif | Assistée | Justificatif | Feuille de présence |

Règles proposées :

- Seul le formateur affecté à la session saisit les présences.
- Sans justificatif, l'agent classe l'absence comme non justifiée.

## 9. P5 : Évaluer et délivrer l'attestation

- **But :** Évaluer les stagiaires et délivrer une attestation à ceux qui remplissent les conditions.
- **Début :** La session est terminée.
- **Fin :** L'attestation est envoyée, ou la non-délivrance est notifiée.

![Diagramme BPMN du processus P5](bpmn/05-evaluer-certifier.svg)

[Fichier BPMN](bpmn/05-evaluer-certifier.bpmn)

| Activité | Réalisée par | Type | Data objects lus | Data objects créés ou modifiés |
|----------|--------------|------|------------------|--------------------------------|
| Évaluer les stagiaires | Formateur | Manuelle | - | - |
| Saisir les résultats | Formateur | Assistée | - | Évaluation |
| Vérifier l'assiduité et le résultat | Application | Automatique | Feuille de présence, Évaluation | - |
| Notifier la non-délivrance | Application | Automatique | - | - |
| Valider l'attestation | Responsable pédagogique | Assistée | Évaluation | - |
| Générer l'attestation en PDF | Application | Automatique | - | Attestation |
| Envoyer l'attestation | Application | Automatique | Attestation | - |

Règles proposées :

- Une attestation exige au moins 80 % d'assiduité et une note d'au moins 10 sur 20.
- Une attestation porte un numéro unique et n'est générée qu'une fois.

## 10. Catalogue des data objects

| Data object | Informations principales | Processus |
|-------------|--------------------------|-----------|
| Formation | titre, description, durée, prérequis, tarif | P1 |
| Session | formation, dates, salle, formateur, places, tarif, statut | P1, P2 |
| Planning | créneaux occupés des salles et des formateurs | P1 |
| Demande d'inscription | stagiaire, session, date, pièces du dossier, statut, motif de refus | P2 |
| Inscription | stagiaire, session, date de confirmation | P2, P3, P4 |
| Facture | numéro, inscription, montant, échéance, reste à payer, statut | P3 |
| Paiement | facture, date, montant, mode | P3 |
| Reçu | numéro, paiement, date | P3 |
| Feuille de présence | séance, stagiaires, présent ou absent, absence justifiée ou non | P4, P5 |
| Justificatif | stagiaire, séance, document, décision | P4 |
| Évaluation | stagiaire, session, note, appréciation | P5 |
| Attestation | numéro, stagiaire, formation, date de délivrance | P5 |

## 11. Points à faire valider par l'enseignant

1. Les cinq processus correspondent-ils au périmètre attendu ?
2. Le stagiaire s'inscrit-il lui-même en ligne, ou l'agent saisit-il sa demande ? Proposition : en ligne.
3. Les paiements sont-ils seulement enregistrés par l'agent ? Proposition : oui, sans paiement en ligne.
4. Les seuils de 80 % d'assiduité et de 10 sur 20 conviennent-ils pour l'attestation ?
5. L'annulation d'une inscription ou d'une session et la promotion depuis la liste d'attente ne sont pas modélisées. Faut-il les ajouter ?
