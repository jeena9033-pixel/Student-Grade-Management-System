
using Microsoft.Extensions.Logging;
using StudentGradeManagementSystem.Services;

namespace StudentGradeManagementSystem;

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
            });

        builder.Services.AddMauiBlazorWebView();

        // SQLite Database Service
        builder.Services.AddSingleton<StudentDatabaseService>();

        // Authentication Services
        builder.Services.AddSingleton<PasswordService>();
        builder.Services.AddSingleton<AuthService>();
        builder.Services.AddSingleton<AuthState>();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
