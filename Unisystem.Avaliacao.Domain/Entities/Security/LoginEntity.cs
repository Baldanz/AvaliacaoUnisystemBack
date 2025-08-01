using Unisystem.Avaliacao.Domain.Ports.Security;

namespace Unisystem.Avaliacao.Domain.Entities.Security;

public class LoginEntity : ILoginEntity
{
	#region properties

	public string UserLogin { get; set; } = string.Empty;
	public string UserName { get; set; } = string.Empty;
    public string UserSurname { get; set; } = string.Empty;
    public string UserRole { get; set; } = string.Empty;
    public string UserPassword { get; set; } = string.Empty;

	#endregion

	#region interface implementation

	string ILoginEntity.UserLogin => UserLogin;
	string ILoginEntity.UserName => UserName;
    string ILoginEntity.UserSurname => UserSurname;
    string ILoginEntity.UserRole => UserRole;
    string ILoginEntity.UserPassword => UserPassword;

    #endregion
}

public static class LoginEntityFactory
{
    /// <summary>
    /// Creates a new instance of LoginEntity with the specified parameters.
    /// </summary>
    /// <param name="userLogin">login</param>
    /// <param name="userName">users name</param>
    /// <param name="userRole">user role</param>
    /// <returns>gets the model to generate token</returns>
	public static LoginEntity GetEntity(string userLogin, string userName, string userRole)
		=> new LoginEntity
        {
            UserLogin = userLogin,
            UserName = userName,
            UserRole = userRole
        };
}
