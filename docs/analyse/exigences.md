# Exigences : centre de formation

> **Statut : proposition à faire valider par l'enseignant**, comme les [processus métiers](processus-metiers.md) dont elle découle.

Il y a 26 exigences fonctionnelles (EF), 13 exigences non fonctionnelles (ENF) et 13 règles de gestion (RG). Une exigence « déduite » ne correspond pas à une activité BPMN, mais les processus en ont besoin pour fonctionner.

## 1. Exigences fonctionnelles

| Code | Exigence | Détail | Origine |
|------|----------|--------|---------|
| **EF01** | S'authentifier | Chaque utilisateur se connecte avec un compte personnel. | Sécurité des données (déduite) |
| **EF02** | Créer son compte stagiaire | Une personne crée son compte pour demander une inscription en ligne. | P2, demande faite en ligne (déduite) |
| **EF03** | Gérer les comptes et les rôles | L'administrateur crée, modifie et désactive les comptes, et attribue les rôles. | Rôles des acteurs (déduite) |
| **EF04** | Gérer les formations | Créer et modifier une formation : titre, description, durée, prérequis, tarif. | P1 |
| **EF05** | Gérer les salles | Créer et modifier les salles et leur capacité, nécessaires au planning. | P1, data object Planning (déduite) |
| **EF06** | Définir une session | Choisir une formation, des dates, une salle, un formateur, un tarif et un nombre de places. | P1 |
| **EF07** | Vérifier les disponibilités | Contrôler que la salle et le formateur sont libres aux dates choisies. | P1 |
| **EF08** | Répondre à une proposition de session | Le formateur accepte ou refuse la session proposée. | P1 |
| **EF09** | Valider et publier une session | Le responsable valide la session acceptée, qui apparaît au catalogue. | P1 |
| **EF10** | Consulter le catalogue | Afficher les sessions publiées, avec leurs dates, tarif et places restantes. | P1 et P2, sessions publiées (déduite) |
| **EF11** | Déposer une demande d'inscription | Le stagiaire choisit une session et joint les pièces de son dossier. | P2 |
| **EF12** | Vérifier une demande | L'agent contrôle le dossier et les prérequis. Un refus est motivé et notifié. | P2 |
| **EF13** | Attribuer une place | Confirmer l'inscription s'il reste une place, sinon mettre la demande en liste d'attente. | P2 |
| **EF14** | Générer et envoyer la facture | Créer la facture dès l'inscription confirmée et la mettre à disposition du stagiaire. | P3 |
| **EF15** | Enregistrer un paiement | L'agent saisit un paiement total ou partiel, et le reste à payer est recalculé. | P3 |
| **EF16** | Relancer une facture échue | Notifier le stagiaire quand une facture n'est pas soldée à l'échéance. | P3 |
| **EF17** | Envoyer le reçu | Générer le reçu quand la facture est soldée. | P3 |
| **EF18** | Générer la feuille de présence | Créer la feuille de chaque séance à partir des inscriptions confirmées. | P4 |
| **EF19** | Saisir les présences | Le formateur marque les présents et les absents, et le taux d'assiduité est recalculé. | P4 |
| **EF20** | Notifier une absence | Prévenir le stagiaire absent. | P4 |
| **EF21** | Déposer un justificatif | Le stagiaire joint un document pour une absence. | P4, message « Justificatif » (déduite) |
| **EF22** | Traiter une absence | L'agent classe l'absence comme justifiée ou non justifiée. | P4 |
| **EF23** | Saisir les résultats | Le formateur saisit la note et l'appréciation de chaque stagiaire. | P5 |
| **EF24** | Vérifier les conditions de délivrance | Contrôler l'assiduité et la note. La non-délivrance est notifiée. | P5 |
| **EF25** | Valider une attestation | Le responsable valide l'attestation d'un stagiaire qui remplit les conditions. | P5 |
| **EF26** | Générer et envoyer l'attestation | Créer un PDF numéroté et le mettre à disposition du stagiaire. | P5 |

