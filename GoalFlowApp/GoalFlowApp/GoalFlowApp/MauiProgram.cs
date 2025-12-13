using Microsoft.Extensions.Logging;
using GoalFlowApp.Services;

namespace GoalFlowApp;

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

        // Register HttpClient (Required for API calls)
        builder.Services.AddSingleton<HttpClient>();

        // Register application services (Dependency Injection)
        builder.Services.AddSingleton<DataService>();
        builder.Services.AddSingleton<ApiService>();

        // Register UI pages/views
        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<ToDOGoal>();
        builder.Services.AddTransient<MyGoals>();
        builder.Services.AddTransient<SelectGoalType>();
        builder.Services.AddTransient<GoalDetails>();
        builder.Services.AddTransient<AchivementFilter>();
        builder.Services.AddTransient<CategoryAchievementsPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}