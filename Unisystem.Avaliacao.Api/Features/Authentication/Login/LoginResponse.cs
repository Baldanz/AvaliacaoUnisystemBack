namespace Unisystem.Avaliacao.Api.Features.Authentication.Login;

public class LoginResponse
{
    #region properties

    public string Token { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string UserSurname { get; set; } = string.Empty;
    public string UserRole { get; set; } = string.Empty;

    #endregion
}
