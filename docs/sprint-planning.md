# Sprint Planning : Gestion de stock alimentaire

Les fiches complètes des US sont dans [product-backlog.md](product-backlog.md).

## 1. Capacité de l'équipe

| Donnée | Valeur |
|--------|--------|
| Membres | 6 |
| Disponibilité | 5 h par semaine et par membre |
| Capacité brute d'un sprint de 2 semaines | 6 × 5 × 2 = 60 h |
| Réunions Scrum et revues de code (20 %, hypothèse) | 12 h |
| **Capacité nette** | **48 h**, soit 8 h par membre |
| Hypothèse de départ | environ 1,6 h par story point |
| **Engagement maximal** | **25 points** (environ 40 h), plus 8 h de tâches techniques et de marge |

Les 1,6 h par point sont une hypothèse, sans historique pour la confirmer. À la fin du Sprint 1, remplacer cette valeur par la vélocité réelle et ajuster les sprints suivants.

## 2. Vue d'ensemble

| Sprint | Dates | Thème | US | Points |
|--------|-------|-------|----|--------|
| 0 | 21/12/2026 au 27/12/2026 | Cadrage, modèle UML, environnement | aucune | 0 |
| 1 | 28/12/2026 au 10/01/2027 | Authentification, produits, stock | 8 | 25 |
| 2 | 11/01/2027 au 24/01/2027 | Factures, bons de livraison, réclamations | 7 | 24 |
| 3 | 25/01/2027 au 07/02/2027 | Réapprovisionnement, fournisseurs | 8 | 25 |
| 4 | 08/02/2027 au 21/02/2027 | Inventaire, tableau de bord, tests | 8 | 19 |
| **Total** | | | **31** | **93** |

Recette et déploiement : du 22/02/2027 au 26/02/2027.

**Choix de répartition**

- Toutes les US P0 sont terminées à la fin du Sprint 3 : le produit minimum viable existe avant le Sprint 4.
- Placer toutes les US d'authentification, de produits et de stock au Sprint 1 dépasserait la capacité. US-02, US-05 et US-08 passent au Sprint 3, US-07 et US-11 au Sprint 4.
- US-20 et US-25 (P1) passent du Sprint 2 au Sprint 4 pour la même raison. L'envoi d'une réclamation reste au Sprint 2.
- US-18 (clients) et US-27 (fournisseurs) sont P1, mais des US P0 en dépendent. Elles sont donc faites en début de sprint.
- Le Sprint 4 a moins de points, car il porte aussi les tests Selenium, la mesure de performance et la sauvegarde.
- En cas de retard, les US P2 (US-14, US-16, US-17) sont retirées en premier.

## 3. Sprint 0 : cadrage

- **Objectif :** l'équipe est prête à développer dès le premier jour du Sprint 1.
- **Dates :** 21/12/2026 au 27/12/2026 (1 semaine)
- **US retenues :** aucune
- **Total de points :** 0
- **Livrable démontrable :** backlog validé, modèle UML relu, solution .NET vide qui démarre sur chaque poste.

Travail à faire :

- [ ] Relire en équipe le Product Backlog et les hypothèses Q1 et Q2
- [ ] Faire valider le modèle UML par l'enseignant
- [ ] Estimer les US en équipe (Planning Poker)
- [ ] Choisir la stratégie de branches Git : une branche par fonctionnalité et des pull requests
- [ ] T-01 : installer l'environnement sur les 6 postes
- [ ] T-02 : créer la solution et ses 5 projets

Le README place `src/` au Sprint 1. Seul le squelette vide est avancé ici, au titre de l'environnement.

## 4. Sprint 1 : authentification, produits, stock

- **Objectif :** Un utilisateur se connecte selon son rôle, et le chef de stock gère les produits et leurs lots, périmés compris.
- **Dates :** 28/12/2026 au 10/01/2027 (2 semaines)
- **Total de points :** 25
- **Tâches techniques :** T-03, T-04, T-05
- **Livrable démontrable :** L'administrateur crée un compte de chef de stock. Le chef se connecte, change son mot de passe, ajoute un produit et deux lots, puis supprime le lot périmé, qui est archivé.

US retenues, dans l'ordre de réalisation :

