# Solution .NET

| Projet | Dépend de |
|--------|-----------|
| `CentreFormation.Web` | Business, Models |
| `CentreFormation.Business` | Data, Models |
| `CentreFormation.Data` | Models, MySql.Data |
| `CentreFormation.Models` | |
| `CentreFormation.Tests` | Business, Web |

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

Depuis `src/` : `dotnet test`.
