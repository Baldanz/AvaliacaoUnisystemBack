namespace Unisystem.Avaliacao.Services.Ldap;

public interface ILdapApplicationService
{
    #region methods
    Task CreateLdapUser(string userName, string userSurname, string userLogin, string userPassword, string userRole, CancellationToken cancellationToken);
    Task<Dictionary<string, string>> UserExistsAsync(string uid, CancellationToken cancellationToken);

    #endregion
}
