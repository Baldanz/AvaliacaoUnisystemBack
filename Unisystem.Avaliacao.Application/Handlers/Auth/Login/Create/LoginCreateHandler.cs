using FluentValidation;
using MediatR;
using Unisystem.Avaliacao.Application.Handlers.Auth.Login.Authentication;
using Unisystem.Avaliacao.Services.Ldap;

namespace Unisystem.Avaliacao.Application.Handlers.Auth.Login.Create;

public class LoginCreateHandler : IRequestHandler<LoginCreateCommand, LoginCreateResult>
{
    #region properties

    private readonly ILdapApplicationService _ldapApplicationService;

	#endregion

	#region constructors

	public LoginCreateHandler(ILdapApplicationService ldapApplicationService)
        => _ldapApplicationService = ldapApplicationService;

    #endregion

    #region methods

    public async Task<LoginCreateResult> Handle(LoginCreateCommand request, CancellationToken cancellationToken)
    {
        var validator = new LoginCreateValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        await _ldapApplicationService.CreateLdapUser(
            request.UserName,
            request.UserSurname,
            request.UserLogin,
            request.UserPassword,
            request.UserRole, 
            cancellationToken);

        var userExists = await _ldapApplicationService.UserExistsAsync(request.UserLogin, cancellationToken);
        var userResult = new LoginCreateResult();

        foreach (var user in userExists)
        {
            if (user.Key == "uid")
                userResult.UserLogin = user.Value;
            else if (user.Key == "cn")
                userResult.UserName = user.Value;
            else if (user.Key == "sn")
                userResult.UserSurname = user.Value;
            else if (user.Key == "title")
                userResult.UserRole = user.Value;
        }

        return userResult;
    }

    #endregion
}
