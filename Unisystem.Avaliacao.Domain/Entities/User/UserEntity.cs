using Unisystem.Avaliacao.Domain.Entities.Common;
using Unisystem.Avaliacao.Domain.Ports.Common;
using Unisystem.Avaliacao.Domain.Ports.Users;

namespace Unisystem.Avaliacao.Domain.Entities.User;
public class UserEntity : BaseEntity, IExtendedEntity, IUserEntity
{
    #region properties

    public string UserName { get; set; } = string.Empty;
    public string UserEmail { get; set; } = string.Empty;

    #endregion

    #region interface implementation

    string IExtendedEntity.Id => Id.ToString();
    string IUserEntity.UserName => UserName;
    string IUserEntity.UserEmail => UserEmail;
    DateTime IExtendedEntity.CreatedAt => CreatedAt;
    DateTime? IExtendedEntity.UpdatedAt => UpdatedAt;

    #endregion
}