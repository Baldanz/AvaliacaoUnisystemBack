using FluentValidation;
using Unisystem.Avaliacao.Application.Handlers.Auth.Login.Authentication;

namespace Unisystem.Avaliacao.Application.Handlers.Auth.Login.Create;

public class LoginCreateValidator : AbstractValidator<LoginCreateCommand>
{
    #region constructors

    /// <summary>
    /// initializes a new instance of the <see cref="LoginCreateValidator"/> class
    /// </summary>
    public LoginCreateValidator()
    {
        RuleFor(x => x.UserLogin)
            .NotEmpty()
            .WithMessage("Login é obrigatóriO.");

        RuleFor(x => x.UserName)
            .NotEmpty()
            .WithMessage("Nome é obrigatório.");

        RuleFor(x => x.UserSurname)
            .NotEmpty()
            .WithMessage("Sobrenome é obrigatório.");

        RuleFor(x => x.UserPassword)
            .NotEmpty()
            .WithMessage("Senha é obrigatória.");

        RuleFor(x => x.UserRole)
            .NotEmpty()
            .WithMessage("Papel do usuário é obrigatório.");
    }

    #endregion
}
