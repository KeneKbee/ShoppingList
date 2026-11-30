using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;

namespace ShoppingList
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddTransient<Views.ListPage>();
            builder.Services.AddTransient<ViewModels.ListViewModel>();

            builder.Services.AddTransient<Views.AddShoppingItemPage>();
            builder.Services.AddTransient<ViewModels.AddShoppingItemViewModel>();

            builder.Services.AddTransient<Views.AddPage>();
            builder.Services.AddTransient<ViewModels.AddViewModel>();

            builder.Services.AddTransient<Views.RecipeListPage>();
            builder.Services.AddTransient<ViewModels.RecipeListViewModel>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
