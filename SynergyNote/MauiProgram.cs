using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SynergyNote.DAO.Interfaces;
using SynergyNote.DAO.Repositories;
using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Core;


namespace SynergyNote
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseMauiCommunityToolkitCore()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            var databasePath = Path.Combine(FileSystem.AppDataDirectory, "notes3.db");
            Console.WriteLine(databasePath);
            builder.Services.AddDbContext<SQLiteDBContext>(options =>
                options.UseSqlite($"Data Source={databasePath}"));

            builder.Services.AddScoped<INoteRepository, NoteSQLiteRepo>();

            return builder.Build();
        }
    }
}
