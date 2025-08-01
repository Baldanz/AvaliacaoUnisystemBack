using FluentValidation;

namespace Unisystem.Avaliacao.Api.Features.Authentication.Create;

public class LoginCreateRequestValidator : AbstractValidator<LoginCreateRequest>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="LoginCreateRequestValidator"/> class.
    /// </summary>
    public LoginCreateRequestValidator()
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
}
