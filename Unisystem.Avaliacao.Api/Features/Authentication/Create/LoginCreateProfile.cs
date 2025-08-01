using AutoMapper;
using Unisystem.Avaliacao.Application.Handlers.Auth.Login.Create;

namespace Unisystem.Avaliacao.Api.Features.Authentication.Create;

public class LoginCreateProfile : Profile
{
    #region constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="LoginCreateProfile"/> class.
    /// </summary>
    public LoginCreateProfile()
    {
        CreateMap<LoginCreateRequest, LoginCreateCommand>();
        CreateMap<LoginCreateResult, LoginCreateResponse>();
    }

    #endregion
}
