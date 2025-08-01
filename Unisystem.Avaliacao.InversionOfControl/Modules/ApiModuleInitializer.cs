using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Unisystem.Avaliacao.InversionOfControl.Modules;

public class ApiModuleInitializer : IModuleInitializer
{
    #region methods

    public void Initialize(WebApplicationBuilder builder)
    {
        builder.Services.AddControllers();
        builder.Services.AddHealthChecks();
    }

    #endregion
}
