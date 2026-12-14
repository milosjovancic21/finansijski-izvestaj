using Microsoft.Extensions.Logging;

namespace MojaZarada
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<MojaZarada.Services.BazaPodataka>();
            builder.Services.AddTransient<MojaZarada.Pages.UnosPage>();
            builder.Services.AddTransient<MojaZarada.Pages.PregledPage>();
            builder.Services.AddTransient<MojaZarada.Pages.KalendarPage>();
            builder.Services.AddTransient<MojaZarada.Pages.StatistikaPage>();
            builder.Services.AddTransient<MojaZarada.Pages.SviUnosiPage>();
            return builder.Build();
        }
    }
}
