using System.Globalization;
using System.Security.Cryptography;

namespace MojaZarada.Services;

public static class KorisnikServis
{
    private const int Iteracije = 100_000;

    public static bool ImaNalog => Preferences.ContainsKey("email");
    public static bool JeUlogovan => ImaNalog && Preferences.Get("ulogovan", false);
    public static string Ime => Preferences.Get("ime", "");
    public static string Email => Preferences.Get("email", "");

    public static decimal PocetnoStanje =>
        decimal.Parse(Preferences.Get("pocetno", "0"), CultureInfo.InvariantCulture);

    public static void Registruj(string ime, string email, string lozinka, decimal pocetnoStanje)
    {
        var so = RandomNumberGenerator.GetBytes(16);
        Preferences.Set("ime", ime);
        Preferences.Set("email", email.Trim().ToLowerInvariant());
        Preferences.Set("so", Convert.ToBase64String(so));
        Preferences.Set("hash", Hash(lozinka, so));
        Preferences.Set("pocetno", pocetnoStanje.ToString(CultureInfo.InvariantCulture));
        Preferences.Set("ulogovan", true);
    }

    public static bool Prijavi(string email, string lozinka)
    {
        if (!ImaNalog || email.Trim().ToLowerInvariant() != Email)
            return false;

        var so = Convert.FromBase64String(Preferences.Get("so", ""));
        if (Hash(lozinka, so) != Preferences.Get("hash", ""))
            return false;

        Preferences.Set("ulogovan", true);
        return true;
    }

    public static void Odjavi() => Preferences.Set("ulogovan", false);

    private static string Hash(string lozinka, byte[] so) =>
        Convert.ToBase64String(
            Rfc2898DeriveBytes.Pbkdf2(lozinka, so, Iteracije, HashAlgorithmName.SHA256, 32));
}