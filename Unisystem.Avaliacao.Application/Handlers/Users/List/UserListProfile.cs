using AutoMapper;
using Unisystem.Avaliacao.Domain.Entities.User;

namespace Unisystem.Avaliacao.Application.Handlers.Users.List;

public class UserListProfile : Profile
{
	#region constructors

	public UserListProfile()
	{
        CreateMap<UserListCommand, UserEntity>();
        CreateMap<UserEntity, UserListResult>();
    }

	#endregion
}
