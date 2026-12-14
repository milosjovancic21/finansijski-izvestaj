using System.Globalization;
using MojaZarada.Services;

namespace MojaZarada.Pages;

public partial class PrijavaPage : ContentPage
{
    private bool _registracija;

    public PrijavaPage()
    {
        InitializeComponent();
        Prikazi(!KorisnikServis.ImaNalog);
    }

    private void OnPrijavaTabClicked(object? sender, EventArgs e) => Prikazi(false);
    private void OnRegistracijaTabClicked(object? sender, EventArgs e) => Prikazi(true);

    private void Prikazi(bool registracija)
    {
        _registracija = registracija;
        ImePolje.IsVisible = registracija;
        PocetnoPolje.IsVisible = registracija;
        GlavnoDugme.Text = registracija ? "Napravi nalog" : "Prijavi se";
        GreskaLabel.IsVisible = false;
        Oboji(PrijavaTab, !registracija);
        Oboji(RegistracijaTab, registracija);
    }

    private static void Oboji(Button dugme, bool izabrano)
    {
        dugme.BackgroundColor = izabrano ? Color.FromArgb("#6d3fd1") : Colors.Transparent;
        dugme.TextColor = izabrano ? Colors.White : Colors.Gray;
    }

    private void Greska(string poruka)
    {
        GreskaLabel.Text = poruka;
        GreskaLabel.IsVisible = true;
    }

    private async void OnGlavnoClicked(object? sender, EventArgs e)
    {
        var email = (EmailEntry.Text ?? "").Trim();
        var lozinka = LozinkaEntry.Text ?? "";

        if (!email.Contains('@') || !email.Contains('.'))
        {
            Greska("Upiši ispravan email.");
            return;
        }
        if (lozinka.Length < 6)
        {
            Greska("Lozinka mora imati bar 6 znakova.");
            return;
        }

        if (_registracija)
        {
            var ime = (ImeEntry.Text ?? "").Trim();
            var uredno = (PocetnoEntry.Text ?? "").Trim().Replace(',', '.');

            if (ime.Length == 0)
            {
                Greska("Upiši ime.");
                return;
            }
            if (!decimal.TryParse(uredno, NumberStyles.Number, CultureInfo.InvariantCulture, out var pocetno))
            {
                Greska("Početno stanje upiši kao broj (može i 0).");
                return;
            }

            if (KorisnikServis.ImaNalog &&
                !await DisplayAlert("Novi nalog",
                    "Na ovom telefonu već postoji nalog. Zameniti ga novim? Uneti poslovi i troškovi ostaju.",
                    "Zameni", "Odustani"))
                return;

            KorisnikServis.Registruj(ime, email, lozinka, pocetno);
        }
        else if (!KorisnikServis.Prijavi(email, lozinka))
        {
            Greska("Pogrešan email ili lozinka.");
            return;
        }

        Application.Current!.Windows[0].Page = new AppShell();
    }
}