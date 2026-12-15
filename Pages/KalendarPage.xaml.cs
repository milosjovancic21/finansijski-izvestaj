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
    private List<PlaniranPosao> _planirani = new();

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
        _planirani = await _baza.DohvatiPlaniraneAsync();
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
        var planirani = _planirani.Select(p => p.Datum.Date).ToHashSet();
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

            else if (planirani.Contains(datum))
            {
                polje.BackgroundColor = Color.FromArgb("#dff0f7");
                broj.TextColor = Color.FromArgb("#1f5f78");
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
        var planiraniDana = _planirani.Where(x => x.Datum.Date == d).ToList();

        if (unosi.Count == 0 && planiraniDana.Count == 0)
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

            var obrisi = NapraviDugmeObrisi();
            obrisi.Clicked += async (s, e) =>
            {
                if (await DisplayAlert("Brisanje", "Obrisati ovaj unos?", "Da", "Ne"))
                {
                    await _baza.ObrisiRadniDanAsync(unos);
                    _radniDani = await _baza.DohvatiRadneDaneAsync();
                    Nacrtaj();
                }
            };

            DetaljiLayout.Add(NapraviRed(levo, iznos, obrisi));
        }

        foreach (var plan in planiraniDana)
        {
            var levo = new VerticalStackLayout();
            levo.Add(new Label
            {
                Text = string.IsNullOrWhiteSpace(plan.Opis) ? "Planiran posao" : plan.Opis,
                FontAttributes = FontAttributes.Bold
            });
            levo.Add(new Label
            {
                Text = plan.Podsetnik ? "Planirano · podsetnik uključen" : "Planirano",
                TextColor = Colors.Gray,
                FontSize = 13
            });

            var vreme = new Label
            {
                Text = plan.Datum.ToString("HH:mm"),
                TextColor = Color.FromArgb("#2a7f9e"),
                FontAttributes = FontAttributes.Bold,
                VerticalOptions = LayoutOptions.Center
            };

            var obrisi = NapraviDugmeObrisi();
            obrisi.Clicked += async (s, e) =>
            {
                if (await DisplayAlert("Brisanje", "Otkazati ovaj planirani posao?", "Da", "Ne"))
                {
                    await _baza.ObrisiPlaniranPosaoAsync(plan);
                    _planirani = await _baza.DohvatiPlaniraneAsync();
                    Nacrtaj();
                }
            };

            DetaljiLayout.Add(NapraviRed(levo, vreme, obrisi));
        }

        if (unosi.Count > 0)
        {
            DetaljiLayout.Add(new Label
            {
                Text = $"Ukupno: {Novac(unosi.Sum(x => x.Zarada))} RSD · {unosi.Sum(x => x.Sati):0.#} h",
                FontAttributes = FontAttributes.Bold
            });
        }
    }

    private static Button NapraviDugmeObrisi() => new()
    {
        Text = "Obriši",
        FontSize = 12,
        HeightRequest = 34,
        Padding = new Thickness(10, 0),
        BackgroundColor = Color.FromArgb("#b4461b"),
        TextColor = Colors.White
    };

    private static Grid NapraviRed(View levo, View sredina, View desno)
    {
        var red = new Grid { ColumnSpacing = 10 };
        red.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        red.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        red.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
        red.Add(levo, 0, 0);
        red.Add(sredina, 1, 0);
        red.Add(desno, 2, 0);
        return red;
    }
}
