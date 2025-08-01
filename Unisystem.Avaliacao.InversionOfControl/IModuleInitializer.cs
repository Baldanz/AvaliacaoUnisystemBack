using Microsoft.AspNetCore.Builder;

namespace Unisystem.Avaliacao.InversionOfControl;

public interface IModuleInitializer
{
    #region methods
    void Initialize(WebApplicationBuilder builder);

    #endregion
}
