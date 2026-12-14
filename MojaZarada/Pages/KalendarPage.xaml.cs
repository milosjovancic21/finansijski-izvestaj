using System.Globalization;
using Microsoft.Maui.Controls.Shapes;
using MojaZarada.Models;
using MojaZarada.Services;

namespace MojaZarada.Pages;

public partial class KalendarPage : ContentPage
{
    private readonly BazaPodataka _baza;
    private static readonly CultureInfo Format = new("de-DE");
    private static readonly string[] Meseci =
    {
        "Januar", "Februar", "Mart", "April", "Maj", "Jun",
        "Jul", "Avgust", "Septembar", "Oktobar", "Novembar", "Decembar"
    };
    private static readonly string[] Dani =
    {
        "Ponedeljak", "Utorak", "Sreda", "Četvrtak", "Petak", "Subota", "Nedelja"
    };

    private DateTime _mesec = new(DateTime.Today.Year, DateTime.Today.Month, 1);
    private DateTime _izabraniDan = DateTime.Today;
    private List<RadniDan> _radniDani = new();

    public KalendarPage(BazaPodataka baza)
    {
        InitializeComponent();
        _baza = baza;

        for (int i = 0; i < 7; i++)
            MrezaDana.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        for (int i = 0; i < 6; i++)
            MrezaDana.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _radniDani = await _baza.DohvatiRadneDaneAsync();
        Nacrtaj();
    }

    private void OnPrethodniClicked(object? sender, EventArgs e) => PromeniMesec(-1);
    private void OnSledeciClicked(object? sender, EventArgs e) => PromeniMesec(1);

    private void PromeniMesec(int pomak)
    {
        _mesec = _mesec.AddMonths(pomak);
        _izabraniDan = _mesec;
        Nacrtaj();
    }

    private static string Novac(decimal iznos) => iznos.ToString("N0", Format);

    private void Nacrtaj()
    {
        MesecLabel.Text = $"{Meseci[_mesec.Month - 1]} {_mesec.Year}";
        MrezaDana.Children.Clear();

        var radni = _radniDani.Select(d => d.Datum.Date).ToHashSet();
        int pomak = ((int)_mesec.DayOfWeek + 6) % 7;   // ponedeljak je prva kolona
        int brojDana = DateTime.DaysInMonth(_mesec.Year, _mesec.Month);

        for (int dan = 1; dan <= brojDana; dan++)
        {
            var datum = new DateTime(_mesec.Year, _mesec.Month, dan);
            int indeks = pomak + dan - 1;

            var broj = new Label
            {
                Text = dan.ToString(),
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };

            var polje = new Border
            {
                Content = broj,
                HeightRequest = 44,
                StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(10) },
                StrokeThickness = 0,
                BackgroundColor = Colors.Transparent
            };

            if (datum == _izabraniDan.Date)
            {
                polje.BackgroundColor = Color.FromArgb("#6d3fd1");
                broj.TextColor = Colors.White;
            }
            else if (radni.Contains(datum))
            {
                polje.BackgroundColor = Color.FromArgb("#ece4fd");
                broj.TextColor = Color.FromArgb("#4f2aa3");
                broj.FontAttributes = FontAttributes.Bold;
            }
            else
            {
                broj.SetAppThemeColor(Label.TextColorProperty, Colors.Black, Colors.White);
            }

            if (datum == DateTime.Today)
            {
                polje.Stroke = Color.FromArgb("#6d3fd1");
                polje.StrokeThickness = 2;
            }

            var dodir = new TapGestureRecognizer();
            dodir.Tapped += (s, e) =>
            {
                _izabraniDan = datum;
                Nacrtaj();
            };
            polje.GestureRecognizers.Add(dodir);

            MrezaDana.Add(polje, indeks % 7, indeks / 7);
        }

        PrikaziDetalje();
    }

    private void PrikaziDetalje()
    {
        DetaljiLayout.Children.Clear();

        var d = _izabraniDan.Date;
        int idx = ((int)d.DayOfWeek + 6) % 7;
        DetaljiLayout.Add(new Label
        {
            Text = $"{Dani[idx]}, {d.Day}. {Meseci[d.Month - 1].ToLower()}",
            TextColor = Colors.Gray
        });

        var unosi = _radniDani.Where(x => x.Datum.Date == d).ToList();
        if (unosi.Count == 0)
        {
            DetaljiLayout.Add(new Label { Text = "Tog dana nema unosa.", TextColor = Colors.Gray });
            return;
        }

        foreach (var unos in unosi)
        {
            var levo = new VerticalStackLayout();
            levo.Add(new Label
            {
                Text = string.IsNullOrWhiteSpace(unos.Opis) ? "Posao" : unos.Opis,
                FontAttributes = FontAttributes.Bold
            });
            levo.Add(new Label { Text = $"{unos.Sati:0.#} h", TextColor = Colors.Gray, FontSize = 13 });

            var iznos = new Label
            {
                Text = $"{Novac(unos.Zarada)} RSD",
                TextColor = Color.FromArgb("#6d3fd1"),
                FontAttributes = FontAttributes.Bold,
                VerticalOptions = LayoutOptions.Center
            };

            var obrisi = new Button
            {
                Text = "Obriši",
                FontSize = 12,
                HeightRequest = 34,
                Padding = new Thickness(10, 0),
                BackgroundColor = Color.FromArgb("#b4461b"),
                TextColor = Colors.White
            };
            obrisi.Clicked += async (s, e) =>
            {
                if (await DisplayAlert("Brisanje", "Obrisati ovaj unos?", "Da", "Ne"))
                {
                    await _baza.ObrisiRadniDanAsync(unos);
                    _radniDani = await _baza.DohvatiRadneDaneAsync();
                    Nacrtaj();
                }
            };

            var red = new Grid { ColumnSpacing = 10 };
            red.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            red.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            red.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            red.Add(levo, 0, 0);
            red.Add(iznos, 1, 0);
            red.Add(obrisi, 2, 0);
            DetaljiLayout.Add(red);
        }

        DetaljiLayout.Add(new Label
        {
            Text = $"Ukupno: {Novac(unosi.Sum(x => x.Zarada))} RSD · {unosi.Sum(x => x.Sati):0.#} h",
            FontAttributes = FontAttributes.Bold
        });
    }
}