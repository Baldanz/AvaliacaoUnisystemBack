using AutoMapper;
using Unisystem.Avaliacao.Domain.Entities.User;

namespace Unisystem.Avaliacao.Application.Handlers.Users.Create;

public class UserCreateProfile : Profile
{
	#region constructors

	public UserCreateProfile()
	{
		CreateMap<UserCreateCommand, UserEntity>();
        CreateMap<UserEntity, UserCreateResult>();
    }

	#endregion
}
