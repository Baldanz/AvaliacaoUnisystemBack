namespace Unisystem.Avaliacao.Common.Security;

public interface IPasswordEncryption
{
    #region methods

    string HashPassword(string password);
    bool VerifyHashedPassword(string password, string hashedPassword);

    #endregion
}
