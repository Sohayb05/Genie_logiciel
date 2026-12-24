# Product Backlog : Gestion de stock alimentaire

Source : `README.md` du projet (cahier des charges). Les codes UC, EF, ENF et RG renvoient à ce document.

## 1. Vision du produit

Pour une société de produits alimentaires qui traite encore ses livraisons avec des factures papier,
l'application web dématérialise la vérification des factures, les bons de livraison et le réapprovisionnement.
Elle montre en temps réel les produits disponibles, en rupture et périmés, et trace chaque mouvement avec son auteur.

## 2. Epics

| Epic | Objectif | UC | US | Points |
|------|----------|----|----|--------|
| Authentification et comptes | Réserver l'accès à des comptes personnels avec des rôles | UC01, UC02, UC03 | 5 | 15 |
| Gestion du stock | Connaître et tenir à jour l'état du stock, par lots | UC04, UC05, UC06, UC07, UC08, UC09, UC10, UC11, UC12, UC13, UC14, UC28, UC29 | 12 | 29 |
| Livraison et facturation | Vérifier les factures, livrer et traiter les réclamations | UC15, UC16, UC17, UC18, UC19, UC20, UC21, UC22, UC27 | 9 | 29 |
| Réapprovisionnement | Commander aux fournisseurs et réceptionner les livraisons | UC23, UC24, UC25, UC26 | 5 | 20 |
| **Total** | | **29 UC** | **31** | **93** |

## 3. Tableau récapitulatif

| ID | Titre | Epic | UC | Priorité | Points | Sprint | Dépendances |
|----|-------|------|----|----------|--------|--------|-------------|
| US-01 | Se connecter à l'application | Authentification et comptes | UC01 | P0 | 5 | 1 | aucune |
| US-02 | Verrouiller un compte après 5 échecs | Authentification et comptes | UC01 | P0 | 2 | 3 | US-01 |
| US-03 | Changer son mot de passe | Authentification et comptes | UC02 | P0 | 3 | 1 | US-01 |
| US-04 | Créer un compte utilisateur | Authentification et comptes | UC03 | P0 | 3 | 1 | US-01 |
| US-05 | Modifier ou désactiver un compte | Authentification et comptes | UC03 | P0 | 2 | 3 | US-04 |
| US-06 | Consulter les produits disponibles | Gestion du stock | UC04 | P0 | 3 | 1 | US-01 |
| US-07 | Rechercher et filtrer un produit | Gestion du stock | UC05 | P1 | 2 | 4 | US-06 |
| US-08 | Consulter les ruptures de stock | Gestion du stock | UC06 | P0 | 1 | 3 | US-06 |
| US-09 | Consulter les produits périmés | Gestion du stock | UC07 | P0 | 2 | 1 | US-12 |
| US-10 | Ajouter un produit | Gestion du stock | UC09 | P0 | 3 | 1 | US-01 |
| US-11 | Modifier un produit | Gestion du stock | UC10 | P1 | 2 | 4 | US-10 |
| US-12 | Ajouter une quantité par lot | Gestion du stock | UC11 | P0 | 3 | 1 | US-10 |
| US-13 | Supprimer un lot périmé avec archivage | Gestion du stock | UC12, UC13 | P0 | 3 | 1 | US-09 |
| US-14 | Gérer les catégories | Gestion du stock | UC14 | P2 | 2 | 4 | US-01 |
| US-15 | Imprimer l'inventaire | Gestion du stock | UC08 | P1 | 3 | 4 | US-06, US-12 |
| US-16 | Consulter le tableau de bord | Gestion du stock | UC28 | P2 | 3 | 4 | US-08, US-09, US-19 |
| US-17 | Consulter l'historique des mouvements | Gestion du stock | UC29 | P2 | 2 | 4 | US-12, US-13, US-26 |
| US-18 | Gérer les clients | Livraison et facturation | UC27 | P1 | 2 | 2 | US-01 |
| US-19 | Générer une facture client | Livraison et facturation | UC15 | P0 | 8 | 2 | US-10, US-18 |
| US-20 | Imprimer la facture | Livraison et facturation | UC16 | P1 | 2 | 4 | US-19 |
| US-21 | Vérifier une facture client | Livraison et facturation | UC17 | P0 | 3 | 2 | US-19 |
| US-22 | Générer le bon de livraison | Livraison et facturation | UC18 | P0 | 3 | 2 | US-21 |
| US-23 | Imprimer le bon de livraison | Livraison et facturation | UC19 | P1 | 1 | 2 | US-22 |
| US-24 | Envoyer une réclamation | Livraison et facturation | UC20 | P1 | 2 | 2 | US-21 |
| US-25 | Traiter une réclamation | Livraison et facturation | UC21 | P1 | 3 | 4 | US-24 |
| US-26 | Confirmer la livraison | Livraison et facturation | UC22 | P0 | 5 | 2 | US-12, US-22 |
| US-27 | Gérer les fournisseurs | Réapprovisionnement | UC26 | P1 | 2 | 3 | US-01 |
| US-28 | Générer une demande d'approvisionnement | Réapprovisionnement | UC23 | P0 | 8 | 3 | US-08, US-27 |
| US-29 | Enregistrer un devis fournisseur | Réapprovisionnement | UC24 | P1 | 3 | 3 | US-28 |
| US-30 | Accepter ou refuser un devis | Réapprovisionnement | UC24 | P1 | 2 | 3 | US-29 |
| US-31 | Réceptionner une livraison fournisseur | Réapprovisionnement | UC25 | P1 | 5 | 3 | US-12, US-30 |

| Priorité | US | Points |
|----------|----|--------|
| P0 (Must) | 16 | 57 |
| P1 (Should) | 12 | 29 |
| P2 (Could) | 3 | 7 |

Les priorités viennent du README : Haute = P0, Moyenne = P1, Basse = P2. Les story points sont une première estimation, à confirmer en équipe au Planning Poker.

## 4. Fiches des user stories

## Epic : Authentification et comptes

