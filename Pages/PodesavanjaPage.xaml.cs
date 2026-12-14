using MojaZarada.Services;
using System.Globalization;

namespace MojaZarada.Pages;

public partial class PodesavanjaPage : ContentPage
{
    public PodesavanjaPage()
    {
        InitializeComponent();
        Osvezi();
    }

    private void OnSvetlaClicked(object? sender, EventArgs e) => Izaberi("svetla");
    private void OnTamnaClicked(object? sender, EventArgs e) => Izaberi("tamna");
    private void OnSistemClicked(object? sender, EventArgs e) => Izaberi("sistem");

    private void Izaberi(string tema)
    {
        TemaServis.Postavi(tema);
        Osvezi();
    }

    private void Osvezi()
    {
        Oboji(SvetlaDugme, "svetla");
        Oboji(TamnaDugme, "tamna");
        Oboji(SistemDugme, "sistem");
        EmailLabel.Text = KorisnikServis.Email;
        PocetnoLabel.Text = $"{KorisnikServis.PocetnoStanje.ToString("N0", new CultureInfo("de-DE"))} RSD";
    }

    private void OnOdjaviClicked(object? sender, EventArgs e)
    {
        KorisnikServis.Odjavi();
        Application.Current!.Windows[0].Page = new PrijavaPage();
    }


    private static void Oboji(Button dugme, string tema)
    {
        bool izabrano = TemaServis.Trenutna == tema;
        dugme.BackgroundColor = izabrano ? Color.FromArgb("#6d3fd1") : Colors.Transparent;
        dugme.TextColor = izabrano ? Colors.White : Colors.Gray;
    }
}