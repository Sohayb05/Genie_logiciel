using CentreFormation.Business;
using CentreFormation.Data;
using CentreFormation.Web.Configuration;
using CentreFormation.Web.Securite;

var builder = WebApplication.CreateBuilder(args);

// Réglages propres à chaque poste, dont la chaîne de connexion : ce fichier n'est jamais versionné.
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

// Connexion MySQL
var connectionString = builder.Configuration.GetConnectionString("MySqlConnection");
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException(
        "Chaîne de connexion « MySqlConnection » absente : créer appsettings.Local.json (voir src/README.md).");
}

BaseDonnees.ConnectionString = connectionString;

builder.Services.AddRazorPages();
builder.Services.AddInterfaceEnFrancais();
builder.Services.AddSecurite();

// Données
builder.Services.AddScoped<IUtilisateurRepository, UtilisateurRepositoryMySql>();
builder.Services.AddScoped<IFormationRepository, FormationRepositoryMySql>();
builder.Services.AddScoped<ISalleRepository, SalleRepositoryMySql>();
builder.Services.AddScoped<ISessionRepository, SessionRepositoryMySql>();

// Métier
builder.Services.AddScoped<ICompteService, CompteService>();
builder.Services.AddScoped<IFormationService, FormationService>();
builder.Services.AddScoped<ISalleService, SalleService>();
builder.Services.AddScoped<ISessionService, SessionService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/Error", "?code={0}");
app.UseHttpsRedirection();
app.UseRequestLocalization();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets().AllowAnonymous();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