### US-01 : Se connecter à l'application
**En tant qu**'utilisateur, **je veux** me connecter avec mon login et mon mot de passe **afin d**'accéder uniquement aux fonctions de mon rôle.
- Epic : Authentification et comptes
- Cas d'utilisation et exigences liés : UC01, EF01, ENF01, ENF02, ENF04
- Priorité : P0 (Must)
- Story points : 5
- Sprint : 1
- Dépendances : aucune
- Critères d'acceptation :
  - **Étant donné** un compte actif, **quand** je saisis un login et un mot de passe corrects, **alors** ma session s'ouvre et j'arrive sur la page d'accueil de mon rôle (Q1)
  - **Étant donné** un login ou un mot de passe incorrect, **quand** je valide le formulaire, **alors** un message d'erreur s'affiche, sans préciser lequel des deux est faux, et aucune session n'est ouverte
  - **Étant donné** un visiteur non connecté, **quand** il ouvre une page autre que la page de connexion, **alors** il est redirigé vers la page de connexion
  - **Étant donné** un utilisateur connecté, **quand** il ouvre une page réservée à un autre rôle, **alors** l'accès est refusé
- Tâches techniques :
  - Pages (présentation) : page de connexion, page d'accueil par rôle, authentification par cookie, autorisation par rôle
  - Service (métier) : `ICompteService.Authentifier`, hachage salé PBKDF2 ou BCrypt
  - Data en ADO.NET (données) : `IUtilisateurRepository.GetByLogin` avec requête paramétrée
  - Base MySQL : table `utilisateur`, un compte de test par rôle
  - Tests : connexion réussie, mauvais mot de passe, compte inactif, accès interdit

### US-02 : Verrouiller un compte après 5 échecs
**En tant qu**'utilisateur, **je veux** que mon compte soit verrouillé après 5 échecs de connexion consécutifs **afin d**'empêcher un tiers de deviner mon mot de passe.
- Epic : Authentification et comptes
- Cas d'utilisation et exigences liés : UC01, ENF06
- Priorité : P0 (Must)
- Story points : 2
- Sprint : 3
- Dépendances : US-01
- Critères d'acceptation :
  - **Étant donné** un compte actif avec 4 échecs consécutifs, **quand** une 5e tentative échoue, **alors** le compte est verrouillé et un message l'indique
  - **Étant donné** un compte verrouillé, **quand** le bon mot de passe est saisi, **alors** la connexion est refusée
  - **Étant donné** un compte avec moins de 5 échecs, **quand** la connexion réussit, **alors** le compteur d'échecs revient à 0
- Tâches techniques :
  - Pages (présentation) : message de compte verrouillé sur la page de connexion
  - Service (métier) : compteur d'échecs et verrouillage dans `ICompteService`
  - Data en ADO.NET (données) : mise à jour du compteur dans `IUtilisateurRepository`
  - Base MySQL : colonne `nb_echecs_connexion` de `utilisateur`
  - Tests : 4 échecs, 5 échecs, remise à zéro

### US-03 : Changer son mot de passe
**En tant qu**'utilisateur, **je veux** changer mon mot de passe **afin de** garder mon compte protégé.
- Epic : Authentification et comptes
- Cas d'utilisation et exigences liés : UC02, ENF03, ENF04, ENF05
- Priorité : P0 (Must)
- Story points : 3
- Sprint : 1
- Dépendances : US-01
- Critères d'acceptation :
  - **Étant donné** un utilisateur connecté, **quand** il saisit un nouveau mot de passe d'au moins 8 caractères, avec des caractères alphabétiques et non alphabétiques, **alors** le mot de passe est enregistré haché et la date de changement est mise à jour
  - **Étant donné** un nouveau mot de passe trop court ou uniquement alphabétique, **quand** le formulaire est validé, **alors** le changement est refusé et la règle à respecter est affichée
  - **Étant donné** un chef de stock dont le mot de passe a plus de 30 jours, **quand** il se connecte, **alors** il est redirigé vers le changement de mot de passe (Q2)
- Tâches techniques :
  - Pages (présentation) : page de changement de mot de passe, redirection si expiré
  - Service (métier) : règle ENF03 et `DoitChangerMotDePasse` dans `ICompteService`
  - Data en ADO.NET (données) : mise à jour du hash et de la date dans `IUtilisateurRepository`
  - Base MySQL : colonnes `mot_de_passe_hash` et `date_changement_mdp`
  - Tests : mots de passe valides et invalides, expiration à 30 jours

### US-04 : Créer un compte utilisateur
**En tant qu**'administrateur, **je veux** créer un compte et lui attribuer un rôle **afin de** donner à chaque personne un accès personnel adapté à son travail.
- Epic : Authentification et comptes
- Cas d'utilisation et exigences liés : UC03, EF02, ENF02, ENF03, ENF04
- Priorité : P0 (Must)
- Story points : 3
- Sprint : 1
- Dépendances : US-01
- Critères d'acceptation :
  - **Étant donné** un administrateur connecté, **quand** il saisit un login, un e-mail, un mot de passe conforme et un rôle, **alors** le compte est créé actif et apparaît dans la liste des comptes
  - **Étant donné** un login déjà utilisé, **quand** il valide le formulaire, **alors** la création est refusée avec un message clair
  - **Étant donné** un utilisateur qui n'est pas administrateur, **quand** il ouvre la gestion des comptes, **alors** l'accès est refusé
- Tâches techniques :
  - Pages (présentation) : liste des comptes et formulaire de création
  - Service (métier) : création et contrôles dans `ICompteService`
  - Data en ADO.NET (données) : `GetAll` et `Insert` dans `IUtilisateurRepository`
  - Base MySQL : unicité du login dans `utilisateur`
  - Tests : création valide, login en double, accès refusé

### US-05 : Modifier ou désactiver un compte
**En tant qu**'administrateur, **je veux** modifier un compte, changer son rôle ou le désactiver **afin de** garder les accès à jour quand l'équipe change.
- Epic : Authentification et comptes
- Cas d'utilisation et exigences liés : UC03, EF02, ENF02
- Priorité : P0 (Must)
- Story points : 2
- Sprint : 3
- Dépendances : US-04
- Critères d'acceptation :
  - **Étant donné** un compte existant, **quand** l'administrateur change son rôle et enregistre, **alors** le nouveau rôle s'applique à la prochaine connexion
  - **Étant donné** un compte désactivé, **quand** son propriétaire tente de se connecter, **alors** la connexion est refusée
  - **Étant donné** un formulaire de modification avec un champ obligatoire vide, **quand** l'administrateur enregistre, **alors** la modification est refusée et le champ en erreur est signalé
- Tâches techniques :
  - Pages (présentation) : formulaire de modification, bouton de désactivation avec confirmation
  - Service (métier) : modification et désactivation dans `ICompteService`, déverrouillage selon Q3
  - Data en ADO.NET (données) : `Update` dans `IUtilisateurRepository`
  - Base MySQL : colonnes `role` et `actif`
  - Tests : changement de rôle, compte désactivé, champ vide

## Epic : Gestion du stock

