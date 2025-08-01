namespace Unisystem.Avaliacao.Application.Handlers.Auth.Login.Authentication;

public class LoginResult
{
    #region properties

    public string Token { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string UserSurname { get; set; } = string.Empty;
    public string UserRole { get; set; } = string.Empty;

    #endregion
}