| Ordre | US | Titre | Priorité | Points | Dépendances |
|-------|----|-------|----------|--------|-------------|
| 1 | US-01 | Se connecter à l'application | P0 | 5 | aucune |
| 2 | US-04 | Créer un compte utilisateur | P0 | 3 | US-01 |
| 3 | US-03 | Changer son mot de passe | P0 | 3 | US-01 |
| 4 | US-10 | Ajouter un produit | P0 | 3 | US-01 |
| 5 | US-06 | Consulter les produits disponibles | P0 | 3 | US-01 |
| 6 | US-12 | Ajouter une quantité par lot | P0 | 3 | US-10 |
| 7 | US-09 | Consulter les produits périmés | P0 | 2 | US-12 |
| 8 | US-13 | Supprimer un lot périmé avec archivage | P0 | 3 | US-09 |

## 5. Sprint 2 : factures, bons de livraison, réclamations

- **Objectif :** Le processus de livraison fonctionne de la facture à la sortie de stock.
- **Dates :** 11/01/2027 au 24/01/2027 (2 semaines)
- **Total de points :** 24
- **Tâches techniques :** T-03 (tables de facturation et de livraison)
- **Livrable démontrable :** Le service de vente crée une facture. Le chef la valide, génère et imprime le bon, l'employé confirme et le stock baisse en FEFO. Une seconde facture est rejetée avec une réclamation.

US retenues, dans l'ordre de réalisation :

| Ordre | US | Titre | Priorité | Points | Dépendances |
|-------|----|-------|----------|--------|-------------|
| 1 | US-18 | Gérer les clients | P1 | 2 | US-01 |
| 2 | US-19 | Générer une facture client | P0 | 8 | US-10, US-18 |
| 3 | US-21 | Vérifier une facture client | P0 | 3 | US-19 |
| 4 | US-22 | Générer le bon de livraison | P0 | 3 | US-21 |
| 5 | US-26 | Confirmer la livraison | P0 | 5 | US-12, US-22 |
| 6 | US-24 | Envoyer une réclamation | P1 | 2 | US-21 |
| 7 | US-23 | Imprimer le bon de livraison | P1 | 1 | US-22 |

## 6. Sprint 3 : réapprovisionnement, fournisseurs

