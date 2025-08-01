using AutoMapper;
using Unisystem.Avaliacao.Application.Handlers.Users.List;

namespace Unisystem.Avaliacao.Api.Controllers.Users.List;

public class UserListProfile : Profile
{
	#region construtores

	public UserListProfile()
    {
        CreateMap<UserListRequest, UserListCommand>();
        CreateMap<UserListResult, IEnumerable<UserListResponse>>();
    }

    #endregion
}