### US-06 : Consulter les produits disponibles
**En tant qu**'employé de stock, **je veux** voir la liste paginée des produits avec leur quantité disponible **afin de** connaître l'état du stock en temps réel.
- Epic : Gestion du stock
- Cas d'utilisation et exigences liés : UC04, EF03, ENF09
- Priorité : P0 (Must)
- Story points : 3
- Sprint : 1
- Dépendances : US-01
- Critères d'acceptation :
  - **Étant donné** des produits en stock, **quand** j'ouvre la liste, **alors** je vois chaque produit avec sa quantité, égale à la somme de ses lots non périmés
  - **Étant donné** un produit dont tous les lots sont périmés, **quand** j'ouvre la liste, **alors** sa quantité disponible est 0
  - **Étant donné** aucun produit enregistré, **quand** j'ouvre la liste, **alors** un message indique qu'aucun produit n'est disponible
  - **Étant donné** une base de données inaccessible, **quand** j'ouvre la liste, **alors** un message d'erreur clair s'affiche, sans détail technique
- Tâches techniques :
  - Pages (présentation) : page `Produits/Index` paginée (`ProduitsIndexModel`)
  - Service (métier) : `IProduitService.GetProduits`
  - Data en ADO.NET (données) : `IProduitRepository.GetAll` avec somme des lots non périmés
  - Base MySQL : tables `produit`, `lot`, `categorie`
  - Tests : calcul de la quantité, liste vide, lots périmés exclus

### US-07 : Rechercher et filtrer un produit
**En tant qu**'employé de stock, **je veux** rechercher un produit par nom ou référence et filtrer par catégorie **afin de** le trouver rapidement.
- Epic : Gestion du stock
- Cas d'utilisation et exigences liés : UC05, EF03
- Priorité : P1 (Should)
- Story points : 2
- Sprint : 4
- Dépendances : US-06
- Critères d'acceptation :
  - **Étant donné** la liste des produits, **quand** je saisis une partie du nom ou de la référence, **alors** seuls les produits correspondants s'affichent
  - **Étant donné** la liste des produits, **quand** je choisis une catégorie, **alors** seuls les produits de cette catégorie s'affichent
  - **Étant donné** une recherche sans résultat, **quand** je la lance, **alors** un message indique qu'aucun produit ne correspond
- Tâches techniques :
  - Pages (présentation) : champ de recherche et liste des catégories sur `Produits/Index`
  - Service (métier) : critères de recherche dans `IProduitService.GetProduits`
  - Data en ADO.NET (données) : clause `WHERE` paramétrée dans `IProduitRepository`
  - Base MySQL : index sur `nom` et `reference`
  - Tests : recherche par nom, par référence, par catégorie, sans résultat

### US-08 : Consulter les ruptures de stock
**En tant qu**'employé de stock, **je veux** voir les produits en rupture **afin de** signaler ce qu'il faut réapprovisionner.
- Epic : Gestion du stock
- Cas d'utilisation et exigences liés : UC06, EF04, RG01
- Priorité : P0 (Must)
- Story points : 1
- Sprint : 3
- Dépendances : US-06
- Critères d'acceptation :
  - **Étant donné** un produit dont la quantité disponible est inférieure ou égale au seuil d'alerte, **quand** j'ouvre la liste des ruptures, **alors** ce produit apparaît avec sa quantité et son seuil
  - **Étant donné** un produit dont la quantité dépasse le seuil, **quand** j'ouvre la liste des ruptures, **alors** ce produit n'apparaît pas
  - **Étant donné** aucun produit en rupture, **quand** j'ouvre la liste, **alors** un message indique qu'il n'y a aucune rupture
- Tâches techniques :
  - Pages (présentation) : page des ruptures
  - Service (métier) : `IProduitService.GetRuptures` (RG01)
  - Data en ADO.NET (données) : réutilise le calcul de quantité de `IProduitRepository`
  - Base MySQL : colonne `seuil_alerte` de `produit`
  - Tests : quantité inférieure, égale et supérieure au seuil

### US-09 : Consulter les produits périmés
**En tant qu**'employé de stock, **je veux** voir les lots périmés et ceux qui périment dans les 7 jours **afin d**'éviter de livrer un produit impropre.
- Epic : Gestion du stock
- Cas d'utilisation et exigences liés : UC07, EF05, RG02, RG03
- Priorité : P0 (Must)
- Story points : 2
- Sprint : 1
- Dépendances : US-12
- Critères d'acceptation :
  - **Étant donné** un lot dont la date de péremption est antérieure à aujourd'hui, **quand** j'ouvre la liste, **alors** il apparaît comme périmé
  - **Étant donné** un lot qui périme dans les 7 jours, **quand** j'ouvre la liste, **alors** il apparaît comme proche de la péremption
  - **Étant donné** aucun lot concerné, **quand** j'ouvre la liste, **alors** un message indique qu'aucun lot n'est périmé ou proche de l'être
- Tâches techniques :
  - Pages (présentation) : page des lots périmés et proches de la péremption
  - Service (métier) : `IProduitService.GetLotsPerimes` (RG02, RG03)
  - Data en ADO.NET (données) : lecture des lots par date dans `IProduitRepository`
  - Base MySQL : colonne `date_peremption` de `lot`
  - Tests : dates limites : hier, aujourd'hui, J+7, J+8

### US-10 : Ajouter un produit
**En tant que** chef de stock, **je veux** enregistrer un nouveau produit **afin de** pouvoir le suivre en stock.
- Epic : Gestion du stock
- Cas d'utilisation et exigences liés : UC09, EF06, RG07, RG11
- Priorité : P0 (Must)
- Story points : 3
- Sprint : 1
- Dépendances : US-01
- Critères d'acceptation :
  - **Étant donné** un chef de stock connecté, **quand** il saisit la référence, le nom, la catégorie, le prix et le seuil d'alerte, **alors** le produit apparaît dans la liste
  - **Étant donné** un prix négatif ou un champ obligatoire vide, **quand** il valide, **alors** l'ajout est refusé et le champ en erreur est signalé
  - **Étant donné** une référence déjà utilisée, **quand** il valide, **alors** l'ajout est refusé avec un message clair
  - **Étant donné** un employé de stock, **quand** il ouvre le formulaire d'ajout, **alors** l'accès est refusé
- Tâches techniques :
  - Pages (présentation) : formulaire d'ajout de produit
  - Service (métier) : `IProduitService.AjouterProduit` avec contrôles RG07 et RG11
  - Data en ADO.NET (données) : `IProduitRepository.Insert`
  - Base MySQL : unicité de `reference`, catégories initiales dans le script SQL
  - Tests : ajout valide, prix négatif, référence en double