Dans ce document, « envoyer » et « notifier » veulent dire : rendre visible dans l'espace personnel du stagiaire. L'envoi par e-mail n'est pas prévu.

## 2. Exigences non fonctionnelles

| Code | Catégorie | Exigence | Détail |
|------|-----------|----------|--------|
| **ENF01** | Sécurité | Authentification obligatoire | Toutes les pages l'exigent, sauf la connexion, la création de compte et le catalogue. |
| **ENF02** | Sécurité | Contrôle d'accès par rôle | Cinq rôles : stagiaire, agent administratif, responsable pédagogique, formateur, administrateur. |
| **ENF03** | Sécurité | Confidentialité | Un stagiaire ne voit que ses propres données. Un formateur ne voit que ses sessions. |
| **ENF04** | Sécurité | Mots de passe protégés | Au moins 8 caractères, stockés hachés et salés, jamais en clair. |
| **ENF05** | Sécurité | Protection contre l'injection SQL | Toutes les requêtes sont paramétrées. |
| **ENF06** | Sécurité | Communication sécurisée | Accès uniquement en HTTPS. |
| **ENF07** | Fiabilité et traçabilité | Traçabilité | Chaque paiement, décision d'inscription et validation d'attestation garde sa date et son auteur. |
| **ENF08** | Fiabilité et traçabilité | Conservation | Les factures, paiements et attestations ne sont jamais supprimés de la base. |
| **ENF09** | Fiabilité et traçabilité | Sauvegarde | La base de données est sauvegardée chaque jour. |
| **ENF10** | Performance et ergonomie | Performance | Le catalogue s'affiche en moins de 2 secondes avec 500 sessions. |
| **ENF11** | Performance et ergonomie | Interface adaptable | Utilisable sur PC et tablette. |
| **ENF12** | Performance et ergonomie | Ergonomie | Interface en français, erreurs claires, confirmation avant toute action définitive. |
| **ENF13** | Performance et ergonomie | Documents imprimables | Factures, reçus et attestations en PDF au format A4. |

## 3. Règles de gestion

| Code | Règle | Processus |
|------|-------|-----------|
| **RG01** | Un formateur ou une salle ne peut pas être affecté à deux sessions en même temps. | P1 |
| **RG02** | Une session a des dates, une salle, un formateur proposé, un tarif et un nombre de places maximum. | P1 |
| **RG03** | Une personne ne peut pas être inscrite deux fois à la même session. | P2 |
| **RG04** | Le nombre d'inscrits ne dépasse jamais le nombre de places. | P2 |
| **RG05** | Un refus est toujours motivé. | P2 |
| **RG06** | Une facture correspond à une seule inscription. | P3 |
| **RG07** | À l'échéance, une facture non soldée déclenche une relance, même si aucun paiement n'a été reçu. | P3 |
| **RG08** | Le paiement peut se faire en plusieurs fois, sans dépasser le montant dû. | P3 |
| **RG09** | L'agent enregistre les paiements reçus : pas de paiement en ligne. | P3 |
| **RG10** | Seul le formateur affecté à la session saisit les présences. | P4 |
| **RG11** | Sans justificatif, l'agent classe l'absence comme non justifiée. | P4 |
| **RG12** | Une attestation exige au moins 80 % d'assiduité et une note d'au moins 10 sur 20. | P5 |
| **RG13** | Une attestation porte un numéro unique et n'est générée qu'une fois. | P5 |

## 4. Contraintes techniques

Reprises du projet initial, **à confirmer avec l'enseignant** : architecture 3-tiers, ASP.NET Core Razor Pages (.NET 10), accès aux données en ADO.NET, MySQL 8, Git et GitHub.

## 5. Diagrammes d'exigences fonctionnelles

Notation SysML : chaque domaine contient (`contains`) ses exigences.

### Comptes et accès

```mermaid
requirementDiagram

requirement DOM1 {
  id: "DOM1"
  text: "Comptes et accès"
}
functionalRequirement EF01 {
  id: "EF01"
  text: "S'authentifier"
}
functionalRequirement EF02 {
  id: "EF02"
  text: "Créer son compte stagiaire"
}
functionalRequirement EF03 {
  id: "EF03"
  text: "Gérer les comptes et les rôles"
}
DOM1 - contains -> EF01
DOM1 - contains -> EF02
DOM1 - contains -> EF03
```

