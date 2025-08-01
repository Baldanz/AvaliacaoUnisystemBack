namespace Unisystem.Avaliacao.Api.Features.Authentication.Create;

public class LoginCreateResponse
{
    #region properties

    public string UserLogin { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public string UserSurname { get; set; } = string.Empty;

    public string UserRole { get; set; } = string.Empty;

    #endregion
}
