namespace Unisystem.Avaliacao.Api.Features.Authentication.Login;

public class LoginRequest
{
    #region properties

    public string UserLogin { get; set; } = string.Empty;
    public string UserPassword { get; set; } = string.Empty;

    #endregion
}
