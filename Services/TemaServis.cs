namespace MojaZarada.Services;

public static class TemaServis
{
    private const string Kljuc = "tema";

    public static string Trenutna => Preferences.Get(Kljuc, "sistem");

    public static void Postavi(string tema)
    {
        Preferences.Set(Kljuc, tema);
        Primeni();
    }

    public static void Primeni()
    {
        if (Application.Current is null)
            return;

        Application.Current.UserAppTheme = Trenutna switch
        {
            "svetla" => AppTheme.Light,
            "tamna" => AppTheme.Dark,
            _ => AppTheme.Unspecified   // prati sistem
        };
    }
}