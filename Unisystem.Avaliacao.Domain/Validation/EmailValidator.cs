using FluentValidation;
using System.Text.RegularExpressions;

namespace Unisystem.Avaliacao.Domain.Validation;

public class EmailValidator : AbstractValidator<string>
{
    #region constructors

    public EmailValidator()
    {
        RuleFor(email => email)
            .NotEmpty()
            .WithMessage("O endereeço de e-mail é obrigatório.")
            .MaximumLength(100)
            .WithMessage("O endereço de e-mail não pode ser maior que 100 caracteres.")
            .Must(BeValidEmail)
            .WithMessage("Endereço de e-mail inválido.");
    }

    #endregion

    #region methods

    private bool BeValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        var regex = new Regex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
        return regex.IsMatch(email);
    }

    #endregion
}