### Formations et sessions

```mermaid
requirementDiagram

requirement DOM2 {
  id: "DOM2"
  text: "Formations et sessions"
}
functionalRequirement EF04 {
  id: "EF04"
  text: "Gérer les formations"
}
functionalRequirement EF05 {
  id: "EF05"
  text: "Gérer les salles"
}
functionalRequirement EF06 {
  id: "EF06"
  text: "Définir une session"
}
functionalRequirement EF07 {
  id: "EF07"
  text: "Vérifier les disponibilités"
}
functionalRequirement EF08 {
  id: "EF08"
  text: "Répondre à une proposition de session"
}
functionalRequirement EF09 {
  id: "EF09"
  text: "Valider et publier une session"
}
DOM2 - contains -> EF04
DOM2 - contains -> EF05
DOM2 - contains -> EF06
DOM2 - contains -> EF07
DOM2 - contains -> EF08
DOM2 - contains -> EF09
```

### Inscriptions

```mermaid
requirementDiagram

requirement DOM3 {
  id: "DOM3"
  text: "Inscriptions"
}
functionalRequirement EF10 {
  id: "EF10"
  text: "Consulter le catalogue"
}
functionalRequirement EF11 {
  id: "EF11"
  text: "Déposer une demande d'inscription"
}
functionalRequirement EF12 {
  id: "EF12"
  text: "Vérifier une demande"
}
functionalRequirement EF13 {
  id: "EF13"
  text: "Attribuer une place"
}
DOM3 - contains -> EF10
DOM3 - contains -> EF11
DOM3 - contains -> EF12
DOM3 - contains -> EF13
```

### Facturation

```mermaid
requirementDiagram

requirement DOM4 {
  id: "DOM4"
  text: "Facturation"
}
functionalRequirement EF14 {
  id: "EF14"
  text: "Générer et envoyer la facture"
}
functionalRequirement EF15 {
  id: "EF15"
  text: "Enregistrer un paiement"
}
functionalRequirement EF16 {
  id: "EF16"
  text: "Relancer une facture échue"
}
functionalRequirement EF17 {
  id: "EF17"
  text: "Envoyer le reçu"
}
DOM4 - contains -> EF14
DOM4 - contains -> EF15
DOM4 - contains -> EF16
DOM4 - contains -> EF17
```

### Présences

```mermaid
requirementDiagram

requirement DOM5 {
  id: "DOM5"
  text: "Présences"
}
functionalRequirement EF18 {
  id: "EF18"
  text: "Générer la feuille de présence"
}
functionalRequirement EF19 {
  id: "EF19"
  text: "Saisir les présences"
}
functionalRequirement EF20 {
  id: "EF20"
  text: "Notifier une absence"
}
functionalRequirement EF21 {
  id: "EF21"
  text: "Déposer un justificatif"
}
functionalRequirement EF22 {
  id: "EF22"
  text: "Traiter une absence"
}
DOM5 - contains -> EF18
DOM5 - contains -> EF19
DOM5 - contains -> EF20
DOM5 - contains -> EF21
DOM5 - contains -> EF22
```

### Évaluation et attestation

```mermaid
requirementDiagram

requirement DOM6 {
  id: "DOM6"
  text: "Évaluation et attestation"
}
functionalRequirement EF23 {
  id: "EF23"
  text: "Saisir les résultats"
}
functionalRequirement EF24 {
  id: "EF24"
  text: "Vérifier les conditions de délivrance"
}
functionalRequirement EF25 {
  id: "EF25"
  text: "Valider une attestation"
}
functionalRequirement EF26 {
  id: "EF26"
  text: "Générer et envoyer l'attestation"
}
DOM6 - contains -> EF23
DOM6 - contains -> EF24
DOM6 - contains -> EF25
DOM6 - contains -> EF26
```