### US-11 : Modifier un produit
**En tant que** chef de stock, **je veux** modifier les informations d'un produit **afin de** garder des données exactes.
- Epic : Gestion du stock
- Cas d'utilisation et exigences liés : UC10, EF06, RG11
- Priorité : P1 (Should)
- Story points : 2
- Sprint : 4
- Dépendances : US-10
- Critères d'acceptation :
  - **Étant donné** un produit existant, **quand** le chef modifie son prix ou son seuil et enregistre, **alors** les nouvelles valeurs s'affichent dans la liste
  - **Étant donné** un prix négatif, **quand** le chef enregistre, **alors** la modification est refusée et l'ancienne valeur est conservée
- Tâches techniques :
  - Pages (présentation) : formulaire de modification
  - Service (métier) : modification avec contrôle RG11 dans `IProduitService`
  - Data en ADO.NET (données) : `GetById` et `Update` dans `IProduitRepository`
  - Base MySQL : table `produit`
  - Tests : modification valide, prix négatif

### US-12 : Ajouter une quantité par lot
**En tant que** chef de stock, **je veux** ajouter une quantité à un produit sous forme de lot **afin de** mettre le stock à jour avec la bonne date de péremption.
- Epic : Gestion du stock
- Cas d'utilisation et exigences liés : UC11, EF07, ENF11, RG07, RG11
- Priorité : P0 (Must)
- Story points : 3
- Sprint : 1
- Dépendances : US-10
- Critères d'acceptation :
  - **Étant donné** un produit existant, **quand** le chef saisit un numéro de lot, une quantité et une date de péremption, **alors** le lot est créé et la quantité disponible augmente
  - **Étant donné** un lot créé, **quand** l'enregistrement se termine, **alors** un mouvement « Entrée » est journalisé avec la date et l'utilisateur
  - **Étant donné** une quantité nulle, négative ou non entière, **quand** le chef valide, **alors** l'ajout est refusé et aucun mouvement n'est créé
- Tâches techniques :
  - Pages (présentation) : formulaire d'ajout de lot depuis la fiche produit
  - Service (métier) : `IProduitService.AjouterQuantite`
  - Data en ADO.NET (données) : `IProduitRepository.InsertLot` et mouvement dans une même transaction
  - Base MySQL : tables `lot` et `mouvement_stock`
  - Tests : ajout valide, quantité invalide, mouvement créé

### US-13 : Supprimer un lot périmé avec archivage
**En tant que** chef de stock, **je veux** supprimer un lot périmé et l'archiver automatiquement **afin de** retirer du stock les produits impropres tout en gardant une trace.
- Epic : Gestion du stock
- Cas d'utilisation et exigences liés : UC12, UC13, EF08, ENF10, ENF11, RG02, RG07
- Priorité : P0 (Must)
- Story points : 3
- Sprint : 1
- Dépendances : US-09
- Critères d'acceptation :
  - **Étant donné** un lot périmé, **quand** le chef saisit un motif et confirme la suppression, **alors** le lot n'apparaît plus dans le stock, une ligne d'archive et un mouvement « Suppression » existent
  - **Étant donné** la demande de confirmation affichée, **quand** le chef annule, **alors** aucune donnée n'est modifiée
  - **Étant donné** un lot non périmé, **quand** une suppression est demandée, **alors** elle est refusée (RG02)
- Tâches techniques :
  - Pages (présentation) : bouton *Supprimer*, confirmation et motif sur la liste des périmés
  - Service (métier) : `IProduitService.SupprimerLotPerime`
  - Data en ADO.NET (données) : `IProduitRepository.ArchiverLot` en transaction
  - Base MySQL : tables `produit_archive`, `mouvement_stock`, `lot`
  - Tests : lot périmé, lot non périmé, annulation si une requête échoue

### US-14 : Gérer les catégories
**En tant que** chef de stock, **je veux** créer, modifier et supprimer des catégories **afin de** classer les produits.
- Epic : Gestion du stock
- Cas d'utilisation et exigences liés : UC14, EF19
- Priorité : P2 (Could)
- Story points : 2
- Sprint : 4
- Dépendances : US-01
- Critères d'acceptation :
  - **Étant donné** un libellé valide, **quand** le chef enregistre une catégorie, **alors** elle est proposée dans le formulaire produit
  - **Étant donné** un libellé vide, **quand** le chef enregistre, **alors** l'enregistrement est refusé
  - **Étant donné** une catégorie utilisée par un produit, **quand** le chef la supprime, **alors** la suppression est refusée avec un message clair
- Tâches techniques :
  - Pages (présentation) : page de gestion des catégories
  - Service (métier) : `ICategorieService`
  - Data en ADO.NET (données) : `ICategorieRepository`
  - Base MySQL : table `categorie`
  - Tests : création, libellé vide, suppression refusée

### US-15 : Imprimer l'inventaire
**En tant qu**'employé de stock, **je veux** imprimer l'état du stock à une date donnée **afin de** l'archiver.
- Epic : Gestion du stock
- Cas d'utilisation et exigences liés : UC08, EF18, ENF12
- Priorité : P1 (Should)
- Story points : 3
- Sprint : 4
- Dépendances : US-06, US-12
- Critères d'acceptation :
  - **Étant donné** des produits en stock, **quand** je lance l'impression, **alors** un document A4 daté liste les produits et leurs quantités (Q6)
  - **Étant donné** un stock vide, **quand** je lance l'impression, **alors** un message indique qu'il n'y a rien à imprimer
- Tâches techniques :
  - Pages (présentation) : page d'inventaire avec mise en page A4
  - Service (métier) : `IInventaireService`
  - Data en ADO.NET (données) : `IInventaireRepository`
  - Base MySQL : tables `inventaire` et `ligne_inventaire` (sans saisie de comptage)
  - Tests : contenu de l'inventaire, stock vide

### US-16 : Consulter le tableau de bord
**En tant que** chef de stock, **je veux** voir le nombre de ruptures, de lots périmés et de factures en attente **afin de** repérer tout de suite ce qui demande une action.
- Epic : Gestion du stock
- Cas d'utilisation et exigences liés : UC28, EF21, RG01, RG02
- Priorité : P2 (Could)
- Story points : 3
- Sprint : 4
- Dépendances : US-08, US-09, US-19
- Critères d'acceptation :
  - **Étant donné** des ruptures, des lots périmés et des factures en attente, **quand** le chef ouvre le tableau de bord, **alors** les trois nombres correspondent aux listes de l'application
  - **Étant donné** aucune alerte, **quand** le chef ouvre le tableau de bord, **alors** les indicateurs affichent 0
  - **Étant donné** un employé de stock, **quand** il ouvre le tableau de bord du chef, **alors** l'accès est refusé
