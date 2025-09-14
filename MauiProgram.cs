using Microsoft.Extensions.Logging;

namespace AssetProtector
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            SQLitePCL.Batteries.Init();

            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");

                    fonts.AddFont("Exo2/Exo2-Regular.ttf", "Exo2Regular");
                    fonts.AddFont("Exo2/Exo2-Bold.ttf", "Exo2Bold");
                    fonts.AddFont("Exo2/Exo2-BoldItalic.ttf", "Exo2BoldItalic");
                    fonts.AddFont("Exo2/Exo2-ExtraBold.ttf", "Exo2ExtraBold");
                    fonts.AddFont("Exo2/Exo2-ExtraBoldItalic.ttf", "Exo2ExtraBoldItalic");
                    fonts.AddFont("Exo2/Exo2-Light.ttf", "Exo2Light");
                    fonts.AddFont("Exo2/Exo2-LightItalic.ttf", "Exo2LightItalic");
                    fonts.AddFont("Exo2/Exo2-Thin.ttf", "Exo2Thin");
                    fonts.AddFont("Exo2/Exo2-ThinItalic.ttf", "Exo2ThinItalic");
                    fonts.AddFont("Exo2/Exo2-Medium.ttf", "Exo2Medium");
                    fonts.AddFont("Exo2/Exo2-MediumItalic.ttf", "Exo2MediumItalic");
                });

            builder.Services.AddMauiBlazorWebView();

#if DEBUG
    		builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            builder.Services.AddHttpClient("API", client =>
            {
                // NOTE: If running Android Emulator, use 10.0.2.2 to access host machine
                client.BaseAddress = new Uri("https://localhost:5001/");
            });

            // Shortcut to get HttpClient from DI
            builder.Services.AddScoped(sp =>
                sp.GetRequiredService<IHttpClientFactory>().CreateClient("API"));

            // 👇 Register your authentication service
            builder.Services.AddSingleton<AuthService>();

            return builder.Build();
        }
    }
}
