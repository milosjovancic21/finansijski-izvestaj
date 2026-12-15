using System.Globalization;
using MojaZarada.Services;


namespace MojaZarada.Pages;

public class Stavka
{
    public DateTime Datum { get; set; }
    public string Naslov { get; set; } = "";
    public string Podnaslov { get; set; } = "";
    public string Iznos { get; set; } = "";
    public Color Boja { get; set; } = Colors.Gray;
}

public partial class PregledPage : ContentPage
{
    private readonly BazaPodataka _baza;
    private static readonly CultureInfo Format = new("de-DE");
    private static readonly string[] Meseci =
    {
        "Januar", "Februar", "Mart", "April", "Maj", "Jun",
        "Jul", "Avgust", "Septembar", "Oktobar", "Novembar", "Decembar"
    };
    private async void OnPodesavanjaClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("podesavanja");
    }

    private async void OnSviUnosiClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("sviunosi");
    }


    public PregledPage(BazaPodataka baza)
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
        var danas = DateTime.Today;
        bool UOvomMesecu(DateTime d) => d.Year == danas.Year && d.Month == danas.Month;

        var sviDani = await _baza.DohvatiRadneDaneAsync();
        var sviTroskovi = await _baza.DohvatiTroskoveAsync();
        var dani = sviDani.Where(d => UOvomMesecu(d.Datum)).ToList();
        var troskovi = sviTroskovi.Where(t => UOvomMesecu(t.Datum)).ToList();

        var zarada = dani.Sum(d => d.Zarada);
        var potroseno = troskovi.Sum(t => t.Iznos);

        MesecLabel.Text = $"{Meseci[danas.Month - 1]} {danas.Year}";
        var ukupnoStanje = KorisnikServis.PocetnoStanje + sviDani.Sum(d => d.Zarada) - sviTroskovi.Sum(t => t.Iznos);
        OstaloLabel.Text = $"{Novac(ukupnoStanje)} RSD";
        ZaradaLabel.Text = Novac(zarada);
        TroskoviLabel.Text = Novac(potroseno);
        RadnihDanaLabel.Text = $"Radnih dana: {dani.Select(d => d.Datum.Date).Distinct().Count()}";
        SatiLabel.Text = $"Sati: {dani.Sum(d => d.Sati):0.#}";

        var sledeci = (await _baza.DohvatiPlaniraneAsync()).FirstOrDefault(p => p.Datum >= DateTime.Now);
        SledeciKartica.IsVisible = sledeci is not null;
        if (sledeci is not null)
        {
            var naziv = string.IsNullOrWhiteSpace(sledeci.Opis) ? "Posao" : sledeci.Opis;
            SledeciLabel.Text = $"Sledeći posao: {sledeci.Datum:dd.MM. u HH:mm} · {naziv}";
        }

        var stavke = dani.Select(d => new Stavka
        {
            Datum = d.Datum,
            Naslov = string.IsNullOrWhiteSpace(d.Opis) ? "Posao" : d.Opis,
            Podnaslov = $"{d.Datum:dd.MM.} · {d.Sati:0.#} h",
            Iznos = "+" + Novac(d.Zarada),
            Boja = Color.FromArgb("#6d3fd1")
        }).Concat(troskovi.Select(t => new Stavka
        {
            Datum = t.Datum,
            Naslov = string.IsNullOrWhiteSpace(t.Opis) ? t.Kategorija : t.Opis,
            Podnaslov = $"{t.Datum:dd.MM.} · {t.Kategorija}",
            Iznos = "−" + Novac(t.Iznos),
            Boja = Color.FromArgb("#b4461b")
        }));

        UnosiList.ItemsSource = stavke.OrderByDescending(s => s.Datum).Take(8).ToList();
    }
}
