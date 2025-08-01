using FluentValidation.Results;

namespace Unisystem.Avaliacao.Common.Validation;

public class ValidationResultDetail
{
    #region constructors

    /// <summary>
    /// ValidationResultDetail class constructor
    /// </summary>
    /// <param name="validationResult">the result of validation from the valid data</param>
    public ValidationResultDetail(ValidationResult validationResult)
    {
        IsValid = validationResult.IsValid;
        Errors = validationResult.Errors.Select(o => (ValidationErrorDetail)o);
    }

    #endregion

    #region properties

    public bool IsValid { get; set; }
    public IEnumerable<ValidationErrorDetail> Errors { get; set; } = [];

    #endregion
}
