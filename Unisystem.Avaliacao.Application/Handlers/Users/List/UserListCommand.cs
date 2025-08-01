using MediatR;

namespace Unisystem.Avaliacao.Application.Handlers.Users.List;

public record UserListCommand : IRequest<IEnumerable<UserListResult>> { }
