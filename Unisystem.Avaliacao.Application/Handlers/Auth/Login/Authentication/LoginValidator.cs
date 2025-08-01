using FluentValidation;

namespace Unisystem.Avaliacao.Application.Handlers.Auth.Login.Authentication;

public class LoginValidator : AbstractValidator<LoginCommand>
{
    #region constructors

    public LoginValidator()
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
