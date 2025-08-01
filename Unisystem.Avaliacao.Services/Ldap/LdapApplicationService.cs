using Microsoft.Extensions.Options;
using Novell.Directory.Ldap;
using Unisystem.Avaliacao.Common.Security;

namespace Unisystem.Avaliacao.Services.Ldap;

public class LdapApplicationService : ILdapApplicationService
{
    #region attributes

    private readonly LdapSettings _settings;
    private readonly IPasswordEncryption _passwordEncryption;

    #endregion

    #region constructor

    /// <summary>
    /// LdapService class constructor
    /// </summary>
    /// <param name="options">ldap settigns</param>
    public LdapApplicationService(IOptions<LdapSettings> options,
        IPasswordEncryption passwordEncryption)
    {
        _settings = options.Value;
        _passwordEncryption = passwordEncryption ?? throw new ArgumentNullException(nameof(passwordEncryption));
    }

    #endregion

    #region methods

    /// <summary>
    /// Creates a new user in the LDAP directory with the provided details.
    /// </summary>
    /// <param name="userLogin">user login</param>
    /// <param name="userSurname">user surname</param>
    /// <param name="userName">user name</param>
    /// <param name="userPassword">user password</param>
    /// <param name="userRole">user role</param>
    /// <param name="cancellationToken">cancel operation when an exception is thrown</param>
    public async Task CreateLdapUser(string userName, string userSurname, string userLogin, string userPassword, string userRole, CancellationToken cancellationToken)
    {
        using var conn = new LdapConnection();
        await conn.ConnectAsync(_settings.Server, _settings.Port, cancellationToken);
        await conn.BindAsync(_settings.Username, _settings.Password, cancellationToken);

        var usersOuDn = $"ou=users,{_settings.BaseDn}";
        var userDn = $"uid={userLogin},{usersOuDn}";

        // Sempre tenta criar a OU — ignora se já existir
        try
        {
            var ouAttributes = new LdapAttributeSet
        {
            new LdapAttribute("objectClass", "organizationalUnit"),
            new LdapAttribute("ou", "users")
        };
            var ouEntry = new LdapEntry(usersOuDn, ouAttributes);
            await conn.AddAsync(ouEntry, cancellationToken);
        }
        catch (LdapException ex) when (ex.ResultCode == LdapException.EntryAlreadyExists)
        {
            // OU já existe, tudo certo
        }

        // Cria o usuário
        var attributes = new LdapAttributeSet
        {
            new LdapAttribute("objectClass", new[] { "inetOrgPerson" }),
            new LdapAttribute("cn", userName),
            new LdapAttribute("sn", userSurname),
            new LdapAttribute("uid", userLogin),
            new LdapAttribute("userPassword", _passwordEncryption.HashPassword(userPassword)),          
            new LdapAttribute("title", userRole)
        };

        var entry = new LdapEntry(userDn, attributes);
        await conn.AddAsync(entry, cancellationToken);

        conn.Disconnect();
    }


    /// <summary>
    /// Checks if a user exists in the LDAP directory by their UID.
    /// </summary>
    /// <param name="uid">User ID to be checked in LDAP services</param>
    /// <param name="cancellationToken">Token to cancel the operation</param>
    /// <returns>Returns the user's attributes if found in LDAP</returns>
    public async Task<Dictionary<string, string>> UserExistsAsync(string uid, CancellationToken cancellationToken)
    {
        var attributes = new Dictionary<string, string>();
        var searchFilter = $"(uid={uid})";
        using var conn = new LdapConnection();

        try
        {
            await conn.ConnectAsync(_settings.Server, _settings.Port, cancellationToken);
            await conn.BindAsync(_settings.Username, _settings.Password, cancellationToken);

            var searchResults = await conn.SearchAsync(
                _settings.BaseDn,
                LdapConnection.ScopeSub,
                searchFilter,
                null,
                false,
                cancellationToken
            );

            var entry = await searchResults.NextAsync(cancellationToken);
            if (entry == null)
                return attributes;

            foreach (var attr in entry.GetAttributeSet())
            {
                if (attr != null)
                {
                    attributes[attr.Name] = attr.StringValue;
                }
            }
        }
        catch (LdapException ex) when (ex.ResultCode == LdapException.NoSuchObject)
        {
            return attributes;
        }
        catch (Exception ex)
        {
            cancellationToken.ThrowIfCancellationRequested();
            throw new Exception("Erro ao consultar usuário no LDAP.", ex);
        }
        finally
        {
            conn.Disconnect();
        }

        return attributes;
    }

    #endregion
}
