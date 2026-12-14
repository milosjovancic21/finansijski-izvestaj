using System.Globalization;
using MojaZarada.Models;
using MojaZarada.Services;

namespace MojaZarada.Pages;

public class UnosRed
{
    public object Original { get; set; } = null!;
    public DateTime Datum { get; set; }
    public string Naslov { get; set; } = "";
    public string Podnaslov { get; set; } = "";
    public string Iznos { get; set; } = "";
    public Color Boja { get; set; } = Colors.Gray;
}

public partial class SviUnosiPage : ContentPage
{
    private readonly BazaPodataka _baza;
    private static readonly CultureInfo Format = new("de-DE");

    public SviUnosiPage(BazaPodataka baza)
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

        var redovi = dani.Select(d => new UnosRed
        {
            Original = d,
            Datum = d.Datum,
            Naslov = string.IsNullOrWhiteSpace(d.Opis) ? "Posao" : d.Opis,
            Podnaslov = $"{d.Datum:dd.MM.yyyy.} · {d.Sati:0.#} h",
            Iznos = "+" + Novac(d.Zarada),
            Boja = Color.FromArgb("#6d3fd1")
        }).Concat(troskovi.Select(t => new UnosRed
        {
            Original = t,
            Datum = t.Datum,
            Naslov = string.IsNullOrWhiteSpace(t.Opis) ? t.Kategorija : t.Opis,
            Podnaslov = $"{t.Datum:dd.MM.yyyy.} · {t.Kategorija}",
            Iznos = "−" + Novac(t.Iznos),
            Boja = Color.FromArgb("#b4461b")
        }));

        Lista.ItemsSource = redovi.OrderByDescending(r => r.Datum).ToList();
    }

    private async void OnObrisiClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { BindingContext: UnosRed red })
            return;

        if (!await DisplayAlert("Brisanje", "Obrisati ovaj unos?", "Da", "Ne"))
            return;

        switch (red.Original)
        {
            case RadniDan d:
                await _baza.ObrisiRadniDanAsync(d);
                break;
            case Trosak t:
                await _baza.ObrisiTrosakAsync(t);
                break;
        }

        await OsveziAsync();
    }
}