- Tâches techniques :
  - Pages (présentation) : page tableau de bord avec indicateurs
  - Service (métier) : `ITableauBordService`
  - Data en ADO.NET (données) : requêtes de comptage dans `ITableauBordRepository`
  - Base MySQL : lecture de `produit`, `lot` et `facture`
  - Tests : exactitude des trois nombres, valeurs à 0

### US-17 : Consulter l'historique des mouvements
**En tant que** chef de stock, **je veux** consulter le journal des mouvements de stock **afin de** savoir qui a fait quoi et quand.
- Epic : Gestion du stock
- Cas d'utilisation et exigences liés : UC29, EF20, ENF11
- Priorité : P2 (Could)
- Story points : 2
- Sprint : 4
- Dépendances : US-12, US-13, US-26
- Critères d'acceptation :
  - **Étant donné** des mouvements enregistrés, **quand** le chef ouvre l'historique, **alors** il voit la date, le type, le produit, la quantité et l'utilisateur de chacun
  - **Étant donné** aucun mouvement, **quand** le chef ouvre l'historique, **alors** un message indique que l'historique est vide
  - **Étant donné** un employé de stock, **quand** il ouvre l'historique, **alors** l'accès est refusé
- Tâches techniques :
  - Pages (présentation) : page d'historique
  - Service (métier) : `IMouvementService`
  - Data en ADO.NET (données) : lecture dans `IMouvementRepository`
  - Base MySQL : table `mouvement_stock`
  - Tests : contenu des lignes, historique vide

## Epic : Livraison et facturation

### US-18 : Gérer les clients
**En tant que** service de vente, **je veux** créer, modifier et supprimer des clients **afin de** les choisir lors de la facturation.
- Epic : Livraison et facturation
- Cas d'utilisation et exigences liés : UC27, EF19
- Priorité : P1 (Should)
- Story points : 2
- Sprint : 2
- Dépendances : US-01
- Critères d'acceptation :
  - **Étant donné** un nom et des coordonnées valides, **quand** j'enregistre un client, **alors** il est proposé lors de la création d'une facture
  - **Étant donné** un nom vide, **quand** j'enregistre, **alors** l'enregistrement est refusé
  - **Étant donné** un client lié à une facture, **quand** je le supprime, **alors** la suppression est refusée avec un message clair
- Tâches techniques :
  - Pages (présentation) : liste et formulaire des clients
  - Service (métier) : `IClientService`
  - Data en ADO.NET (données) : `IClientRepository`
  - Base MySQL : table `client`
  - Tests : création, nom vide, suppression refusée

### US-19 : Générer une facture client
**En tant que** service de vente, **je veux** créer une facture avec un client et des lignes de produits **afin d**'enregistrer la vente et permettre sa vérification.
- Epic : Livraison et facturation
- Cas d'utilisation et exigences liés : UC15, EF09, RG11, RG12
- Priorité : P0 (Must)
- Story points : 8
- Sprint : 2
- Dépendances : US-10, US-18
- Critères d'acceptation :
  - **Étant donné** un client et des produits existants, **quand** j'ajoute des lignes et j'enregistre, **alors** la facture est créée au statut « En attente » avec un numéro
  - **Étant donné** plusieurs lignes, **quand** j'enregistre, **alors** le montant total est la somme des quantités × prix unitaires (RG12)
  - **Étant donné** une facture sans ligne ou avec une quantité nulle ou négative, **quand** j'enregistre, **alors** l'enregistrement est refusé et l'erreur est signalée
- Tâches techniques :
  - Pages (présentation) : liste des factures, formulaire avec lignes dynamiques
  - Service (métier) : `IFactureService`, calcul RG12 et contrôle RG11
  - Data en ADO.NET (données) : `IFactureRepository`, facture et lignes dans une transaction
  - Base MySQL : tables `facture` et `ligne_facture`
  - Tests : calcul du montant, facture vide, quantité invalide

### US-20 : Imprimer la facture
**En tant que** service de vente, **je veux** imprimer une facture **afin de** la remettre au client.
- Epic : Livraison et facturation
- Cas d'utilisation et exigences liés : UC16, EF09, ENF12
- Priorité : P1 (Should)
- Story points : 2
- Sprint : 4
- Dépendances : US-19
- Critères d'acceptation :
  - **Étant donné** une facture enregistrée, **quand** je lance l'impression, **alors** un document A4 affiche le numéro, la date, le client, les lignes et le montant
  - **Étant donné** une facture inexistante, **quand** j'ouvre son adresse d'impression, **alors** un message « facture introuvable » s'affiche
- Tâches techniques :
  - Pages (présentation) : page de facture au format A4
  - Service (métier) : lecture de la facture complète dans `IFactureService`
  - Data en ADO.NET (données) : `GetById` avec lignes dans `IFactureRepository`
  - Base MySQL : tables `facture`, `ligne_facture` et `client`
  - Tests : contenu imprimé, facture introuvable

### US-21 : Vérifier une facture client
**En tant que** chef de stock, **je veux** comparer la facture papier à celle du service de vente, puis la valider ou la rejeter **afin de** ne livrer que des factures authentiques.
- Epic : Livraison et facturation
- Cas d'utilisation et exigences liés : UC17, EF10, RG04
- Priorité : P0 (Must)
- Story points : 3
- Sprint : 2
- Dépendances : US-19
- Critères d'acceptation :
  - **Étant donné** une facture « En attente » identique à la facture papier (numéro, client, lignes et montant), **quand** le chef la valide, **alors** elle passe au statut « Validée »
  - **Étant donné** une facture dont les données diffèrent, **quand** le chef la rejette, **alors** elle passe au statut « Rejetée »
  - **Étant donné** un numéro introuvable, **quand** le chef lance la recherche, **alors** un message « facture introuvable » s'affiche et aucune donnée n'est modifiée
- Tâches techniques :
  - Pages (présentation) : recherche par numéro, détail, boutons *Valider* et *Rejeter*
  - Service (métier) : transitions de statut dans `IFactureService`
  - Data en ADO.NET (données) : `GetByNumero` et mise à jour du statut dans `IFactureRepository`
  - Base MySQL : colonne `statut` de `facture`
  - Tests : validation, rejet, numéro introuvable, facture déjà traitée

