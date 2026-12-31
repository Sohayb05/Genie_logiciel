using System.Globalization;
using System.Security.Cryptography;

namespace CentreFormation.Models;

/// <summary>
/// Hachage salé des mots de passe (ENF04), avec PBKDF2-SHA256.
/// Format stocké : iterations.sel.empreinte (sel et empreinte en Base64).
/// </summary>
public static class HachageMotDePasse
{
    private const int Iterations = 600_000;
    private const int TailleSel = 16;
    private const int TailleEmpreinte = 32;

    public static string Hacher(string motDePasse)
    {
        byte[] sel = RandomNumberGenerator.GetBytes(TailleSel);
        byte[] empreinte = Calculer(motDePasse, sel, Iterations, TailleEmpreinte);
        return string.Join('.',
            Iterations.ToString(CultureInfo.InvariantCulture),
            Convert.ToBase64String(sel),
            Convert.ToBase64String(empreinte));
    }

    /// <summary>Renvoie false si le mot de passe est faux ou si le hash stocké est illisible.</summary>
    public static bool Verifier(string motDePasse, string hash)
    {
        string[] parties = hash.Split('.');
        if (parties.Length != 3
            || !int.TryParse(parties[0], NumberStyles.None, CultureInfo.InvariantCulture, out int iterations)
            || iterations < 1)
        {
            return false;
        }

        try
        {
            byte[] sel = Convert.FromBase64String(parties[1]);
            byte[] attendue = Convert.FromBase64String(parties[2]);
            if (attendue.Length != TailleEmpreinte)
            {
                return false;
            }

            byte[] calculee = Calculer(motDePasse, sel, iterations, TailleEmpreinte);
            return CryptographicOperations.FixedTimeEquals(calculee, attendue);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    private static byte[] Calculer(string motDePasse, byte[] sel, int iterations, int taille) =>
        Rfc2898DeriveBytes.Pbkdf2(motDePasse, sel, iterations, HashAlgorithmName.SHA256, taille);
}
