namespace Unisystem.Avaliacao.Application.Handlers.Users.Create;

public class UserCreateResult
{
	#region properties

	public Guid Id { get;set; }
    public string UserName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    #endregion
}
