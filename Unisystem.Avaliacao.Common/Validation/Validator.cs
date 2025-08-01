using FluentValidation;

namespace Unisystem.Avaliacao.Common.Validation;

public static class Validator
{
    #region methods

    /// <summary>
    /// Validates the instance of type T using the appropriate validator.
    /// </summary>
    /// <typeparam name="T">property class by reflection reading process</typeparam>
    /// <param name="instance">instance of a class by reflection</param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException">gets the invalid operation</exception>
    public static async Task<IEnumerable<ValidationErrorDetail>> ValidateAsync<T>(T instance)
    {
        Type validatorType = typeof(IValidator<>).MakeGenericType(typeof(T));

        if (Activator.CreateInstance(validatorType) is not IValidator validator)
        {
            throw new InvalidOperationException($"No validator found for: {typeof(T).Name}");
        }

        var result = await validator.ValidateAsync(new ValidationContext<T>(instance));

        if (!result.IsValid)
        {
            return result.Errors.Select(o => (ValidationErrorDetail)o);
        }

        return [];
    }

    #endregion
}
