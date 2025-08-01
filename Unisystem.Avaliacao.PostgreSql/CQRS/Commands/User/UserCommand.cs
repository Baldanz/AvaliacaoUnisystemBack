using Unisystem.Avaliacao.Domain.Entities.User;
using Unisystem.Avaliacao.Domain.Ports.Repositories.Sql;

namespace Unisystem.Avaliacao.PostgreSql.CQRS.Commands.User;

public class UserCommand : ICommand<UserEntity>
{
    #region attributes

    private readonly PostgreSqlContext _context;

    #endregion

    #region constructors

    /// <summary>
    /// UserCommand class constructor
    /// </summary>
    /// <param name="context">postgresql database context</param>
    public UserCommand(PostgreSqlContext context) 
        => _context = context;

    #endregion

    #region methods

    public async Task<UserEntity> CreateAsync(UserEntity p, CancellationToken cancellationToken = default)
    {
        await _context.Users.AddAsync(p, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return p;
    }

    #endregion

}