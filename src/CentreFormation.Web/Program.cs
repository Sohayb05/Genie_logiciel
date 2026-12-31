using CentreFormation.Business;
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

CompteService.ConnectionString = connectionString;
FormationService.ConnectionString = connectionString;
SalleService.ConnectionString = connectionString;
SessionService.ConnectionString = connectionString;

builder.Services.AddRazorPages();
builder.Services.AddInterfaceEnFrancais();
builder.Services.AddSecurite();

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