### US-22 : Générer le bon de livraison
**En tant que** chef de stock, **je veux** générer un bon de livraison à partir d'une facture validée **afin d**'assurer la traçabilité de la livraison.
- Epic : Livraison et facturation
- Cas d'utilisation et exigences liés : UC18, EF11, RG05
- Priorité : P0 (Must)
- Story points : 3
- Sprint : 2
- Dépendances : US-21
- Critères d'acceptation :
  - **Étant donné** une facture « Validée » sans bon, **quand** le chef génère le bon, **alors** un bon numéroté est créé au statut « Générée »
  - **Étant donné** une facture qui a déjà un bon, **quand** le chef tente d'en générer un autre, **alors** l'opération est refusée (RG05)
  - **Étant donné** une facture non validée, **quand** une génération est demandée, **alors** l'opération est refusée
- Tâches techniques :
  - Pages (présentation) : bouton *Générer le bon* et page du bon
  - Service (métier) : `ILivraisonService` avec RG05
  - Data en ADO.NET (données) : `ILivraisonRepository`
  - Base MySQL : table `bon_livraison`, `facture_id` unique
  - Tests : génération valide, doublon, facture non validée

### US-23 : Imprimer le bon de livraison
**En tant que** chef de stock, **je veux** imprimer le bon de livraison **afin de** le remettre à l'employé qui prépare les produits.
- Epic : Livraison et facturation
- Cas d'utilisation et exigences liés : UC19, EF11, ENF12
- Priorité : P1 (Should)
- Story points : 1
- Sprint : 2
- Dépendances : US-22
- Critères d'acceptation :
  - **Étant donné** un bon de livraison généré, **quand** le chef lance l'impression, **alors** un document A4 affiche le numéro du bon, la facture, le client et les produits
  - **Étant donné** un bon inexistant, **quand** son adresse d'impression est ouverte, **alors** un message « bon introuvable » s'affiche
- Tâches techniques :
  - Pages (présentation) : page du bon au format A4
  - Service (métier) : lecture du bon dans `ILivraisonService`
  - Data en ADO.NET (données) : `GetById` dans `ILivraisonRepository`
  - Base MySQL : tables `bon_livraison` et `ligne_facture`
  - Tests : contenu imprimé, bon introuvable

### US-24 : Envoyer une réclamation
**En tant que** chef de stock, **je veux** envoyer une réclamation sur une facture rejetée **afin de** prévenir le service de vente du problème.
- Epic : Livraison et facturation
- Cas d'utilisation et exigences liés : UC20, EF13, RG08
- Priorité : P1 (Should)
- Story points : 2
- Sprint : 2
- Dépendances : US-21
- Critères d'acceptation :
  - **Étant donné** une facture « Rejetée », **quand** le chef saisit un motif et envoie, **alors** une réclamation « Ouverte » liée à la facture est visible par le service de vente
  - **Étant donné** un motif vide, **quand** le chef envoie, **alors** l'envoi est refusé
  - **Étant donné** une facture non rejetée, **quand** une réclamation est demandée, **alors** elle est refusée (RG08)
- Tâches techniques :
  - Pages (présentation) : formulaire de réclamation et liste en lecture pour le service de vente
  - Service (métier) : `IReclamationService` avec RG08
  - Data en ADO.NET (données) : `IReclamationRepository`
  - Base MySQL : table `reclamation`
  - Tests : envoi valide, motif vide, facture non rejetée

### US-25 : Traiter une réclamation
**En tant que** service de vente, **je veux** consulter une réclamation, y répondre et la clôturer **afin de** résoudre le problème signalé par le chef de stock.
- Epic : Livraison et facturation
- Cas d'utilisation et exigences liés : UC21, EF14
- Priorité : P1 (Should)
- Story points : 3
- Sprint : 4
- Dépendances : US-24
- Critères d'acceptation :
  - **Étant donné** une réclamation « Ouverte », **quand** je commence à la traiter, **alors** elle passe au statut « En cours »
  - **Étant donné** une réclamation « En cours », **quand** je saisis une réponse et je clôture, **alors** elle passe au statut « Traitée » et la réponse est enregistrée
  - **Étant donné** une réponse vide, **quand** je clôture, **alors** la clôture est refusée
- Tâches techniques :
  - Pages (présentation) : détail et formulaire de réponse
  - Service (métier) : transitions de statut dans `IReclamationService`
  - Data en ADO.NET (données) : mise à jour dans `IReclamationRepository`
  - Base MySQL : colonnes `reponse` et `statut`
  - Tests : passage par chaque statut, réponse vide

### US-26 : Confirmer la livraison
**En tant qu**'employé de stock, **je veux** confirmer la livraison d'un bon **afin de** sortir automatiquement les quantités du stock.
- Epic : Livraison et facturation
- Cas d'utilisation et exigences liés : UC22, EF12, ENF11, RG06
- Priorité : P0 (Must)
- Story points : 5
- Sprint : 2
- Dépendances : US-12, US-22
- Critères d'acceptation :
  - **Étant donné** un bon « Générée » et un stock suffisant, **quand** je confirme, **alors** le bon passe à « Livrée », les quantités sortent du stock et des mouvements « Sortie » sont journalisés
  - **Étant donné** plusieurs lots non périmés d'un produit, **quand** je confirme, **alors** le lot qui expire le plus tôt est consommé en premier et les lots périmés sont ignorés (RG06)
  - **Étant donné** un stock non périmé insuffisant, **quand** je confirme, **alors** la livraison est refusée et aucune quantité n'est modifiée (Q5)
- Tâches techniques :
  - Pages (présentation) : liste des bons à livrer et bouton *Confirmer*
  - Service (métier) : algorithme FEFO dans `ILivraisonService`
  - Data en ADO.NET (données) : sorties, mouvements et statut dans une même transaction
  - Base MySQL : tables `lot`, `mouvement_stock` et `bon_livraison`
  - Tests : FEFO sur plusieurs lots, lot périmé ignoré, stock insuffisant, bon déjà livré

## Epic : Réapprovisionnement

### US-27 : Gérer les fournisseurs
**En tant que** chef de stock, **je veux** créer, modifier et supprimer des fournisseurs **afin de** pouvoir leur adresser des demandes.
- Epic : Réapprovisionnement
- Cas d'utilisation et exigences liés : UC26, EF19
- Priorité : P1 (Should)
- Story points : 2
- Sprint : 3
- Dépendances : US-01
- Critères d'acceptation :
  - **Étant donné** une raison sociale et des coordonnées valides, **quand** le chef enregistre un fournisseur, **alors** il est proposé dans les demandes d'approvisionnement
  - **Étant donné** une raison sociale vide, **quand** le chef enregistre, **alors** l'enregistrement est refusé
  - **Étant donné** un fournisseur lié à une demande, **quand** le chef le supprime, **alors** la suppression est refusée avec un message clair
