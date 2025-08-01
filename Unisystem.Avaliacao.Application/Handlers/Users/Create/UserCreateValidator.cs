using FluentValidation;
using Unisystem.Avaliacao.Domain.Validation;

namespace Unisystem.Avaliacao.Application.Handlers.Users.Create;

public class UserCreateValidator : AbstractValidator<UserCreateCommand>
{
    /// <summary>
    /// validation for an user creation in LDAP
    /// </summary>
    public UserCreateValidator()
    {
        RuleFor(user => user.UserName).NotEmpty().Length(3, 50).WithMessage("Nome do usuário é obrigatório");
        RuleFor(user => user.UserEmail).SetValidator(new EmailValidator());
    }
}