## 6. Diagrammes d'exigences non fonctionnelles

### Sécurité

```mermaid
requirementDiagram

requirement QUAL1 {
  id: "QUAL1"
  text: "Sécurité"
}
requirement ENF01 {
  id: "ENF01"
  text: "Authentification obligatoire"
}
requirement ENF02 {
  id: "ENF02"
  text: "Contrôle d'accès par rôle"
}
requirement ENF03 {
  id: "ENF03"
  text: "Confidentialité"
}
requirement ENF04 {
  id: "ENF04"
  text: "Mots de passe protégés"
}
requirement ENF05 {
  id: "ENF05"
  text: "Protection contre l'injection SQL"
}
requirement ENF06 {
  id: "ENF06"
  text: "Communication sécurisée"
}
QUAL1 - contains -> ENF01
QUAL1 - contains -> ENF02
QUAL1 - contains -> ENF03
QUAL1 - contains -> ENF04
QUAL1 - contains -> ENF05
QUAL1 - contains -> ENF06
```

### Fiabilité et traçabilité

```mermaid
requirementDiagram

requirement QUAL2 {
  id: "QUAL2"
  text: "Fiabilité et traçabilité"
}
requirement ENF07 {
  id: "ENF07"
  text: "Traçabilité"
}
requirement ENF08 {
  id: "ENF08"
  text: "Conservation"
}
requirement ENF09 {
  id: "ENF09"
  text: "Sauvegarde"
}
QUAL2 - contains -> ENF07
QUAL2 - contains -> ENF08
QUAL2 - contains -> ENF09
```

### Performance et ergonomie

```mermaid
requirementDiagram

requirement QUAL3 {
  id: "QUAL3"
  text: "Performance et ergonomie"
}
requirement ENF10 {
  id: "ENF10"
  text: "Performance"
}
requirement ENF11 {
  id: "ENF11"
  text: "Interface adaptable"
}
requirement ENF12 {
  id: "ENF12"
  text: "Ergonomie"
}
requirement ENF13 {
  id: "ENF13"
  text: "Documents imprimables"
}
QUAL3 - contains -> ENF10
QUAL3 - contains -> ENF11
QUAL3 - contains -> ENF12
QUAL3 - contains -> ENF13
```

## 7. Traçabilité : activité BPMN vers exigence

Les 29 activités automatisables sont toutes couvertes.

| Processus | Activité | Exigence |
|-----------|----------|----------|
| P1 | Créer ou choisir la formation | EF04 |
| P1 | Définir la session | EF06 |
| P1 | Vérifier les disponibilités | EF07 |
| P1 | Répondre à la proposition | EF08 |
| P1 | Valider la session | EF09 |
| P1 | Publier la session au catalogue | EF09 |
| P2 | Enregistrer la demande | EF11 |
| P2 | Vérifier le dossier et les prérequis | EF12 |
| P2 | Notifier le refus | EF12 |
| P2 | Vérifier les places restantes | EF13 |
| P2 | Mettre en liste d'attente | EF13 |
| P2 | Confirmer l'inscription | EF13 |
| P3 | Générer la facture | EF14 |
| P3 | Envoyer la facture | EF14 |
| P3 | Enregistrer le paiement à l'échéance | EF15 |
| P3 | Calculer le reste à payer | EF15 |
| P3 | Envoyer une relance | EF16 |
| P3 | Envoyer le reçu | EF17 |
| P4 | Générer la feuille de présence | EF18 |
| P4 | Saisir et valider les présences | EF19 |
| P4 | Calculer le taux d'assiduité | EF19 |
| P4 | Notifier l'absence | EF20 |
| P4 | Traiter le justificatif d'absence | EF22 |
| P5 | Saisir les résultats | EF23 |
| P5 | Vérifier l'assiduité et le résultat | EF24 |
| P5 | Notifier la non-délivrance | EF24 |
| P5 | Valider l'attestation | EF25 |
| P5 | Générer l'attestation en PDF | EF26 |
| P5 | Envoyer l'attestation | EF26 |
