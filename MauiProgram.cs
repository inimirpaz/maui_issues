using UraniumUI;

namespace MauiIssues;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>()
            .UseUraniumUI()
            .UseUraniumUIMaterial();;
        return builder.Build();
    }
}
