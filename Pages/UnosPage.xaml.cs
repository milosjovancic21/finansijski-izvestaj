using System.Globalization;
using MojaZarada.Models;
using MojaZarada.Services;

namespace MojaZarada.Pages;

public partial class UnosPage : ContentPage
{
    private readonly BazaPodataka _baza;
    private bool _jePosao = true;

    public UnosPage(BazaPodataka baza)
    {
        InitializeComponent();
        _baza = baza;
        DatumPicker.Date = DateTime.Today;
        KategorijaPicker.ItemsSource = new List<string>
        {
            "Gorivo", "Hrana", "Prevoz", "Račune", "Oprema", "Ostalo"
        };
    }

    private void OnPosaoClicked(object? sender, EventArgs e)
    {
        _jePosao = true;
        PosaoPolja.IsVisible = true;
        TrosakPolja.IsVisible = false;
        OsveziDugmad();
    }

    private static readonly Color Ljubicasta = Color.FromArgb("#6d3fd1");
    private static readonly Color Narandzasta = Color.FromArgb("#b4461b");

    private void OsveziDugmad()
    {
        Oboji(PosaoDugme, _jePosao, Ljubicasta);
        Oboji(TrosakDugme, !_jePosao, Narandzasta);
        SacuvajDugme.BackgroundColor = _jePosao ? Ljubicasta : Narandzasta;
    }

    private static void Oboji(Button dugme, bool izabrano, Color boja)
    {
        dugme.BackgroundColor = izabrano ? boja : Colors.Transparent;
        dugme.TextColor = izabrano ? Colors.White : Colors.Gray;
        dugme.BorderColor = izabrano ? boja : Colors.Gray;
        dugme.BorderWidth = 1;
    }

    private void OnTrosakClicked(object? sender, EventArgs e)
    {
        _jePosao = false;
        PosaoPolja.IsVisible = false;
        TrosakPolja.IsVisible = true;
        OsveziDugmad();
    }

    private static bool TryParseBroj(string? tekst, out decimal broj)
    {
        var uredno = (tekst ?? "").Trim().Replace(',', '.');
        return decimal.TryParse(uredno, NumberStyles.Number, CultureInfo.InvariantCulture, out broj);
    }

    private async void OnSacuvajClicked(object? sender, EventArgs e)
    {
        if (_jePosao)
        {
            if (!TryParseBroj(SatiEntry.Text, out var sati) || !TryParseBroj(ZaradaEntry.Text, out var zarada))
            {
                await DisplayAlert("Greška", "Upiši sate i zaradu kao brojeve.", "OK");
                return;
            }

            await _baza.SacuvajRadniDanAsync(new RadniDan
            {
                Datum = DatumPicker.Date,
                Opis = OpisEntry.Text ?? "",
                Sati = (double)sati,
                Zarada = zarada
            });
        }
        else
        {
            if (!TryParseBroj(IznosEntry.Text, out var iznos))
            {
                await DisplayAlert("Greška", "Upiši iznos kao broj.", "OK");
                return;
            }

            await _baza.SacuvajTrosakAsync(new Trosak
            {
                Datum = DatumPicker.Date,
                Opis = OpisEntry.Text ?? "",
                Kategorija = KategorijaPicker.SelectedItem as string ?? "Ostalo",
                Iznos = iznos
            });
        }
        OsveziDugmad();

        OpisEntry.Text = SatiEntry.Text = ZaradaEntry.Text = IznosEntry.Text = "";
        await DisplayAlert("Sačuvano", "Unos je sačuvan.", "OK");
    }
}