using AutoMapper;
using Unisystem.Avaliacao.Application.Handlers.Users.Create;

namespace Unisystem.Avaliacao.Api.Features.Users.Create;

public class UserCreateProfile : Profile
{
    #region constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="UserCreateProfile"/> class.
    /// </summary>
    public UserCreateProfile()
    {
        CreateMap<UserCreateRequest, UserCreateCommand>();
        CreateMap<UserCreateResult, UserCreateResponse>();
    }

    #endregion
}
