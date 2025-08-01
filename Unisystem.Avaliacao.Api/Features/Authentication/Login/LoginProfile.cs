using AutoMapper;
using Unisystem.Avaliacao.Application.Handlers.Auth.Login.Authentication;

namespace Unisystem.Avaliacao.Api.Features.Authentication.Login;

public class LoginProfile : Profile
{
    public LoginProfile()
    {
        CreateMap<LoginRequest, LoginCommand>();
        CreateMap<LoginResult, LoginResponse>();
    }
}
