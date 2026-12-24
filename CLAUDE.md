# Règles du projet

Application web de gestion d'un **centre de formation** (projet universitaire de Génie Logiciel, équipe de 6).
L'ancien sujet, la gestion de stock, est abandonné : ignorer les issues #1 à #39.

## À lire avant de travailler

- `README.md` : cahier des charges (acteurs, exigences, architecture, modèle de données)
- `docs/product-backlog.md` : user stories, critères d'acceptation, Definition of Ready et Definition of Done
- `docs/sprint-planning.md` : sprints, tâches et heures
- `docs/analyse/` : processus BPMN, exigences, cas d'utilisation

Ces documents sont la source de vérité. **N'invente aucune fonctionnalité.** Si une information manque ou se contredit, pose la question. Les hypothèses H1 à H7 du backlog ne sont pas encore validées par l'enseignant.

## Travailler sur une issue

1. Prendre une issue assignée à la personne qui te lance, dans le sprint en cours. Ne pas toucher à celles des autres.
2. Vérifier que ses dépendances sont terminées.
3. La passer en « In progress » dans le GitHub Project, si tu y as accès. Sinon, demander à la personne de le faire.
4. Créer une branche depuis `main` à jour : `feature/us-06-planifier-session`, `fix/...` ou `docs/...`.
5. Respecter tous les critères d'acceptation de l'issue et la Definition of Done.
6. Ouvrir une pull request avec `Closes #<numéro>` dans la description.

Ne jamais pousser directement sur `main`. Ne pas fusionner sa propre pull request : un autre membre la relit.

## Architecture

C# / .NET 10, ASP.NET Core Razor Pages, MySQL 8, Bootstrap 5, MSTest, Selenium. La solution est dans `src/` et les scripts SQL dans `database/` (créés par T-02 et T-03).

| Projet | Rôle |
|--------|------|
| `CentreFormation.Web` | Razor Pages et PageModel, sans SQL ni règle de gestion |
| `CentreFormation.Business` | Services avec interface (`ISessionService`, `SessionService`) et règles RG |
| `CentreFormation.Data` | Repositories ADO.NET (`ISessionRepository`, `SessionRepositoryMySql`) |
| `CentreFormation.Models` | Entités et énumérations |
| `CentreFormation.Tests` | Tests MSTest et Selenium |

- Une page appelle un service, et un service appelle un repository. Ne jamais sauter une couche.
- Utiliser **ADO.NET avec MySql.Data**, pas Entity Framework.
- Enregistrer les services et les repositories dans `Program.cs` (injection de dépendances).

## Règles de code

- Toutes les requêtes SQL sont paramétrées (ENF05).
- Les mots de passe sont hachés et salés (ENF04).
- Chaque page exige une connexion et le bon rôle, sauf la connexion, la création de compte et le catalogue (ENF01, ENF02).
- Un stagiaire ne voit que ses données, un formateur que ses sessions (ENF03).
- L'interface et les messages d'erreur sont en français, sans détail technique (ENF12).
- Chaque règle de gestion ajoutée a un test unitaire, dont un cas d'erreur.
- Le code doit s'ouvrir dans Visual Studio 2026 et dans VS Code.

## À ne pas faire

- Mettre un mot de passe, un jeton ou une chaîne de connexion réelle dans le dépôt : **il est public**.
- Modifier `modele/CentreFormation.eap` ou `.xml` à la main : ces fichiers sont générés ailleurs. Signaler le changement nécessaire dans la pull request.
- Changer les exigences, les points, les sprints ou les responsables sans l'accord de l'équipe.

## Rédaction

Documents, issues, commits et pull requests sont en français simple. Dire clairement ce qui a été testé et ce qui ne l'a pas été.
