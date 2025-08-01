using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Unisystem.Avaliacao.Common.Security;
using Unisystem.Avaliacao.Services.Ldap;

namespace Unisystem.Avaliacao.InversionOfControl.Modules;

public class ApplicationModuleInitializer : IModuleInitializer
{
    /// <summary>
    /// Initializes the module by registering services.
    /// </summary>
    /// <param name="services">The service collection to register services.</param>
    public void Initialize(WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<IPasswordEncryption, PasswordEncryption>();
        builder.Services.AddTransient<ILdapApplicationService, LdapApplicationService>();
    }
}