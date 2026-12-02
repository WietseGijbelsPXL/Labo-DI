using Microsoft.Extensions.Logging;
using MauiIcons.Fluent;
using MauiIcons.Fluent.Filled;
using CommunityToolkit.Maui;
using Todo.UI.Repositories;
using Todo.UI.Services;
using Todo.UI.Pages;
using Todo.UI.ViewModels;

namespace Todo.UI
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseFluentFilledMauiIcons()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });
            builder.Services.AddSingleton<ITodoRepository, TodoRepository>();
            builder.Services.AddTransient<TodoService>();
            builder.Services.AddTransientWithShellRoute<TodoListPage, TodoListViewModel>(nameof(TodoListPage));
            builder.Services.AddTransientWithShellRoute<TodoDetailPage, TodoDetailViewModel>(nameof(TodoDetailPage));

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
