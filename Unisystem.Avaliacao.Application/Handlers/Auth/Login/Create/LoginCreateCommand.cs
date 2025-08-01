using MediatR;

namespace Unisystem.Avaliacao.Application.Handlers.Auth.Login.Create;

public class LoginCreateCommand : IRequest<LoginCreateResult>
{
	#region properties

	public string UserLogin { get; set; } = string.Empty;
	public string UserName { get; set; } = string.Empty;
    public string UserSurname { get; set; } = string.Empty;
    public string UserPassword { get; set; } = string.Empty;
	public string UserRole { get; set; } = string.Empty;

    #endregion
}
