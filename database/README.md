# Base de données

Scripts pour **MySQL 8**, à lancer dans l'ordre. Ils peuvent être relancés sans erreur.

| Script | Contenu |
|--------|---------|
| `01-creation-tables.sql` | Base `centre_formation`, tables, clés étrangères et contraintes |

```bash
mysql -u root -p < database/01-creation-tables.sql
```

Sous PowerShell, le signe `<` n'est pas accepté : ouvrir `mysql -u root -p` depuis la racine du dépôt, puis taper `source database/01-creation-tables.sql`.

## Compte MySQL de l'application

Éviter de connecter l'application avec `root`. Créer un compte limité à la base, avec son propre mot de passe :

```sql
CREATE USER 'centre_app'@'%' IDENTIFIED BY 'VOTRE_MOT_DE_PASSE';
GRANT SELECT, INSERT, UPDATE, DELETE ON centre_formation.* TO 'centre_app'@'%';
```

La chaîne de connexion se met dans `appsettings.Local.json`, voir [src/README.md](../src/README.md).
