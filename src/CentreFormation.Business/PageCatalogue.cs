using CentreFormation.Models;

namespace CentreFormation.Business;

/// <summary>Une page du catalogue des sessions publiées.</summary>
public record PageCatalogue(List<Session> Sessions, int Numero, int NombrePages);
