using Alprogcitra1;
using Microsoft.Extensions.Logging;
using SkiaSharp.Views.Maui.Controls.Hosting; // INI WAJIB DITAMBAHKAN
using Alprogcitra1.Services;
using Alprogcitra1.ML;
using System.Threading.Tasks;

namespace Alprogcitra1
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseSkiaSharp() // INI WAJIB DITAMBAHKAN UNTUK OLAH CITRA
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // Register database and core business logic services
            builder.Services.AddSingleton<IDatabaseService, DatabaseService>();
            builder.Services.AddSingleton<IFaceRecognitionService, FaceRecognitionService>();
            builder.Services.AddSingleton<IGeminiChatService, GeminiChatService>();

            // Register ML classifiers
            builder.Services.AddSingleton<HypoxiaNeuralNetwork>();
            builder.Services.AddSingleton<FuzzyLogicSystem>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            var app = builder.Build();

            // Set global access for pages not resolved by shell directly
            App.Services = app.Services;

            // Trigger asynchronous database table initialization
            _ = Task.Run(async () =>
            {
                var db = app.Services.GetRequiredService<IDatabaseService>();
                await db.InitializeAsync();
            });

            return app;
        }
    }
}