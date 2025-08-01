using FluentValidation;

namespace Unisystem.Avaliacao.Api.Features.Authentication.Login;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
	#region constructors

	public LoginRequestValidator()
    {
        RuleFor(x => x.UserLogin)
            .NotEmpty()
            .WithMessage("Login é obrigatório.");

        RuleFor(x => x.UserPassword)
            .NotEmpty()
            .WithMessage("Senha é obrigatória.");
    }

    #endregion
}
