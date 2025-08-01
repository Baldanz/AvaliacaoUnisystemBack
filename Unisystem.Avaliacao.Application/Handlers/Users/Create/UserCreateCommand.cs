using MediatR;

namespace Unisystem.Avaliacao.Application.Handlers.Users.Create;

public record UserCreateCommand : IRequest<UserCreateResult>
{
    #region properties

    public string UserName { get; set; } = string.Empty; 
    public string UserEmail { get; set; } = string.Empty;
	

    #endregion
}
