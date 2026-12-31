# Base de données

Scripts pour **MySQL 8**, à lancer dans l'ordre. Ils peuvent être relancés sans erreur.

| Script | Contenu |
|--------|---------|
| `01-creation-tables.sql` | Base `centre_formation`, tables, clés étrangères et contraintes |
| `02-donnees-test.sql` | Données fictives : un compte par rôle, des formations et des salles |

```bash
mysql -u root -p < database/01-creation-tables.sql
mysql -u root -p < database/02-donnees-test.sql
```

Sous PowerShell, le signe `<` n'est pas accepté : ouvrir `mysql -u root -p` depuis la racine du dépôt, puis taper `source database/01-creation-tables.sql` et `source database/02-donnees-test.sql`.

## Compte MySQL de l'application

Éviter de connecter l'application avec `root`. Créer un compte limité à la base, avec son propre mot de passe :

```sql
CREATE USER 'centre_app'@'%' IDENTIFIED BY 'VOTRE_MOT_DE_PASSE';
GRANT SELECT, INSERT, UPDATE, DELETE ON centre_formation.* TO 'centre_app'@'%';
```

La chaîne de connexion se met dans `appsettings.Local.json`, voir [src/README.md](../src/README.md).

## Comptes de test

| E-mail | Rôle |
|--------|------|
| `admin@exemple.test` | Administrateur |
| `responsable@exemple.test` | Responsable pédagogique |
| `agent@exemple.test` | Agent administratif |
| `formateur@exemple.test` | Formateur |
| `stagiaire@exemple.test` | Stagiaire |

Leur mot de passe commun n'est pas écrit ici, car le dépôt est public : le demander à l'équipe.
