using System.ComponentModel.DataAnnotations;
using CentreFormation.Models;

namespace CentreFormation.Web.Pages.Administrateur.Comptes;

public class CompteFormulaire
{
    [Display(Name = "Nom")]
    [Required(ErrorMessage = "Saisissez le nom.")]
    public string Nom { get; set; } = "";

    [Display(Name = "Prénom")]
    [Required(ErrorMessage = "Saisissez le prénom.")]
    public string Prenom { get; set; } = "";

    [Display(Name = "Adresse e-mail")]
    [Required(ErrorMessage = "Saisissez l'adresse e-mail.")]
    public string Email { get; set; } = "";

    [Display(Name = "Rôle")]
    [Required(ErrorMessage = "Choisissez un rôle.")]
    public Role? Role { get; set; }

    public Utilisateur VersUtilisateur(int id = 0) => new()
    {
        Id = id,
        Nom = Nom,
        Prenom = Prenom,
        Email = Email,
        Role = Role!.Value
    };
}

public class CreationCompteFormulaire : CompteFormulaire
{
    [Display(Name = "Mot de passe")]
    [Required(ErrorMessage = "Saisissez un mot de passe.")]
    [DataType(DataType.Password)]
    public string MotDePasse { get; set; } = "";
}
