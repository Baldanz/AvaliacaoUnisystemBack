namespace Unisystem.Avaliacao.Services.Ldap;

public class LdapSettings
{
    #region properties
    public string Server { get; set; } = default!;
    public int Port { get; set; }
    public string BaseDn { get; set; } = default!;
    public string Username { get; set; } = default!;
    public string Password { get; set; } = default!;

    #endregion
}
