using Microsoft.AspNetCore.Builder;
using Unisystem.Avaliacao.InversionOfControl.Modules;

namespace Unisystem.Avaliacao.InversionOfControl;

public static class DependencyInjection
{
    #region methods

    public static void RegisterDependencies(this WebApplicationBuilder builder)
    {
        new ApplicationModuleInitializer().Initialize(builder);
        new InfraModuleInitializer().Initialize(builder);
        new ApiModuleInitializer().Initialize(builder);
    }

    #endregion
}
