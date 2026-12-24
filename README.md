# Gestion de stock alimentaire

Application web de gestion de stock pour une société de produits alimentaires : vérification des factures clients, bons de livraison, réclamations, réapprovisionnement auprès des fournisseurs, suivi des ruptures et des produits périmés.

> Projet du module **Génie Logiciel** : architecture **3-tiers**, **ASP.NET Core Razor Pages (.NET 10)**, base de données **MySQL**, démarche **Scrum**.

Ce document est le cahier des charges fonctionnel et technique du projet. Il décrit le modèle UML qui se trouve dans [`modele/GestionStock.xml`](modele/GestionStock.xml), à ouvrir dans **Enterprise Architect** (voir [§ 12](#12-ouvrir-le-modèle-dans-enterprise-architect)). Les diagrammes ci-dessous sont aussi dessinés en Mermaid pour être lisibles directement sur GitHub.

## Sommaire

1. [Contexte du projet](#1-contexte-du-projet)
2. [Acteurs](#2-acteurs)
3. [Processus métiers](#3-processus-métiers)
4. [Exigences](#4-exigences)
5. [Cas d'utilisation](#5-cas-dutilisation)
6. [Modèle du domaine](#6-modèle-du-domaine-diagramme-de-classes)
7. [Architecture logicielle 3-tiers](#7-architecture-logicielle-3-tiers)
8. [Conception détaillée](#8-conception-détaillée-exemple-du-module-produit)
9. [Déploiement](#9-déploiement)
10. [Estimation du coût (Use Case Points)](#10-estimation-du-coût-use-case-points-de-karner)
11. [Planification, risques et maintenance](#11-planification-risques-et-maintenance)
12. [Ouvrir le modèle dans Enterprise Architect](#12-ouvrir-le-modèle-dans-enterprise-architect)

---

## 1. Contexte du projet

Une société cherche un système de gestion de stock pour ses produits alimentaires afin d'optimiser ses opérations internes. Aujourd'hui, le traitement des livraisons repose sur des factures papier :

- quand une **facture client papier** est reçue, le **chef de stock** doit vérifier sa validité en la comparant à la liste des factures établies par le **service de vente** ;
- une fois la facture validée, il génère un **bon de livraison**, ce qui garantit la traçabilité des livraisons faites par les **employés du stock** ;
- en cas de problème, il envoie un **message de réclamation** au service de vente.

Le chef de stock doit aussi pouvoir **demander un approvisionnement aux fournisseurs**, **ajouter de nouveaux produits**, **ajouter des quantités** aux produits existants et **supprimer les produits périmés**. Tous les employés du stock doivent pouvoir **visualiser les produits disponibles**, identifier les **ruptures de stock** et les **produits périmés**, et **imprimer les inventaires** pour les archiver. La sécurité des données est primordiale, donc l'accès passe par une **authentification**.

### Objectifs du système

| # | Objectif |
|---|----------|
| O1 | Dématérialiser la vérification des factures et la génération des bons de livraison. |
| O2 | Connaître en temps réel l'état du stock : disponibles, ruptures, périmés. |
| O3 | Automatiser la préparation des demandes de réapprovisionnement. |
| O4 | Assurer la traçabilité : chaque mouvement de stock est enregistré avec son auteur. |
| O5 | Sécuriser l'accès avec des comptes personnels et des rôles. |

### Compléments au cahier des charges initial

L'énoncé ne couvrait pas tout. Les points suivants ont été ajoutés pour obtenir un système complet et cohérent :

- un rôle **Administrateur** pour gérer les comptes (l'énoncé ne dit pas qui crée les comptes) ;
- la gestion par **lots** avec date de péremption (un même produit peut avoir plusieurs dates de péremption) ;
- les **mouvements de stock** (journal des entrées et sorties) et l'**archive** des produits supprimés ;
- les données de référence : **clients**, **fournisseurs**, **catégories** ;
- la confirmation de livraison avec sortie de stock **FEFO** (premier périmé, premier sorti) ;
- un **tableau de bord** avec alertes ;
- des exigences de sécurité précises (hachage, verrouillage, requêtes paramétrées, HTTPS) ;
- les **règles de gestion** chiffrées (seuil d'alerte, délai de péremption proche, etc.).

---

## 2. Acteurs

| Acteur | Type | Rôle |
|--------|------|------|
| **Utilisateur** | abstrait | Acteur abstrait : toute personne disposant d'un compte. |
| **Employé de stock** | principal | Consulte le stock, imprime les inventaires, livre les produits. |
| **Chef de stock** | principal | Employé de stock avec des droits étendus (produits, factures, approvisionnement). |
| **Service de vente** | principal | Génère les factures clients et traite les réclamations. |
| **Administrateur** | principal | Gère les comptes utilisateurs et les rôles. |
| **Fournisseur** | secondaire, externe | Acteur secondaire externe : reçoit les demandes, envoie les devis (par e-mail). |

Hiérarchie : *Chef de stock* hérite d'*Employé de stock* (il a toutes ses fonctionnalités en plus des siennes). *Employé de stock*, *Service de vente* et *Administrateur* héritent d'*Utilisateur*.

```mermaid
flowchart BT
    EMP["Employé de stock"] --> U["Utilisateur"]
    CHEF["Chef de stock"] --> EMP
    VENTE["Service de vente"] --> U
    ADMIN["Administrateur"] --> U
```

---

## 3. Processus métiers

Les deux processus sont modélisés dans Enterprise Architect en **diagrammes d'activité UML avec partitions** (un couloir par intervenant), l'équivalent UML d'un diagramme BPMN.

### 3.1 Processus de livraison

```mermaid
flowchart TB
    subgraph l_client["Client"]
        direction TB
        N0(("Début"))
        N1["Acheter des produits"]
        N5["Présenter la facture papier"]
    end
    subgraph l_vente["Service de vente"]
        direction TB
        N2["Générer la facture"]
        N3[("BD Stock")]
        N4["Imprimer la facture"]
        N14["Traiter la réclamation"]
        N15((("Échec")))
    end
    subgraph l_chef["Chef de stock"]
        direction TB
        N6["Vérifier la facture (comparaison avec les factures du service de vente)"]
        N7{"Facture valide ?"}
        N8["Générer le bon de livraison"]
        N9["Imprimer le bon de livraison"]
        N13["Envoyer un message de réclamation"]
    end
    subgraph l_emp["Employé de stock"]
        direction TB
        N10["Préparer et livrer les produits"]
        N11["Confirmer la livraison (sortie de stock FEFO)"]
        N12((("Succès")))
    end
    N0 --> N1
    N1 --> N2
    N2 --> N4
    N2 -.-> N3
    N4 --> N5
    N5 --> N6
    N3 -.-> N6
    N6 --> N7
    N7 -->|oui| N8
    N7 -->|non| N13
    N8 --> N9
    N9 --> N10
    N10 --> N11
    N11 --> N12
    N13 --> N14
    N14 --> N15
```

Le service de vente génère et imprime la facture, qui est aussi enregistrée en base. Le chef de stock compare la facture papier présentée avec celle de la base (règle **RG04**). Si elle est valide, il génère et imprime le bon de livraison, puis l'employé livre et confirme la sortie de stock. Sinon, il envoie une réclamation au service de vente.

### 3.2 Processus de réapprovisionnement

```mermaid
flowchart TB
    subgraph l_chef2["Chef de stock"]
        direction TB
        N0(("Début"))
        N1["Rechercher les produits en rupture de stock"]
        N2[("BD Stock")]
        N3["Générer la demande de réapprovisionnement"]
        N4["Envoyer la demande au fournisseur"]
        N7["Enregistrer et analyser le devis"]
        N8{"Accepter le devis ?"}
        N9["Envoyer le refus et clôturer la demande"]
        N10((("Échec")))
        N11["Envoyer l'acceptation"]
        N14["Réceptionner et contrôler la livraison"]
        N15["Ajouter les produits au stock (lots + dates de péremption)"]
        N16((("Succès")))
    end
    subgraph l_fourn["Fournisseur"]
        direction TB
        N5["Traiter la demande"]
        N6["Générer et envoyer le devis"]
        N12["Traiter l'acceptation"]
        N13["Livrer les produits (date de livraison atteinte)"]
    end
    N0 --> N1
    N2 -.-> N1
    N1 --> N3
    N3 --> N4
    N4 --> N5
    N5 --> N6
    N6 --> N7
    N7 --> N8
    N8 -->|oui| N11
    N8 -->|non| N9
    N9 --> N10
    N11 --> N12
    N12 --> N13
    N13 --> N14
    N14 --> N15
    N15 --> N16
```

Le chef de stock identifie les produits en rupture (règle **RG01**) et génère une demande de réapprovisionnement envoyée au fournisseur. Celui-ci répond par un devis. S'il est accepté, le fournisseur livre et le chef de stock réceptionne la livraison : chaque produit reçu crée un **lot** avec sa date de péremption (règle **RG10**).

---

## 4. Exigences

Les exigences sont des éléments *Requirement* dans Enterprise Architect (paquetage `2. Exigences`), avec un diagramme par catégorie. Chaque cas d'utilisation est relié aux exigences qu'il réalise par une relation de **réalisation**, ce qui permet d'afficher la matrice de traçabilité dans EA.

### 4.1 Exigences fonctionnelles

| Code | Exigence | Détail |
|------|----------|--------|
| **EF01** | S'authentifier avec un compte personnel | Chaque utilisateur accède à l'application avec son login et son mot de passe. |
| **EF02** | Gérer les comptes utilisateurs et leurs rôles | L'administrateur crée, modifie, désactive les comptes et attribue les rôles. |
| **EF03** | Consulter les produits disponibles | Liste paginée des produits avec quantité disponible, recherche par nom/référence et filtre par catégorie. |
| **EF04** | Identifier les ruptures de stock | Afficher les produits dont la quantité disponible est inférieure ou égale au seuil d'alerte. |
| **EF05** | Identifier les produits périmés | Afficher les lots périmés et les lots proches de la date de péremption. |
| **EF06** | Ajouter et modifier un produit | Le chef de stock enregistre un nouveau produit (référence, nom, catégorie, prix, seuil d'alerte). |
| **EF07** | Ajouter une quantité à un produit existant | Entrée en stock sous forme de lot avec numéro de lot et date de péremption. |
| **EF08** | Supprimer les produits périmés avec archivage | La suppression retire le lot du stock disponible et crée une entrée d'archive. |
| **EF09** | Générer et imprimer la facture client | Le service de vente crée la facture (client, lignes, montant) et l'imprime. |
| **EF10** | Vérifier la validité d'une facture client | Le chef de stock compare la facture papier avec la liste des factures du service de vente. |
| **EF11** | Générer et imprimer le bon de livraison | Bon de livraison généré à partir d'une facture validée, imprimable. |
| **EF12** | Confirmer la livraison et décrémenter le stock | L'employé confirme la livraison ; les quantités sortent du stock (FEFO). |
| **EF13** | Envoyer une réclamation au service de vente | En cas de facture non valide, le chef de stock envoie un message de réclamation. |
| **EF14** | Traiter les réclamations | Le service de vente consulte, répond et clôture les réclamations. |
| **EF15** | Générer une demande d'approvisionnement | À partir des ruptures, le chef de stock prépare une demande pour un fournisseur. |
| **EF16** | Enregistrer et accepter ou refuser un devis | Saisie du devis reçu du fournisseur puis décision d'acceptation ou de refus. |
| **EF17** | Réceptionner une livraison fournisseur | Contrôle de la livraison et ajout des produits au stock sous forme de lots. |
| **EF18** | Imprimer l'inventaire du stock | Impression (ou PDF) de l'état du stock à une date donnée pour archive. |
| **EF19** | Gérer les fournisseurs, les clients et les catégories | CRUD des données de référence. |
| **EF20** | Consulter l'historique des mouvements de stock | Journal des entrées, sorties, suppressions et ajustements. |
| **EF21** | Consulter un tableau de bord avec alertes | Indicateurs : nombre de ruptures, de lots périmés, de factures en attente. |

### 4.2 Exigences non fonctionnelles

| Code | Exigence | Détail |
|------|----------|--------|
| **ENF01** | Authentification obligatoire | Toutes les pages, sauf la page de connexion, exigent un utilisateur connecté. |
| **ENF02** | Contrôle d'accès par rôle | Rôles : Administrateur, Chef de stock, Employé de stock, Service de vente. |
| **ENF03** | Mot de passe robuste | Au moins 8 caractères, avec des caractères alphabétiques et non alphabétiques. |
| **ENF04** | Mot de passe chiffré en base | Stockage haché et salé (PBKDF2 ou BCrypt), jamais en clair. |
| **ENF05** | Changement mensuel du mot de passe | Le chef de stock doit changer son mot de passe tous les 30 jours. |
| **ENF06** | Verrouillage après échecs | Compte verrouillé après 5 tentatives de connexion échouées consécutives. |
| **ENF07** | Protection contre l'injection SQL | Toutes les requêtes ADO.NET sont paramétrées. |
| **ENF08** | Interface responsive | Bootstrap 5 ; utilisable sur PC et tablette. |
| **ENF09** | Performance de la page d'accueil | Affichage en moins de 2 secondes pour 1 000 produits. |
| **ENF10** | Archivage des produits supprimés | Aucune suppression physique : les produits supprimés sont archivés. |
| **ENF11** | Traçabilité des mouvements | Chaque mouvement de stock est horodaté et associé à l'utilisateur. |
| **ENF12** | Documents imprimables | Facture, bon de livraison et inventaire au format A4 imprimable. |
| **ENF13** | Sauvegarde de la base | Sauvegarde quotidienne de la base MySQL (mysqldump). |
| **ENF14** | Ergonomie | Interface en français, messages d'erreur clairs, confirmation avant suppression. |
| **ENF15** | Communication sécurisée | Accès à l'application uniquement en HTTPS. |

> L'exemple du cours fixait l'affichage de la page d'accueil à moins de 20 ms. Nous retenons un objectif mesurable et réaliste pour une application web : moins de 2 s (ENF09).

### 4.3 Règles de gestion

| Code | Exigence | Détail |
|------|----------|--------|
| **RG01** | Rupture de stock | Un produit est en rupture si sa quantité disponible est inférieure ou égale à son seuil d'alerte. |
| **RG02** | Produit périmé | Un lot est périmé si sa date de péremption est antérieure à la date du jour. |
| **RG03** | Péremption proche | Un lot est proche de la péremption si elle survient dans les 7 jours. |
| **RG04** | Validité d'une facture | Une facture est valide si elle existe chez le service de vente avec le même numéro, client, lignes et montant. |
| **RG05** | Un bon de livraison par facture | Un bon de livraison n'est généré que pour une facture validée, et une seule fois. |
| **RG06** | Sortie FEFO | La livraison consomme d'abord les lots non périmés qui expirent le plus tôt (First Expired, First Out). |
| **RG07** | Droits du chef de stock | Seul le chef de stock ajoute/supprime des produits, ajoute des quantités et demande un approvisionnement. |
| **RG08** | Réclamation liée | Une réclamation est toujours liée à une facture rejetée. |
| **RG09** | Demande non vide | Une demande d'approvisionnement contient au moins une ligne avec une quantité > 0. |
| **RG10** | Réception fournisseur | La réception d'une livraison fournisseur crée un lot par produit et met à jour le stock. |
| **RG11** | Valeurs positives | Les quantités sont des entiers > 0 et les prix sont ≥ 0. |
| **RG12** | Montant de facture | Montant total = somme des (quantité × prix unitaire) des lignes. |

### 4.4 Exigences d'architecture

| Code | Exigence | Détail |
|------|----------|--------|
| **EA01** | Architecture 3-tiers | Présentation / Métier / Données, chaque couche dans un projet séparé. |
| **EA02** | Couche présentation Razor Pages | Pages .cshtml + PageModel (un fichier .cs par page). |
| **EA03** | Couche métier en services | Services exposés par des interfaces (IProduitService, ...). |
| **EA04** | Couche données ADO.NET | Repositories utilisant MySqlConnection / MySqlCommand. |
| **EA05** | SGBD MySQL | Base relationnelle gestion_stock sur MySQL 8. |
| **EA06** | Injection de dépendances | Les services et repositories sont enregistrés dans Program.cs. |

### 4.5 Exigences d'implémentation

| Code | Exigence | Détail |
|------|----------|--------|
| **EI01** | C# / .NET 10 | Langage C#, framework .NET 10 (LTS). |
| **EI02** | ASP.NET Core Razor Pages | Moteur de vues Razor. |
| **EI03** | MySQL 8 + MySql.Data | Connecteur ADO.NET officiel MySql.Data. |
| **EI04** | Bootstrap 5 | Template et composants responsive. |
| **EI05** | Visual Studio 2026 / VS Code | Environnement de développement. |
| **EI06** | Git et GitHub | Gestion de versions et travail collaboratif. |
| **EI07** | MSTest et Selenium | Tests unitaires et tests d'interface. |
| **EI08** | Serveur Kestrel / IIS | Hébergement de l'application web. |

---

## 5. Cas d'utilisation

Le système compte **29 cas d'utilisation**, répartis en 4 paquetages. La complexité sert au calcul des Use Case Points (§ 10). La priorité sert à ordonner le Product Backlog.

| Code | Cas d'utilisation | Acteur(s) | Complexité | Priorité | Exigences réalisées |
|------|-------------------|-----------|------------|----------|---------------------|
| UC01 | S'authentifier | Utilisateur | Simple | Haute | EF01, ENF01, ENF06 |
| UC02 | Changer son mot de passe | Utilisateur | Simple | Haute | ENF03, ENF05 |
| UC03 | Gérer les comptes utilisateurs | Administrateur | Moyen | Haute | EF02, ENF02 |
| UC04 | Consulter les produits disponibles | Employé de stock | Simple | Haute | EF03 |
| UC05 | Rechercher / filtrer un produit | *(étend UC04)* | Simple | Moyenne | EF03 |
| UC06 | Consulter les ruptures de stock | Employé de stock | Simple | Haute | EF04 |
| UC07 | Consulter les produits périmés | Employé de stock | Simple | Haute | EF05 |
| UC08 | Imprimer l'inventaire | Employé de stock | Moyen | Moyenne | EF18, ENF12 |
| UC09 | Ajouter un produit | Chef de stock | Moyen | Haute | EF06 |
| UC10 | Modifier un produit | Chef de stock | Simple | Moyenne | EF06 |
| UC11 | Ajouter une quantité (lot) | Chef de stock | Moyen | Haute | EF07, ENF11 |
| UC12 | Supprimer un produit périmé | Chef de stock | Moyen | Haute | EF08, ENF10 |
| UC13 | Archiver le produit supprimé | *(inclus dans UC12)* | Simple | Haute | EF08, ENF10 |
| UC14 | Gérer les catégories | Chef de stock | Simple | Basse | EF19 |
| UC15 | Générer la facture client | Service de vente | Complexe | Haute | EF09, RG12 |
| UC16 | Imprimer la facture | *(étend UC15)* | Simple | Moyenne | EF09, ENF12 |
| UC17 | Vérifier une facture client | Chef de stock | Moyen | Haute | EF10, RG04 |
| UC18 | Générer le bon de livraison | *(étend UC17)* | Moyen | Haute | EF11, RG05 |
| UC19 | Imprimer le bon de livraison | *(étend UC18)* | Simple | Moyenne | EF11, ENF12 |
| UC20 | Envoyer une réclamation | *(étend UC17)* | Simple | Moyenne | EF13, RG08 |
| UC21 | Traiter une réclamation | Service de vente | Moyen | Moyenne | EF14 |
| UC22 | Confirmer la livraison | Employé de stock | Moyen | Haute | EF12, RG06 |
| UC23 | Générer une demande d'approvisionnement | Chef de stock, Fournisseur | Complexe | Haute | EF15, RG09 |
| UC24 | Enregistrer et valider un devis | Chef de stock, Fournisseur | Moyen | Moyenne | EF16 |
| UC25 | Réceptionner une livraison fournisseur | Chef de stock | Complexe | Moyenne | EF17, RG10 |
| UC26 | Gérer les fournisseurs | Chef de stock | Simple | Moyenne | EF19 |
| UC27 | Gérer les clients | Service de vente | Simple | Moyenne | EF19 |
| UC28 | Consulter le tableau de bord | Chef de stock | Moyen | Basse | EF21 |
| UC29 | Consulter l'historique des mouvements | Chef de stock | Simple | Basse | EF20 |

### 5.1 Authentification et comptes

```mermaid
flowchart LR
    a_user["👤 Utilisateur"]
    a_admin["👤 Administrateur"]
    subgraph S["Authentification et comptes"]
        uc01(["UC01 S'authentifier"])
        uc02(["UC02 Changer son mot de passe"])
        uc03(["UC03 Gérer les comptes utilisateurs"])
    end
    a_user --- uc01
    a_user --- uc02
    a_admin --- uc03
    a_admin --> a_user
```

### 5.2 Gestion du stock

```mermaid
flowchart LR
    a_emp["👤 Employé de stock"]
    a_chef["👤 Chef de stock"]
    subgraph S["Gestion du stock"]
        uc04(["UC04 Consulter les produits disponibles"])
        uc05(["UC05 Rechercher / filtrer un produit"])
        uc06(["UC06 Consulter les ruptures de stock"])
        uc07(["UC07 Consulter les produits périmés"])
        uc08(["UC08 Imprimer l'inventaire"])
        uc09(["UC09 Ajouter un produit"])
        uc10(["UC10 Modifier un produit"])
        uc11(["UC11 Ajouter une quantité (lot)"])
        uc12(["UC12 Supprimer un produit périmé"])
        uc13(["UC13 Archiver le produit supprimé"])
        uc14(["UC14 Gérer les catégories"])
        uc28(["UC28 Consulter le tableau de bord"])
        uc29(["UC29 Consulter l'historique des mouvements"])
    end
    a_emp --- uc04
    a_emp --- uc06
    a_emp --- uc07
    a_emp --- uc08
    a_chef --- uc09
    a_chef --- uc10
    a_chef --- uc11
    a_chef --- uc12
    a_chef --- uc14
    a_chef --- uc28
    a_chef --- uc29
    uc12 -. "«include»" .-> uc13
    uc05 -. "«extend»" .-> uc04
    a_chef --> a_emp
```

### 5.3 Livraison et facturation

```mermaid
flowchart LR
    a_vente["👤 Service de vente"]
    a_chef["👤 Chef de stock"]
    a_emp["👤 Employé de stock"]
    subgraph S["Livraison et facturation"]
        uc27(["UC27 Gérer les clients"])
        uc15(["UC15 Générer la facture client"])
        uc16(["UC16 Imprimer la facture"])
        uc21(["UC21 Traiter une réclamation"])
        uc17(["UC17 Vérifier une facture client"])
        uc18(["UC18 Générer le bon de livraison"])
        uc19(["UC19 Imprimer le bon de livraison"])
        uc20(["UC20 Envoyer une réclamation"])
        uc22(["UC22 Confirmer la livraison"])
    end
    a_vente --- uc27
    a_vente --- uc15
    a_vente --- uc21
    a_chef --- uc17
    a_emp --- uc22
    uc16 -. "«extend»" .-> uc15
    uc18 -. "«extend» [facture valide]" .-> uc17
    uc19 -. "«extend»" .-> uc18
    uc20 -. "«extend» [facture non valide]" .-> uc17
    a_chef --> a_emp
```

### 5.4 Réapprovisionnement

```mermaid
flowchart LR
    a_chef["👤 Chef de stock"]
    a_fourn["👤 Fournisseur"]
    subgraph S["Réapprovisionnement"]
        uc23(["UC23 Générer une demande d'approvisionnement"])
        uc24(["UC24 Enregistrer et valider un devis"])
        uc25(["UC25 Réceptionner une livraison fournisseur"])
        uc26(["UC26 Gérer les fournisseurs"])
        uc06(["UC06 Consulter les ruptures de stock"])
        uc11(["UC11 Ajouter une quantité (lot)"])
    end
    a_chef --- uc23
    a_fourn --- uc23
    a_chef --- uc24
    a_fourn --- uc24
    a_chef --- uc25
    a_chef --- uc26
    a_chef --- uc11
    uc23 -. "«include»" .-> uc06
    uc25 -. "«include»" .-> uc11
```

### 5.5 Fiches détaillées des cas d'utilisation principaux

#### UC01 S'authentifier
| | |
|---|---|
| **Acteur** | Utilisateur (tous les rôles) |
| **Objectif** | Accéder aux fonctionnalités correspondant à son rôle. |
| **Précondition** | Le compte existe et est actif. |
| **Scénario nominal** | 1. L'utilisateur ouvre l'application. 2. Le système affiche la page de connexion. 3. L'utilisateur saisit son login et son mot de passe. 4. Le système vérifie le mot de passe haché (ENF04). 5. Le système ouvre la session et redirige vers le tableau de bord du rôle. |
| **Alternatifs** | 4a. Identifiants incorrects : message d'erreur et compteur d'échecs incrémenté ; au 5e échec, le compte est verrouillé (ENF06). 5a. Mot de passe de plus de 30 jours : redirection vers UC02 (ENF05). |
| **Critère d'acceptation** | *Étant donné* un compte actif, *quand* l'utilisateur saisit des identifiants corrects, *alors* il accède à son tableau de bord. |

#### UC12 Supprimer un produit périmé
| | |
|---|---|
| **Acteur** | Chef de stock |
| **Objectif** | Retirer du stock les lots périmés tout en gardant une trace. |
| **Précondition** | Chef de stock authentifié ; au moins un lot est périmé (RG02). |
| **Scénario nominal** | 1. Le chef ouvre la liste des produits périmés (UC07). 2. Il sélectionne un lot et clique sur *Supprimer*. 3. Le système demande une confirmation et un motif. 4. Le système retire le lot du stock disponible, enregistre un mouvement *Suppression* et **archive** le lot (UC13, ENF10). 5. Le système affiche la liste mise à jour. |
| **Alternatifs** | 3a. Le chef annule : aucune modification. |
| **Critère d'acceptation** | *Étant donné* un lot périmé, *quand* le chef confirme la suppression, *alors* le lot n'apparaît plus dans le stock et une ligne d'archive existe. |

#### UC17 Vérifier une facture client
| | |
|---|---|
| **Acteur** | Chef de stock |
| **Objectif** | S'assurer que la facture papier présentée correspond à une facture du service de vente. |
| **Précondition** | Chef de stock authentifié. |
| **Scénario nominal** | 1. Le chef saisit le numéro de la facture papier. 2. Le système affiche la facture enregistrée (client, lignes, montant). 3. Le chef compare et valide. 4. La facture passe au statut *Validée* (RG04). 5. Le chef peut générer le bon de livraison (UC18). |
| **Alternatifs** | 2a. Numéro introuvable, ou 3a. données différentes : la facture passe au statut *Rejetée* et le chef envoie une réclamation (UC20). |
| **Critère d'acceptation** | *Étant donné* une facture client, *quand* le chef de stock la valide, *alors* la facture passe au statut « Validée ». |

#### UC23 Générer une demande d'approvisionnement
| | |
|---|---|
| **Acteur** | Chef de stock (principal), Fournisseur (secondaire) |
| **Objectif** | Commander les produits en rupture. |
| **Précondition** | Chef de stock authentifié ; au moins un fournisseur existe. |
| **Scénario nominal** | 1. Le chef consulte les ruptures (UC06). 2. Le système propose les produits sous le seuil d'alerte avec une quantité suggérée. 3. Le chef choisit le fournisseur et ajuste les quantités. 4. Le système enregistre la demande (statut *Envoyée*) et produit le document à envoyer. |
| **Alternatifs** | 3a. Aucune ligne avec une quantité > 0 : enregistrement refusé (RG09). |
| **Critère d'acceptation** | *Étant donné* un produit en rupture, *quand* le chef génère une demande, *alors* une demande au statut « Envoyée » contient ce produit. |

---

## 6. Modèle du domaine (diagramme de classes)

Les entités se trouvent dans le paquetage `4. Modèle du domaine`. Elles deviendront les classes du projet `GestionStock.Models` et les tables MySQL.

```mermaid
classDiagram
    direction LR
    class Utilisateur {
        -int id
        -string login
        -string email
        -string motDePasseHash
        -Role role
        -DateTime dateChangementMdp
        -int nbEchecsConnexion
        -bool actif
        +VerifierMotDePasse(string motDePasse) bool
        +DoitChangerMotDePasse() bool
    }
    class Categorie {
        -int id
        -string libelle
    }
    class Produit {
        -int id
        -string reference
        -string nom
        -string description
        -string unite
        -decimal prixUnitaire
        -int seuilAlerte
        -bool estArchive
        +QuantiteDisponible() int
        +EstEnRupture() bool
    }
    class Lot {
        -int id
        -string numeroLot
        -int quantite
        -DateTime dateReception
        -DateTime datePeremption
        +EstPerime() bool
        +EstProchePeremption(int jours) bool
    }
    class MouvementStock {
        -int id
        -TypeMouvement type
        -int quantite
        -DateTime dateMouvement
        -string commentaire
    }
    class ProduitArchive {
        -int id
        -string referenceProduit
        -string nomProduit
        -string numeroLot
        -int quantite
        -string motif
        -DateTime dateArchivage
    }
    class Client {
        -int id
        -string nom
        -string adresse
        -string telephone
        -string email
    }
    class Facture {
        -int id
        -string numero
        -DateTime dateFacture
        -decimal montantTotal
        -StatutFacture statut
        +CalculerMontant() decimal
    }
    class LigneFacture {
        -int id
        -int quantite
        -decimal prixUnitaire
        +SousTotal() decimal
    }
    class BonLivraison {
        -int id
        -string numero
        -DateTime dateGeneration
        -DateTime dateLivraison
        -StatutLivraison statut
    }
    class Reclamation {
        -int id
        -DateTime dateReclamation
        -string motif
        -string reponse
        -StatutReclamation statut
    }
    class Fournisseur {
        -int id
        -string raisonSociale
        -string email
        -string telephone
        -string adresse
    }
    class DemandeApprovisionnement {
        -int id
        -string numero
        -DateTime dateDemande
        -StatutDemande statut
    }
    class LigneDemande {
        -int id
        -int quantiteDemandee
    }
    class Devis {
        -int id
        -string numero
        -DateTime dateDevis
        -decimal montant
        -DateTime dateLivraisonPrevue
        -StatutDevis statut
    }
    class Inventaire {
        -int id
        -DateTime dateInventaire
    }
    class LigneInventaire {
        -int id
        -int quantiteTheorique
        -int quantiteComptee
        +Ecart() int
    }
    class Role {
        <<enumeration>>
        Administrateur
        ChefStock
        EmployeStock
        ServiceVente
    }
    class TypeMouvement {
        <<enumeration>>
        Entree
        Sortie
        Suppression
        Ajustement
    }
    class StatutFacture {
        <<enumeration>>
        EnAttente
        Validee
        Rejetee
    }
    class StatutLivraison {
        <<enumeration>>
        Generee
        Livree
        Annulee
    }
    class StatutReclamation {
        <<enumeration>>
        Ouverte
        EnCours
        Traitee
    }
    class StatutDemande {
        <<enumeration>>
        Brouillon
        Envoyee
        DevisRecu
        Acceptee
        Refusee
        Livree
    }
    class StatutDevis {
        <<enumeration>>
        Recu
        Accepte
        Refuse
    }
    Produit "0..*" --> "1" Categorie : appartient à
    Produit "1" *-- "0..*" Lot : est stocké en
    MouvementStock "0..*" --> "1" Produit : concerne
    MouvementStock "0..*" --> "0..1" Lot : porte sur
    MouvementStock "0..*" --> "1" Utilisateur : effectué par
    ProduitArchive "0..*" --> "1" Utilisateur : archivé par
    Facture "0..*" --> "1" Client : adressée à
    Facture "1" *-- "1..*" LigneFacture : contient
    LigneFacture "0..*" --> "1" Produit : concerne
    Facture "0..*" --> "1" Utilisateur : créée par
    BonLivraison "0..1" --> "1" Facture : livre
    BonLivraison "0..*" --> "1" Utilisateur : généré par
    Reclamation "0..*" --> "1" Facture : porte sur
    Reclamation "0..*" --> "1" Utilisateur : émise par
    DemandeApprovisionnement "0..*" --> "1" Fournisseur : adressée à
    DemandeApprovisionnement "1" *-- "1..*" LigneDemande : contient
    LigneDemande "0..*" --> "1" Produit : concerne
    Devis "0..*" --> "1" DemandeApprovisionnement : répond à
    Lot "0..*" --> "0..1" DemandeApprovisionnement : provient de
    Inventaire "1" *-- "1..*" LigneInventaire : contient
    LigneInventaire "0..*" --> "1" Produit : compte
    Inventaire "0..*" --> "1" Utilisateur : réalisé par
```

**Choix de modélisation**

- **Produit / Lot** : la quantité d'un produit est la somme des quantités de ses lots non périmés. La date de péremption est portée par le lot, ce qui permet la sortie FEFO (RG06).
- **MouvementStock** : chaque entrée, sortie ou suppression est journalisée avec l'utilisateur (ENF11).
- **ProduitArchive** : copie des informations du lot supprimé (ENF10). Aucune donnée n'est effacée physiquement.
- **Facture / LigneFacture**, **DemandeApprovisionnement / LigneDemande**, **Inventaire / LigneInventaire** sont des compositions : les lignes n'existent pas sans leur document.
- Les **statuts** sont des énumérations, ce qui rend les transitions explicites.

### Modèle logique (tables MySQL prévues)

| Table | Clé primaire | Clés étrangères |
|-------|--------------|-----------------|
| `utilisateur` | id | |
| `categorie` | id | |
| `produit` | id | categorie_id |
| `lot` | id | produit_id, demande_id (nullable) |
| `mouvement_stock` | id | produit_id, lot_id (nullable), utilisateur_id |
| `produit_archive` | id | utilisateur_id |
| `client` | id | |
| `facture` | id | client_id, utilisateur_id |
| `ligne_facture` | id | facture_id, produit_id |
| `bon_livraison` | id | facture_id (unique), utilisateur_id |
| `reclamation` | id | facture_id, utilisateur_id |
| `fournisseur` | id | |
| `demande_approvisionnement` | id | fournisseur_id |
| `ligne_demande` | id | demande_id, produit_id |
| `devis` | id | demande_id |
| `inventaire` | id | utilisateur_id |
| `ligne_inventaire` | id | inventaire_id, produit_id |

Les énumérations sont stockées en `ENUM` MySQL ou en `VARCHAR` contrôlé par la couche métier.

---

## 7. Architecture logicielle 3-tiers

La solution Visual Studio est découpée en projets, un par couche. C'est la méthode du cours (dossiers `Pages`, `services`, `Data`, `models`) poussée jusqu'à des projets séparés, pour que chaque couche ne dépende que de la couche du dessous.

```mermaid
flowchart TB
    subgraph T1["Tier 1 : Présentation"]
        WEB["GestionStock.Web<br/>Razor Pages (.cshtml + PageModel)<br/>Bootstrap 5"]
    end
    subgraph T2["Tier 2 : Métier"]
        BLL["GestionStock.Business<br/>Services + interfaces<br/>Règles de gestion"]
    end
    subgraph T3["Tier 3 : Données"]
        DAL["GestionStock.Data<br/>Repositories ADO.NET<br/>MySql.Data"]
        DB[("MySQL 8<br/>gestion_stock")]
    end
    MOD["GestionStock.Models<br/>Entités + énumérations"]
    TEST["GestionStock.Tests<br/>MSTest + Selenium"]
    WEB --> BLL --> DAL --> DB
    WEB -.-> MOD
    BLL -.-> MOD
    DAL -.-> MOD
    TEST -.-> BLL
    TEST -.-> WEB
```

| Projet | Couche | Contenu | Dépend de |
|--------|--------|---------|-----------|
| `GestionStock.Web` | Présentation | Pages Razor, PageModels, authentification par cookie, `Program.cs` (injection de dépendances) | Business, Models |
| `GestionStock.Business` | Métier | `IProduitService`, `ProduitService`, `IFactureService`, ... ; validation des règles RG01 à RG12 | Data, Models |
| `GestionStock.Data` | Données | `IProduitRepository`, `ProduitRepositoryMySql`, ... ; requêtes SQL paramétrées | Models, MySql.Data |
| `GestionStock.Models` | Transverse | `Produit`, `Lot`, `Facture`, énumérations | |
| `GestionStock.Tests` | Tests | Tests unitaires des services (repositories simulés), tests Selenium des pages | Business, Web |

**Principes appliqués**

- **Inversion de dépendances (SOLID)** : la page dépend de `IProduitService`, le service dépend de `IProduitRepository`. Les implémentations sont injectées dans `Program.cs` (`builder.Services.AddScoped<IProduitService, ProduitService>()`), au lieu du `new AccountServiceDB()` de l'exemple du cours. Les services deviennent ainsi testables avec de faux repositories.
- **Requêtes paramétrées** : `command.Parameters.AddWithValue("@login", login)` à la place de la concaténation de chaînes, pour éviter l'injection SQL (ENF07).
- **Chaîne de connexion** dans `appsettings.json` (section `ConnectionStrings`), et non en dur dans le code.

---

## 8. Conception détaillée (exemple du module Produit)

Le paquetage `5. Conception détaillée` montre le découpage d'un module à travers les trois couches. Les autres modules (Facture, Livraison, Approvisionnement, Comptes) suivent le même schéma.

```mermaid
classDiagram
    direction TB
    class ProduitsIndexModel {
        <<RazorPage>>
        +List~Produit~ Produits
        +OnGet(string recherche) void
        +OnPostSupprimer(int lotId) IActionResult
    }
    class IProduitService {
        <<interface>>
        +GetProduits(string recherche) List~Produit~
        +GetRuptures() List~Produit~
        +GetLotsPerimes() List~Lot~
        +AjouterProduit(Produit produit) void
        +AjouterQuantite(int produitId, Lot lot) void
        +SupprimerLotPerime(int lotId, string motif) void
    }
    class ProduitService {
        -IProduitRepository repository
    }
    class IProduitRepository {
        <<interface>>
        +GetAll() List~Produit~
        +GetById(int id) Produit
        +Insert(Produit produit) int
        +Update(Produit produit) void
        +InsertLot(int produitId, Lot lot) void
        +ArchiverLot(int lotId, string motif, int userId) void
    }
    class ProduitRepositoryMySql {
        -string connectionString
    }
    ProduitsIndexModel ..> IProduitService : utilise
    ProduitService ..|> IProduitService
    ProduitService ..> IProduitRepository : utilise
    ProduitRepositoryMySql ..|> IProduitRepository
    ProduitService ..> Produit
    ProduitRepositoryMySql ..> Produit
```

Séquence de la suppression d'un lot périmé à travers les couches (UC12) :

```mermaid
sequenceDiagram
    actor Chef as Chef de stock
    participant Page as ProduitsIndexModel
    participant Svc as ProduitService
    participant Repo as ProduitRepositoryMySql
    participant DB as MySQL
    Chef->>Page: Supprimer (lotId, motif)
    Page->>Svc: SupprimerLotPerime(lotId, motif)
    Svc->>Repo: GetById(...)
    Repo->>DB: SELECT ... WHERE id = @id
    DB-->>Repo: lot
    Svc->>Svc: vérifier RG02 (lot périmé)
    Svc->>Repo: ArchiverLot(lotId, motif, userId)
    Repo->>DB: INSERT produit_archive / INSERT mouvement_stock / UPDATE lot (transaction)
    Repo-->>Svc: ok
    Svc-->>Page: ok
    Page-->>Chef: liste mise à jour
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
        APP["GestionStock.Web.dll"]
    end
    subgraph D["Serveur de base de données"]
        MY["MySQL Server 8"]
        SC[("gestion_stock")]
    end
    PR["Imprimante réseau"]
    NAV -- "HTTPS (443)" --> RT
    RT --- APP
    APP -- "TCP/IP (3306)" --> MY
    MY --- SC
    C -- impression --> PR
```

| Nœud | Configuration minimale |
|------|------------------------|
| Poste utilisateur | Navigateur récent (Chrome, Edge, Firefox), résolution ≥ 1280×720 ou tablette |
| Serveur d'application | Windows Server ou Linux, 4 vCPU, 8 Go RAM, ASP.NET Core Runtime 10 |
| Serveur de base de données | MySQL 8, 4 vCPU, 8 Go RAM, 100 Go SSD, sauvegarde quotidienne |
| Réseau | Réseau local de l'entreprise ; HTTPS entre le navigateur et le serveur |

En développement, les trois nœuds tournent sur le même poste (Visual Studio + MySQL local).

---

## 10. Estimation du coût (Use Case Points de Karner)

### Poids des acteurs (UAW)

| Acteur | Type | Poids |
|--------|------|-------|
| Employé de stock | complexe (interface graphique) | 3 |
| Chef de stock | complexe (interface graphique) | 3 |
| Service de vente | complexe (interface graphique) | 3 |
| Administrateur | complexe (interface graphique) | 3 |
| Fournisseur | moyen (échange par protocole / e-mail) | 2 |
| **UAW** | | **14** |

### Poids des cas d'utilisation (UUCW)

| Complexité | Poids | Nombre | Total |
|------------|-------|--------|-------|
| Simple | 5 | 15 | 75 |
| Moyen | 10 | 11 | 110 |
| Complexe | 15 | 3 | 45 |
| **UUCW** | | **29** | **230** |

**UUCP = UAW + UUCW = 14 + 230 = 244**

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
| E2 | Expérience du domaine (gestion de stock) | 0,5 | 2 | 1,0 |
| E3 | Expérience en programmation orientée objet | 1,0 | 3 | 3,0 |
| E4 | Compétence de l'analyste principal | 0,5 | 3 | 1,5 |
| E5 | Motivation de l'équipe | 1,0 | 4 | 4,0 |
| E6 | Stabilité des exigences | 2,0 | 3 | 6,0 |
| E7 | Personnel à temps partiel | -1,0 | 3 | -3,0 |
| E8 | Difficulté du langage de programmation | -1,0 | 2 | -2,0 |

EFactor = 15,0 → **ECF = 1,4 − 0,03 × 15,0 = 0,950**

### Résultat

**UCP = UUCP × TCF × ECF = 244 × 0,930 × 0,950 ≈ 215,6**

| Équipe | Heures / UCP | Effort total |
|--------|--------------|--------------|
| Expérimentée | 15 h | ≈ 3 234 h |
| Moyenne (valeur du cours) | 20 h | ≈ 4 311 h |
| Débutante | 25 h | ≈ 5 389 h |

Les valeurs des facteurs sont des hypothèses de l'équipe et sont à ajuster en séance. Pour une équipe étudiante, il faut ensuite réduire le périmètre par priorité : les cas d'utilisation de priorité **Haute** forment le produit minimum viable.

---

## 11. Planification, risques et maintenance

### Planification (Scrum)

Le projet suit Scrum avec des sprints de 2 semaines. Les dates sont indicatives et seront ajustées au calendrier du module.

```mermaid
gantt
    title Planification du projet
    dateFormat YYYY-MM-DD
    axisFormat %d/%m
    section Préparation
    Sprint 0 - cadrage, modèle UML, environnement    :s0, 2026-12-21, 7d
    section Développement
    Sprint 1 - authentification, produits, stock       :s1, after s0, 14d
    Sprint 2 - factures, bons de livraison, réclamations :s2, after s1, 14d
    Sprint 3 - réapprovisionnement, fournisseurs       :s3, after s2, 14d
    Sprint 4 - inventaire, tableau de bord, tests      :s4, after s3, 14d
    section Livraison
    Recette et déploiement                             :r, after s4, 5d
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
- **Adaptative** : mises à jour de .NET et de MySQL (versions LTS), adaptation à un nouveau serveur.
- **Perfective** : nouvelles fonctionnalités (envoi automatique des demandes par e-mail, codes-barres, export Excel).
- Le support est assuré par l'équipe pendant la durée du module. Une revue des dépendances NuGet est prévue à chaque sprint.

---

## 12. Ouvrir le modèle dans Enterprise Architect

Le modèle est fourni au format **XMI 2.1** (`modele/GestionStock.xml`), le format d'échange d'Enterprise Architect. Un fichier `.eap` est une base de données propre à EA : il se crée en une minute à partir du XMI.

1. Ouvrir Enterprise Architect.
2. **Créer un projet** : *File (ou Start) > New Project…*, choisir le type `.eap` et l'enregistrer sous `GestionStock.eap`. Avec EA 16 ou plus récent, le format par défaut est `.qea`, qui convient aussi.
3. Dans le **Project Browser**, sélectionner le nœud racine du modèle (*Model*).
4. Clic droit > **Import / Export** (ou ruban *Publish > Import XML*) > **Import Package from XMI/XML…**
5. Choisir `GestionStock.xml`, laisser cochés **Import Diagrams** et **Strip GUIDs** décoché, puis cliquer sur **Import**.
6. Le paquetage *Gestion de stock alimentaire* apparaît avec ses 7 sous-paquetages et 14 diagrammes.
7. Enregistrer, puis ajouter `GestionStock.eap` (ou `.qea`) au dépôt, dans le dossier `modele/`.

| Paquetage EA | Contenu | Diagrammes |
|--------------|---------|------------|
| 1. Processus métiers | 2 activités avec partitions | Processus de livraison, Processus de réapprovisionnement |
| 2. Exigences | 62 exigences (EF, ENF, RG, EA, EI) | 4 diagrammes d'exigences |
| 3. Cas d'utilisation | 6 acteurs, 29 cas d'utilisation, include / extend, réalisations vers les exigences | 4 diagrammes de cas d'utilisation |
| 4. Modèle du domaine | 17 classes, 7 énumérations, 22 associations | Diagramme de classes |
| 5. Conception détaillée | Page, services, repositories du module Produit | 1 diagramme de classes |
| 6. Architecture logicielle | 6 composants | Architecture 3-tiers |
| 7. Déploiement | Nœuds, environnements d'exécution, artefacts | Diagramme de déploiement |

Après l'import, les diagrammes peuvent demander quelques retouches de mise en page (*Layout > Diagram Layout* dans EA). La **matrice de traçabilité** cas d'utilisation / exigences s'obtient avec *Design > Package Matrix*, source `3. Cas d'utilisation`, cible `2. Exigences`, type *Realisation*.

---

## Structure du dépôt

```
GestionStock/
├── README.md                  ← ce document
├── modele/
│   ├── GestionStock.xml       ← modèle UML (XMI 2.1)
│   └── GestionStock.eap       ← projet Enterprise Architect (après import)
├── database/                  ← scripts SQL (Sprint 1)
└── src/                       ← solution .NET (Sprint 1)
```

Prochaine étape : le **Sprint 0** (Product Backlog en user stories, estimation, stratégie de branches Git, préparation du Sprint 1).

