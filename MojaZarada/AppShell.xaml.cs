namespace MojaZarada;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute("podesavanja", typeof(Pages.PodesavanjaPage));
    }
}