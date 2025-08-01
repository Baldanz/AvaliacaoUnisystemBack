using AutoMapper;
using Unisystem.Avaliacao.Domain.Entities.Security;

namespace Unisystem.Avaliacao.Application.Handlers.Auth.Login.Authentication;

public sealed class LoginProfile : Profile
{
    #region contructors

    /// <summary>
    /// Initializes a new instance of the <see cref="LoginProfile"/> class
    /// </summary>
    public LoginProfile()
    {
        CreateMap<LoginEntity, LoginResult>();
    }

    #endregion
}
