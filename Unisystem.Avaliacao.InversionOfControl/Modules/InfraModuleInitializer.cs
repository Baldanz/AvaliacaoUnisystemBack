using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Unisystem.Avaliacao.Domain.Entities.User;
using Unisystem.Avaliacao.Domain.Ports.Repositories.Sql;
using Unisystem.Avaliacao.PostgreSql;
using Unisystem.Avaliacao.PostgreSql.CQRS.Commands.User;
using Unisystem.Avaliacao.PostgreSql.CQRS.Queries;

namespace Unisystem.Avaliacao.InversionOfControl.Modules;

public class InfraModuleInitializer : IModuleInitializer
{
    #region methods

    public void Initialize(WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<DbContext>(provider => provider.GetRequiredService<PostgreSqlContext>());
        builder.Services.AddScoped<PostgreSqlSession>();
        builder.Services.AddScoped<ICommand<UserEntity>, UserCommand>();
        builder.Services.AddScoped<IQuery<UserEntity>, UserQuery>();
    }

    #endregion
}
