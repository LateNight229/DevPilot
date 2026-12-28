using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ProjectOS.Application;

namespace ProjectOS.Persistence;

public static class PersistenceServices
{
    // Register once per workspace host and initialize the database before accepting commands.
    public static IServiceCollection AddWorkspacePersistence(this IServiceCollection services, string databasePath,
        int queueCapacity = 256, bool webProjects = false)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(queueCapacity);
        var database = new WorkspaceDatabase(databasePath) { WebProjects = webProjects };
        services.AddSingleton(database);
        services.AddDbContext<WorkspaceDbContext>(options =>
            options.UseSqlite(database.ConnectionString(SqliteOpenMode.ReadWrite)));
        services.AddSingleton(provider =>
            new SqliteWorkspaceWriter(provider.GetRequiredService<IServiceScopeFactory>(), database, queueCapacity));
        services.AddSingleton<IWorkspaceWriter>(provider => provider.GetRequiredService<SqliteWorkspaceWriter>());
        services.AddSingleton<IWorkspaceRecovery>(provider => provider.GetRequiredService<SqliteWorkspaceWriter>());
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<IWorkspaceSettingsReader, WorkspaceSettingsReader>();
        services.AddSingleton<WorkspaceSettingsService>();
        services.AddScoped<IWorkspaceWriteHandler<CommitWorkspaceSettings>, WorkspaceSettingsStore>();
        services.AddSingleton<IProjectReader, ProjectReader>();
        if (webProjects) services.AddSingleton<IReminderService, ProjectReader>();
        services.AddSingleton<ProjectService>();
        services.AddScoped<IWorkspaceWriteHandler<CommitProjectChange>, ProjectStore>();
        services.AddSingleton<IWorkItemReader, WorkItemReader>();
        services.AddSingleton<IScopePlanReader, ScopePlanReader>();
        services.AddSingleton<WorkItemService>();
        services.AddScoped<IWorkspaceWriteHandler<CommitWorkItemChange>, WorkItemStore>();
        return services;
    }
}
