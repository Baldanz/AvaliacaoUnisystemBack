using Unisystem.Avaliacao.Common.Validation;

namespace Unisystem.Avaliacao.Api.Common;

public class ApiResponse
{
    #region properties

    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public IEnumerable<ValidationErrorDetail> Errors { get; set; } = [];

    #endregion
}
