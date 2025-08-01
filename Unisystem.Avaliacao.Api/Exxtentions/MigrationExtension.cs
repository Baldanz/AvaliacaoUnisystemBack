using Unisystem.Avaliacao.PostgreSql;
using Microsoft.EntityFrameworkCore;

namespace Unisystem.Avaliacao.Api.Exxtentions;

public static class MigrationExtension
{
    #region methods

    /// <summary>
    /// Applies pending migrations to the PostgreSQL database context.
    /// </summary>
    /// <param name="app">application builder</param>
    public static void ApplyMigrations(this IApplicationBuilder app)
    {
        using IServiceScope scope = app.ApplicationServices.CreateScope();
        using PostgreSqlContext dbContextPostgreSql = scope.ServiceProvider.GetRequiredService<PostgreSqlContext>();
    
        dbContextPostgreSql.Database.Migrate();
    }

    #endregion
}