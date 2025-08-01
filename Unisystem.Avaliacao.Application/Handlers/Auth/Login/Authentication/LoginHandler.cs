using FluentValidation;
using MediatR;
using Unisystem.Avaliacao.Common.Security;
using Unisystem.Avaliacao.Domain.Entities.Security;
using Unisystem.Avaliacao.Services.Ldap;

namespace Unisystem.Avaliacao.Application.Handlers.Auth.Login.Authentication;

public class LoginHandler : IRequestHandler<LoginCommand, LoginResult>
{
	#region attributes

	private readonly ILdapApplicationService _ldapApplicationService;
	private readonly IPasswordEncryption _passwordEncryption;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    #endregion

    #region constructor

    /// <summary>
    /// LoginHandler class constructor
    /// </summary>
    /// <param name="ldapApplicationService">ldap service to get registere</param>
    /// <param name="passwordEncryption">password encryption to get from LDAP</param>
    /// <param name="jwtTokenGenerator">prepare a JWT pattern token</param>
    public LoginHandler(
        ILdapApplicationService ldapApplicationService,
        IPasswordEncryption passwordEncryption,
        IJwtTokenGenerator jwtTokenGenerator)
    {
        _ldapApplicationService = ldapApplicationService;
        _passwordEncryption = passwordEncryption;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    #endregion

    #region methods

    /// <summary>
    /// Handles the login command by verifying user credentials against the LDAP directory and generating a JWT token if successful.
    /// </summary>
    /// <param name="request">request parameters</param>
    /// <param name="cancellationToken">used to cancel the operation when exception's thrown</param>
    /// <returns>returns the JWT token</returns>
    /// <exception cref="UnauthorizedAccessException">exception if user not found</exception>
    public async Task<LoginResult> Handle(LoginCommand request, 
        CancellationToken cancellationToken)
    {
        var validator = new LoginValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var userExists = await _ldapApplicationService.UserExistsAsync(request.UserLogin, cancellationToken);

        if (userExists == null || !userExists.ContainsKey("uid"))
            throw new UnauthorizedAccessException("Usuário não existe.");

        var hashedPassword = userExists["userPassword"];
        
        if (!_passwordEncryption.VerifyHashedPassword(request.UserPassword, hashedPassword))
            throw new UnauthorizedAccessException("Senha inválida.");

        var userLogin = userExists.GetValueOrDefault("uid", string.Empty);
        var userName  = userExists.GetValueOrDefault("cn", string.Empty);
        var userSunrname = userExists.GetValueOrDefault("sn", string.Empty);
        var userRole  = userExists.GetValueOrDefault("title", string.Empty);

        // Generate a JWT token for the authenticated user
        var token = _jwtTokenGenerator.GenerateToken(new LoginEntity
         {
             UserLogin = userLogin,
             UserName  = userName,
             UserSurname = userSunrname,
             UserRole  = userRole
        });

        return new LoginResult
        {
            Token = token,
            UserName = userName,
            UserSurname = userSunrname,
            UserRole = userRole
        };
    }

    #endregion
}
