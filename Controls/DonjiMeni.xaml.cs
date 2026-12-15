namespace MojaZarada.Controls;

public partial class DonjiMeni : ContentView
{
    private string _aktivna = "";

    public string Aktivna
    {
        get => _aktivna;
        set
        {
            _aktivna = value;
            Podesi(PregledDugme, "pregled");
            Podesi(KalendarDugme, "kalendar");
            Podesi(StatistikaDugme, "statistika");
            Podesi(UnosDugme, "unos");
        }
    }

    public DonjiMeni()
    {
        InitializeComponent();
    }

    private void Podesi(Button dugme, string ruta)
    {
        bool aktivno = _aktivna == ruta;
        dugme.TextColor = aktivno ? Color.FromArgb("#6d3fd1") : Colors.Gray;
        dugme.FontAttributes = aktivno ? FontAttributes.Bold : FontAttributes.None;
    }

    private async void OnTabClicked(object? sender, EventArgs e)
    {
        if (sender is Button { CommandParameter: string ruta } && ruta != _aktivna)
            await Shell.Current.GoToAsync($"//{ruta}");
    }
}