- Tâches techniques :
  - Pages (présentation) : liste et formulaire des fournisseurs
  - Service (métier) : `IFournisseurService`
  - Data en ADO.NET (données) : `IFournisseurRepository`
  - Base MySQL : table `fournisseur`
  - Tests : création, champ vide, suppression refusée

### US-28 : Générer une demande d'approvisionnement
**En tant que** chef de stock, **je veux** préparer une demande à partir des produits en rupture **afin de** commander à temps auprès d'un fournisseur.
- Epic : Réapprovisionnement
- Cas d'utilisation et exigences liés : UC23, EF15, RG01, RG07, RG09
- Priorité : P0 (Must)
- Story points : 8
- Sprint : 3
- Dépendances : US-08, US-27
- Critères d'acceptation :
  - **Étant donné** des produits en rupture, **quand** le chef crée une demande, **alors** ces produits sont proposés avec une quantité suggérée modifiable (Q4)
  - **Étant donné** un fournisseur choisi et au moins une quantité supérieure à 0, **quand** le chef enregistre, **alors** la demande est au statut « Envoyée » et le document à envoyer est produit
  - **Étant donné** aucune ligne avec une quantité supérieure à 0, **quand** le chef enregistre, **alors** l'enregistrement est refusé (RG09)
- Tâches techniques :
  - Pages (présentation) : formulaire prérempli et document de demande
  - Service (métier) : `IApprovisionnementService` avec RG09
  - Data en ADO.NET (données) : `IDemandeRepository`, demande et lignes dans une transaction
  - Base MySQL : tables `demande_approvisionnement` et `ligne_demande`
  - Tests : proposition des ruptures, demande vide, demande valide

### US-29 : Enregistrer un devis fournisseur
**En tant que** chef de stock, **je veux** enregistrer le devis reçu pour une demande **afin de** pouvoir l'analyser.
- Epic : Réapprovisionnement
- Cas d'utilisation et exigences liés : UC24, EF16, RG11
- Priorité : P1 (Should)
- Story points : 3
- Sprint : 3
- Dépendances : US-28
- Critères d'acceptation :
  - **Étant donné** une demande « Envoyée », **quand** le chef saisit le numéro, la date, le montant et la date de livraison prévue, **alors** le devis est au statut « Reçu » et la demande passe à « Devis reçu »
  - **Étant donné** un montant négatif ou un champ obligatoire vide, **quand** le chef enregistre, **alors** l'enregistrement est refusé
- Tâches techniques :
  - Pages (présentation) : formulaire de devis depuis la demande
  - Service (métier) : enregistrement dans `IApprovisionnementService`
  - Data en ADO.NET (données) : `IDevisRepository`
  - Base MySQL : table `devis`
  - Tests : devis valide, montant négatif

### US-30 : Accepter ou refuser un devis
**En tant que** chef de stock, **je veux** accepter ou refuser un devis **afin d**'engager ou clôturer la commande.
- Epic : Réapprovisionnement
- Cas d'utilisation et exigences liés : UC24, EF16
- Priorité : P1 (Should)
- Story points : 2
- Sprint : 3
- Dépendances : US-29
- Critères d'acceptation :
  - **Étant donné** un devis « Reçu », **quand** le chef l'accepte, **alors** le devis passe à « Accepté » et la demande à « Acceptée »
  - **Étant donné** un devis « Reçu », **quand** le chef le refuse, **alors** le devis passe à « Refusé » et la demande est clôturée au statut « Refusée »
  - **Étant donné** un devis déjà accepté ou refusé, **quand** une nouvelle décision est envoyée, **alors** elle est refusée
- Tâches techniques :
  - Pages (présentation) : boutons *Accepter* et *Refuser* avec confirmation
  - Service (métier) : transitions de statut dans `IApprovisionnementService`
  - Data en ADO.NET (données) : mise à jour du devis et de la demande dans une transaction
  - Base MySQL : colonnes `statut` de `devis` et `demande_approvisionnement`
  - Tests : acceptation, refus, double décision

### US-31 : Réceptionner une livraison fournisseur
**En tant que** chef de stock, **je veux** contrôler et enregistrer une livraison reçue **afin de** mettre les produits en stock avec leurs lots.
- Epic : Réapprovisionnement
- Cas d'utilisation et exigences liés : UC25, EF17, ENF11, RG10, RG11
- Priorité : P1 (Should)
- Story points : 5
- Sprint : 3
- Dépendances : US-12, US-30
- Critères d'acceptation :
  - **Étant donné** une demande « Acceptée », **quand** le chef saisit pour chaque produit la quantité reçue, le numéro de lot et la date de péremption, **alors** un lot est créé par produit, le stock augmente et la demande passe à « Livrée »
  - **Étant donné** une demande qui n'est pas « Acceptée », **quand** une réception est demandée, **alors** elle est refusée
  - **Étant donné** une quantité invalide sur une ligne, **quand** le chef valide, **alors** la réception est refusée et aucun lot n'est créé
- Tâches techniques :
  - Pages (présentation) : formulaire de réception par ligne de demande
  - Service (métier) : `IApprovisionnementService`, réutilise l'ajout de lot de US-12
  - Data en ADO.NET (données) : lots, mouvements et statut dans une même transaction
  - Base MySQL : `demande_id` de `lot`, `mouvement_stock`
  - Tests : un lot par produit, demande non acceptée, annulation si une ligne est invalide

## 5. Tâches techniques transverses

Ce ne sont pas des user stories : elles n'ont pas de story points et sont comptées en heures dans les sprints.

| ID | Tâche | Exigences | Sprint |
|----|-------|-----------|--------|
| T-01 | Installer l'environnement (.NET 10, MySQL 8, IDE, Git) sur chaque poste | EI01, EI03, EI05, EI06 | 0 |
| T-02 | Créer la solution : Web, Business, Data, Models, Tests, avec injection de dépendances | EA01 à EA06, EI02 | 0 |
| T-03 | Créer le script SQL, complété à chaque sprint avec les tables nécessaires | EA05 | 1, 2, 3, 4 |
| T-04 | Créer les données initiales : un compte par rôle et des catégories | EF02, EF19 | 1 |
| T-05 | Créer la mise en page commune Bootstrap 5, en français, et forcer HTTPS | ENF08, ENF14, ENF15, EI04 | 1 |
| T-06 | Automatiser la sauvegarde quotidienne avec mysqldump | ENF13 | 4 |
| T-07 | Mesurer l'affichage de la page d'accueil avec 1 000 produits (moins de 2 s) | ENF09 | 4 |
| T-08 | Écrire les tests Selenium des deux processus métiers | EI07 | 4 |

