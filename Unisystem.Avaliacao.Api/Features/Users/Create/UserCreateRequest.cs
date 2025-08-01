namespace Unisystem.Avaliacao.Api.Features.Users.Create;

public class UserCreateRequest
{
    #region properties

    public string UserName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;

    #endregion
}
