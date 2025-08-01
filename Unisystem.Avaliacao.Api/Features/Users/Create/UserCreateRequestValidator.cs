using FluentValidation;
using Unisystem.Avaliacao.Domain.Validation;

namespace Unisystem.Avaliacao.Api.Features.Users.Create;

public class UserCreateRequestValidator : AbstractValidator<UserCreateRequest>
{
    /// <summary>
    /// validation for an user creation in LDAP
    /// </summary>
    public UserCreateRequestValidator()
    {
        RuleFor(user => user.UserName).NotEmpty().Length(3, 50).WithMessage("Nome do usuário é obrigatório");
        RuleFor(user => user.UserEmail).SetValidator(new EmailValidator());
    }
}
