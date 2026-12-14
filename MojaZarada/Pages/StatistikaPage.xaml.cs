using System.Globalization;
using MojaZarada.Services;

namespace MojaZarada.Pages;

public class MesecniRed
{
    public string Mesec { get; set; } = "";
    public string Zarada { get; set; } = "";
    public string Troskovi { get; set; } = "";
    public string Ostalo { get; set; } = "";
    public Color Boja { get; set; } = Colors.Gray;
}

public partial class StatistikaPage : ContentPage
{
    private readonly BazaPodataka _baza;
    private static readonly CultureInfo Format = new("de-DE");
    private static readonly string[] Meseci =
    {
        "Jan", "Feb", "Mar", "Apr", "Maj", "Jun",
        "Jul", "Avg", "Sep", "Okt", "Nov", "Dec"
    };

    public StatistikaPage(BazaPodataka baza)
    {
        InitializeComponent();
        _baza = baza;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await OsveziAsync();
    }

    private static string Novac(decimal iznos) => iznos.ToString("N0", Format);

    private async Task OsveziAsync()
    {
        var dani = await _baza.DohvatiRadneDaneAsync();
        var troskovi = await _baza.DohvatiTroskoveAsync();

        // zarada i troškovi po mesecima: ključ je (godina, mesec)
        var zaradaPoMesecu = dani
            .GroupBy(d => (d.Datum.Year, d.Datum.Month))
            .ToDictionary(g => g.Key, g => g.Sum(d => d.Zarada));
        var troskoviPoMesecu = troskovi
            .GroupBy(t => (t.Datum.Year, t.Datum.Month))
            .ToDictionary(g => g.Key, g => g.Sum(t => t.Iznos));

        var kljucevi = zaradaPoMesecu.Keys
            .Union(troskoviPoMesecu.Keys)
            .OrderByDescending(k => k.Year)
            .ThenByDescending(k => k.Month)
            .ToList();

        var redovi = kljucevi.Select(k =>
        {
            var z = zaradaPoMesecu.GetValueOrDefault(k);
            var t = troskoviPoMesecu.GetValueOrDefault(k);
            return new MesecniRed
            {
                Mesec = $"{Meseci[k.Month - 1]} {k.Year % 100:00}",
                Zarada = Novac(z),
                Troskovi = Novac(t),
                Ostalo = Novac(z - t),
                Boja = z - t >= 0 ? Color.FromArgb("#6d3fd1") : Color.FromArgb("#b4461b")
            };
        }).ToList();

        BindableLayout.SetItemsSource(TabelaMeseci, redovi);

        int brojMeseci = kljucevi.Count;
        decimal prosekZ = brojMeseci == 0 ? 0 : zaradaPoMesecu.Values.Sum() / brojMeseci;
        decimal prosekT = brojMeseci == 0 ? 0 : troskoviPoMesecu.Values.Sum() / brojMeseci;

        ProsekZaradaLabel.Text = Novac(prosekZ);
        ProsekTroskoviLabel.Text = Novac(prosekT);
        ProsekOstaloLabel.Text = $"{Novac(prosekZ - prosekT)} RSD";
        NapomenaLabel.Text = brojMeseci == 0
            ? ""
            : $"Prosek se računa iz meseci koji imaju unose ({brojMeseci}).";
    }
}