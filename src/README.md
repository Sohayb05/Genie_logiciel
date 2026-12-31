# Solution .NET

| Projet | Dépend de |
|--------|-----------|
| `CentreFormation.Web` | Business, Models |
| `CentreFormation.Business` | Models, MySql.Data |
| `CentreFormation.Models` | |
| `CentreFormation.Tests` | Business, Web |

Le code suit l'exemple du cours : la page crée le service avec `new`, et le service contient `ConnectionString`, `GetConnection()` et les requêtes SQL.

## Lancer l'application

1. Installer le SDK .NET 10 et démarrer MySQL 8.
2. Créer la base avec les scripts du dossier `database/` (T-03).
3. Créer `src/CentreFormation.Web/appsettings.Local.json` avec sa propre chaîne de connexion. Ce fichier est ignoré par Git : **ne jamais mettre un vrai mot de passe dans `appsettings.json`**, le dépôt est public.

   ```json
   {
     "ConnectionStrings": {
       "MySqlConnection": "Server=localhost;Port=3306;Database=centre_formation;User ID=VOTRE_UTILISATEUR;Password=VOTRE_MOT_DE_PASSE"
     }
   }
   ```

4. Accepter une fois le certificat de développement : `dotnet dev-certs https --trust`.
5. Depuis `src/`, lancer `dotnet run --project CentreFormation.Web`, puis ouvrir <https://localhost:7269>.

Dans Visual Studio 2026 ou VS Code, ouvrir `src/CentreFormation.sln`.

## Tests

Les tests des services utilisent une base séparée, `centre_formation_test`, **vidée avant chaque test**.

1. Créer la base : lancer `database/01-creation-tables.sql` après avoir remplacé `centre_formation` par `centre_formation_test` dans une copie du script.
2. Donner au compte MySQL de l'application les droits `SELECT, INSERT, UPDATE, DELETE` sur `centre_formation_test.*`.
3. Créer `src/CentreFormation.Tests/appsettings.Tests.Local.json`, comme celui de l'application, avec `Database=centre_formation_test`.
4. Depuis `src/`, lancer `dotnet test`.

Sans cette base, les tests des services sont ignorés et non réussis.