ENF07 (requêtes paramétrées) s'applique à toutes les US et figure dans la Definition of Done.

## 6. Definition of Ready

Une US peut entrer dans un sprint si :

- [ ] elle suit le format « En tant que, je veux, afin de » et cite ses UC et exigences ;
- [ ] ses critères d'acceptation sont écrits, dont au moins un cas d'erreur ;
- [ ] elle est estimée par l'équipe et vaut 8 points au maximum ;
- [ ] ses dépendances sont terminées ou planifiées plus tôt dans le même sprint ;
- [ ] les questions ouvertes qui la concernent (section 8) ont une réponse ;
- [ ] ses tâches techniques sont identifiées.

## 7. Definition of Done

Une US est terminée si :

- [ ] tous ses critères d'acceptation sont vérifiés ;
- [ ] le code respecte les 3 couches : la page appelle un service, le service appelle un repository ;
- [ ] toutes les requêtes SQL sont paramétrées (ENF07) ;
- [ ] les pages exigent une connexion et le bon rôle (ENF01, ENF02) ;
- [ ] les tests unitaires MSTest du service passent ;
- [ ] l'interface est en français, avec des messages d'erreur clairs, et utilisable sur PC et tablette (ENF08, ENF14) ;
- [ ] le script SQL versionné est à jour ;
- [ ] la pull request est relue par un autre membre et fusionnée ;
- [ ] la fonction est démontrable en Sprint Review.

## 8. Décisions et questions ouvertes

### Décisions prises

| Sujet | Décision |
|-------|----------|
| UC17 et RG08 : numéro de facture introuvable | Message d'erreur seul. Le rejet et la réclamation concernent uniquement une facture existante mais différente. L'alternatif 2a de UC17 est à corriger dans le README. |
| Inventaire | Impression seule (UC08). Le comptage physique (`quantiteComptee`, `Ecart()`, mouvement « Ajustement ») est hors périmètre. |

### Hypothèses retenues

Le README ne tranche pas ces points. Les hypothèses ci-dessous sont retenues pour avancer et peuvent être revues avant le sprint concerné. Seule Q4 reste ouverte.

| N° | Manque ou contradiction dans le README | Hypothèse retenue | US | À revoir avant |
|----|----------------------------------------|----------------------|----|-------|
| Q1 | UC01 redirige chaque rôle vers son tableau de bord, mais UC28 le réserve au chef de stock et arrive au Sprint 4 | Page d'accueil simple par rôle au Sprint 1, tableau de bord du chef au Sprint 4 | US-01, US-16 | Sprint 1 |
| Q2 | ENF05 impose le changement tous les 30 jours au chef de stock seulement, UC01 semble viser tout le monde | Chef de stock seulement | US-03 | Sprint 1 |
| Q3 | Rien ne dit comment un compte verrouillé est déverrouillé | L'administrateur le déverrouille en modifiant le compte | US-02, US-05 | Sprint 3 |
| Q4 | La formule de la quantité suggérée n'est pas définie | Aucune : une formule est à fournir | US-28 | Sprint 3 |
| Q5 | Rien n'est prévu si le stock est insuffisant à la livraison | Livraison refusée en entier, sans sortie partielle | US-26 | Sprint 2 |
| Q6 | EF18 parle d'un inventaire « à une date donnée » | État du stock au moment de l'impression, avec la date affichée | US-15 | Sprint 4 |

### Hors périmètre, car absent des cas d'utilisation

- Déconnexion : le README n'en parle pas. À ajouter à UC01 si l'équipe la veut.
- Archivage d'un produit entier (`estArchive`) : seul l'archivage d'un lot est décrit.
- Annulation d'un bon de livraison et demande en « Brouillon » : ces statuts existent dans le modèle, mais aucun UC ne les utilise.
- Envoi automatique des demandes par e-mail, codes-barres, export Excel : évolutions futures d'après le README.

## 9. Matrice de couverture UC -> US

| UC | Cas d'utilisation | US | Couvert |
|----|-------------------|----|---------|
| UC01 | S'authentifier | US-01, US-02 | Oui |
| UC02 | Changer son mot de passe | US-03 | Oui |
| UC03 | Gérer les comptes utilisateurs | US-04, US-05 | Oui |
| UC04 | Consulter les produits disponibles | US-06 | Oui |
| UC05 | Rechercher / filtrer un produit | US-07 | Oui |
| UC06 | Consulter les ruptures de stock | US-08 | Oui |
| UC07 | Consulter les produits périmés | US-09 | Oui |
| UC08 | Imprimer l'inventaire | US-15 | Oui |
| UC09 | Ajouter un produit | US-10 | Oui |
| UC10 | Modifier un produit | US-11 | Oui |
| UC11 | Ajouter une quantité (lot) | US-12 | Oui |
| UC12 | Supprimer un produit périmé | US-13 | Oui |
| UC13 | Archiver le produit supprimé | US-13 | Oui |
| UC14 | Gérer les catégories | US-14 | Oui |
| UC15 | Générer la facture client | US-19 | Oui |
| UC16 | Imprimer la facture | US-20 | Oui |
| UC17 | Vérifier une facture client | US-21 | Oui |
| UC18 | Générer le bon de livraison | US-22 | Oui |
| UC19 | Imprimer le bon de livraison | US-23 | Oui |
| UC20 | Envoyer une réclamation | US-24 | Oui |
| UC21 | Traiter une réclamation | US-25 | Oui |
| UC22 | Confirmer la livraison | US-26 | Oui |
| UC23 | Générer une demande d'approvisionnement | US-28 | Oui |
| UC24 | Enregistrer et valider un devis | US-29, US-30 | Oui |
| UC25 | Réceptionner une livraison fournisseur | US-31 | Oui |
| UC26 | Gérer les fournisseurs | US-27 | Oui |
| UC27 | Gérer les clients | US-18 | Oui |
| UC28 | Consulter le tableau de bord | US-16 | Oui |
| UC29 | Consulter l'historique des mouvements | US-17 | Oui |

**Résultat : 29 UC couverts sur 29, 0 non couvert.**
