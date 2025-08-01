using Unisystem.Avaliacao.Domain.Ports.Security;

namespace Unisystem.Avaliacao.Common.Security;

public interface IJwtTokenGenerator
{
    #region methods

    string GenerateToken(ILoginEntity login);

    #endregion
}