- **Objectif :** Le chef de stock réapprovisionne les produits en rupture, et la gestion des comptes est complète.
- **Dates :** 25/01/2027 au 07/02/2027 (2 semaines)
- **Total de points :** 25
- **Tâches techniques :** T-03 (tables d'approvisionnement)
- **Livrable démontrable :** Un produit en rupture est commandé, le devis est enregistré et accepté, la livraison est réceptionnée et le stock remonte. Un compte est verrouillé après 5 échecs.

US retenues, dans l'ordre de réalisation :

| Ordre | US | Titre | Priorité | Points | Dépendances |
|-------|----|-------|----------|--------|-------------|
| 1 | US-27 | Gérer les fournisseurs | P1 | 2 | US-01 |
| 2 | US-08 | Consulter les ruptures de stock | P0 | 1 | US-06 |
| 3 | US-28 | Générer une demande d'approvisionnement | P0 | 8 | US-08, US-27 |
| 4 | US-29 | Enregistrer un devis fournisseur | P1 | 3 | US-28 |
| 5 | US-30 | Accepter ou refuser un devis | P1 | 2 | US-29 |
| 6 | US-31 | Réceptionner une livraison fournisseur | P1 | 5 | US-12, US-30 |
| 7 | US-02 | Verrouiller un compte après 5 échecs | P0 | 2 | US-01 |
| 8 | US-05 | Modifier ou désactiver un compte | P0 | 2 | US-04 |

## 7. Sprint 4 : inventaire, tableau de bord, tests

- **Objectif :** L'application est complète, testée et prête pour la recette.
- **Dates :** 08/02/2027 au 21/02/2027 (2 semaines)
- **Total de points :** 19
- **Tâches techniques :** T-03 (tables d'inventaire), T-06, T-07, T-08
- **Livrable démontrable :** Le chef ouvre son tableau de bord et l'historique, un employé imprime l'inventaire, le service de vente clôture une réclamation. Les tests Selenium passent.

US retenues, dans l'ordre de réalisation :

| Ordre | US | Titre | Priorité | Points | Dépendances |
|-------|----|-------|----------|--------|-------------|
| 1 | US-15 | Imprimer l'inventaire | P1 | 3 | US-06, US-12 |
| 2 | US-25 | Traiter une réclamation | P1 | 3 | US-24 |
| 3 | US-20 | Imprimer la facture | P1 | 2 | US-19 |
| 4 | US-07 | Rechercher et filtrer un produit | P1 | 2 | US-06 |
| 5 | US-11 | Modifier un produit | P1 | 2 | US-10 |
| 6 | US-16 | Consulter le tableau de bord | P2 | 3 | US-08, US-09, US-19 |
| 7 | US-17 | Consulter l'historique des mouvements | P2 | 2 | US-12, US-13, US-26 |
| 8 | US-14 | Gérer les catégories | P2 | 2 | US-01 |

## 8. Sprint Backlog détaillé du Sprint 1

| N° | US ou tâche | Travail | Heures | Responsable | État |
|----|-------------|---------|--------|-------------|------|
| 1 | T-03 | Script SQL : `utilisateur`, `categorie`, `produit`, `lot`, `mouvement_stock`, `produit_archive` | 3 | À définir | À faire |
| 2 | T-04 | Données initiales : un compte par rôle, catégories | 1 | À définir | À faire |
| 3 | T-05 | Mise en page Bootstrap 5, menu par rôle, HTTPS | 2 | À définir | À faire |
| 4 | US-01 | Page de connexion, cookie et pages d'accueil par rôle | 3 | À définir | À faire |
| 5 | US-01 | `ICompteService` : authentification et hachage | 2 | À définir | À faire |
| 6 | US-01 | `IUtilisateurRepository` : lecture par login | 1 | À définir | À faire |
| 7 | US-01 | Tests de connexion et d'accès par rôle | 2 | À définir | À faire |
| 8 | US-04 | Liste des comptes et formulaire de création | 2 | À définir | À faire |
| 9 | US-04 | Service et repository : création, login unique | 2 | À définir | À faire |
| 10 | US-04 | Tests de création | 1 | À définir | À faire |
| 11 | US-03 | Page de changement et redirection si expiré | 2 | À définir | À faire |
| 12 | US-03 | Service et repository : règle ENF03, date de changement | 2 | À définir | À faire |
| 13 | US-03 | Tests des règles et de l'expiration | 1 | À définir | À faire |
| 14 | US-10 | Formulaire d'ajout de produit | 2 | À définir | À faire |
| 15 | US-10 | `IProduitService` et `IProduitRepository` : ajout et contrôles | 2 | À définir | À faire |
| 16 | US-10 | Tests d'ajout | 1 | À définir | À faire |
| 17 | US-06 | Page `Produits/Index` paginée | 2 | À définir | À faire |
| 18 | US-06 | Service et repository : quantité par lots non périmés | 2 | À définir | À faire |
| 19 | US-06 | Tests du calcul de quantité | 1 | À définir | À faire |
| 20 | US-12 | Formulaire d'ajout de lot | 1 | À définir | À faire |
| 21 | US-12 | Service et repository : lot et mouvement en transaction | 3 | À définir | À faire |
| 22 | US-12 | Tests d'ajout de lot | 1 | À définir | À faire |
| 23 | US-09 | Page des lots périmés et proches | 1 | À définir | À faire |
| 24 | US-09 | Service et repository : RG02 et RG03 | 1 | À définir | À faire |
| 25 | US-09 | Tests des dates limites | 1 | À définir | À faire |
| 26 | US-13 | Confirmation, motif et suppression dans la page | 1 | À définir | À faire |
| 27 | US-13 | Service et repository : archivage en transaction | 2 | À définir | À faire |
| 28 | US-13 | Tests de suppression et d'archivage | 1 | À définir | À faire |
| | | **Total** | **46** | | |

| Bilan | Heures |
|-------|--------|
| User stories | 40 |
| Tâches techniques | 6 |
| **Total prévu** | **46** |
| Capacité nette | 48 |
| Marge | 2 |

**Points d'attention**

- La marge est de 2 h seulement et le sprint contient le Nouvel An. Si l'équipe prend du retard, US-13 est reportée en premier : aucune US des Sprints 2 et 3 n'en dépend. Elle irait au Sprint 4, qui a la charge la plus légère.
- T-03 et US-01 bloquent presque tout le reste : les terminer dans les 3 premiers jours.
- Ensuite, le travail peut se faire en parallèle : comptes (US-04, US-03) d'un côté, produits (US-10, US-06, US-12) de l'autre.
- Chaque membre a environ 8 h nettes : viser une à deux US ou parties d'US par personne.
