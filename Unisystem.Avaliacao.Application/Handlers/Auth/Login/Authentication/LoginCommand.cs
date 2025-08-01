using MediatR;

namespace Unisystem.Avaliacao.Application.Handlers.Auth.Login.Authentication;

public class LoginCommand : IRequest<LoginResult>
{
    #region properties

    public string UserLogin { get; set; } = string.Empty;
    public string UserPassword { get; set; } = string.Empty;

    #endregion
}
