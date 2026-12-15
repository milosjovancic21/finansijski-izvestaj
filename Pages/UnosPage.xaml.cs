
using System.Globalization;
using MojaZarada.Models;
using MojaZarada.Services;

namespace MojaZarada.Pages;

public partial class UnosPage : ContentPage
{
    private readonly BazaPodataka _baza;
    private int _rezim;   // 0 = posao, 1 = trošak, 2 = planirano

    private static readonly Color Ljubicasta = Color.FromArgb("#6d3fd1");
    private static readonly Color Narandzasta = Color.FromArgb("#b4461b");
    private static readonly Color Plava = Color.FromArgb("#2a7f9e");

    public UnosPage(BazaPodataka baza)
    {
        InitializeComponent();
        _baza = baza;
        DatumPicker.Date = DateTime.Today;
        VremePicker.Time = new TimeSpan(8, 0, 0);

        KategorijaPicker.ItemsSource = new List<string>
        {
            "Gorivo", "Hrana", "Prevoz", "Račune", "Oprema", "Ostalo"
        };

        PostaviRezim(0);
    }

    private void OnPosaoClicked(object? sender, EventArgs e) => PostaviRezim(0);
    private void OnTrosakClicked(object? sender, EventArgs e) => PostaviRezim(1);
    private void OnPlaniranoClicked(object? sender, EventArgs e) => PostaviRezim(2);

    private void PostaviRezim(int rezim)
    {
        _rezim = rezim;

        PosaoPolja.IsVisible = rezim == 0;
        TrosakPolja.IsVisible = rezim == 1;
        PlaniranoPolja.IsVisible = rezim == 2;

        Oboji(PosaoDugme, rezim == 0, Ljubicasta);
        Oboji(TrosakDugme, rezim == 1, Narandzasta);
        Oboji(PlaniranoDugme, rezim == 2, Plava);

        SacuvajDugme.Text = rezim == 2 ? "Zakaži posao" : "Sačuvaj";

        SacuvajDugme.BackgroundColor = rezim switch
        {
            0 => Ljubicasta,
            1 => Narandzasta,
            _ => Plava
        };
    }

    private static void Oboji(Button dugme, bool izabrano, Color boja)
    {
        dugme.BackgroundColor = izabrano ? boja : Colors.Transparent;
        dugme.TextColor = izabrano ? Colors.White : Colors.Gray;
        dugme.BorderColor = izabrano ? boja : Colors.Gray;
        dugme.BorderWidth = 1;
    }

    private static bool TryParseBroj(string? tekst, out decimal broj)
    {
        var uredno = (tekst ?? "").Trim().Replace(',', '.');

        return decimal.TryParse(
            uredno,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out broj
        );
    }

    private async void OnSacuvajClicked(object? sender, EventArgs e)
    {
        DateTime datum = DatumPicker.Date ?? DateTime.Today;

        if (_rezim == 0)
        {
            if (!TryParseBroj(SatiEntry.Text, out var sati) ||
                !TryParseBroj(ZaradaEntry.Text, out var zarada))
            {
                await DisplayAlertAsync(
                    "Greška",
                    "Upiši sate i zaradu kao brojeve.",
                    "OK"
                );
                return;
            }

            await _baza.SacuvajRadniDanAsync(new RadniDan
            {
                Datum = datum,
                Opis = OpisEntry.Text ?? "",
                Sati = (double)sati,
                Zarada = zarada
            });
        }
        else if (_rezim == 1)
        {
            if (!TryParseBroj(IznosEntry.Text, out var iznos))
            {
                await DisplayAlertAsync(
                    "Greška",
                    "Upiši iznos kao broj.",
                    "OK"
                );
                return;
            }

            await _baza.SacuvajTrosakAsync(new Trosak
            {
                Datum = datum,
                Opis = OpisEntry.Text ?? "",
                Kategorija = KategorijaPicker.SelectedItem as string ?? "Ostalo",
                Iznos = iznos
            });
        }
        else
        {
            var kada = datum + VremePicker.Time;

            if (kada <= DateTime.Now)
            {
                await DisplayAlertAsync(
                    "Greška",
                    "Planirani posao mora biti u budućnosti.",
                    "OK"
                );
                return;
            }

                await _baza.SacuvajPlaniranPosaoAsync(new PlaniranPosao
            {
                Datum = datum.Add(VremePicker.Time ?? new TimeSpan(8, 0, 0)),
                Opis = OpisEntry.Text ?? "",
                Podsetnik = PodsetnikSwitch.IsToggled
            });

            // Deo 2: ovde ide zakazivanje obaveštenja
        }

        OpisEntry.Text = SatiEntry.Text = ZaradaEntry.Text = IznosEntry.Text = "";

        await DisplayAlertAsync(
            "Sačuvano",
            _rezim == 2 ? "Posao je zakazan." : "Unos je sačuvan.",
            "OK"
        );
    }
}
