using CentreFormation.Business;
using CentreFormation.Data;
using CentreFormation.Web.Configuration;
using CentreFormation.Web.Securite;

var builder = WebApplication.CreateBuilder(args);

// Réglages propres à chaque poste, dont la chaîne de connexion : ce fichier n'est jamais versionné.
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

string connectionString = builder.Configuration.GetConnectionString("CentreFormation") ?? "";
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Chaîne de connexion « CentreFormation » absente : créer appsettings.Local.json (voir src/README.md).");
}

builder.Services.AddRazorPages();
builder.Services.AddInterfaceEnFrancais();
builder.Services.AddSecurite();

// Données
builder.Services.AddScoped<IUtilisateurRepository>(_ => new UtilisateurRepositoryMySql(connectionString));
builder.Services.AddScoped<IFormationRepository>(_ => new FormationRepositoryMySql(connectionString));
builder.Services.AddScoped<ISalleRepository>(_ => new SalleRepositoryMySql(connectionString));
builder.Services.AddScoped<ISessionRepository>(_ => new SessionRepositoryMySql(connectionString));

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
