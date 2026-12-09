using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProjectOS.Application;

namespace ProjectOS.Persistence;

public static class PersistenceServices
{
    // Register once per workspace host and initialize the database before accepting commands.
    public static IServiceCollection AddWorkspacePersistence(this IServiceCollection services, string databasePath,
        int queueCapacity = 256)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(queueCapacity);
        var database = new WorkspaceDatabase(databasePath);
        services.AddSingleton(database);
        services.AddDbContext<WorkspaceDbContext>(options =>
            options.UseSqlite(database.ConnectionString(SqliteOpenMode.ReadWrite)));
        services.AddSingleton<IWorkspaceWriter>(provider =>
            new SqliteWorkspaceWriter(provider.GetRequiredService<IServiceScopeFactory>(), queueCapacity));
        return services;
    }
}
