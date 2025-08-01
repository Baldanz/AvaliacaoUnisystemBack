namespace Unisystem.Avaliacao.Domain.Ports.Security;

public interface ILoginEntity
{
	#region properties

	public string UserLogin { get; }
    public string UserName { get; }
    public string UserSurname { get; }
    public string UserRole { get; }
    public string UserPassword { get; }

    #endregion
}
