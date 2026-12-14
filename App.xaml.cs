using MojaZarada.Pages;
using MojaZarada.Services;

namespace MojaZarada;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        TemaServis.Primeni();
        Routing.RegisterRoute("sviunosi", typeof(Pages.SviUnosiPage));
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        Page pocetna = KorisnikServis.JeUlogovan ? new AppShell() : new PrijavaPage();
        return new Window(pocetna);
    }
}