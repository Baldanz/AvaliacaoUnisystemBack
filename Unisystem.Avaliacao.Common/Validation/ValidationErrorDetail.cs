using FluentValidation.Results;

namespace Unisystem.Avaliacao.Common.Validation;

public class ValidationErrorDetail
{
    #region methods

    /// <summary>
    /// details the validation when fails
    /// </summary>
    /// <param name="validationFailure">gets the validation failure from validation operation</param>
    public static explicit operator ValidationErrorDetail(ValidationFailure validationFailure)
    {
        return new ValidationErrorDetail
        {
            Detail = validationFailure.ErrorMessage,
            Error = validationFailure.ErrorCode
        };
    }

    #endregion

    #region properties

    public string Error { get; init; } = string.Empty;
    public string Detail { get; init; } = string.Empty;

    #endregion

}
