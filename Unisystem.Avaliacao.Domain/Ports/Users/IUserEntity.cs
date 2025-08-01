namespace Unisystem.Avaliacao.Domain.Ports.Users;

public interface IUserEntity
{
	#region properties

	public string UserName { get; }
    public string UserEmail { get; }

    #endregion
}
