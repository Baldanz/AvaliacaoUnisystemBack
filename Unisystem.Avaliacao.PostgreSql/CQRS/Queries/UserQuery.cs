using Dapper;
using Unisystem.Avaliacao.Domain.Entities.User;
using Unisystem.Avaliacao.Domain.Ports.Repositories.Sql;

namespace Unisystem.Avaliacao.PostgreSql.CQRS.Queries;

public class UserQuery : IQuery<UserEntity>
{
    #region attributes

    private readonly PostgreSqlSession _dbSession;

    #endregion

    #region constructor

    /// <summary>
    /// UserQuery class constructor
    /// </summary>
    /// <param name="dbSession">gets th database session to have the database connection active</param>
    /// <exception cref="ArgumentNullException"></exception>
    public UserQuery(PostgreSqlSession dbSession)
    {
        _dbSession = dbSession ?? throw new ArgumentNullException(nameof(dbSession));
    }

    #endregion

    #region methods

    /// <summary>
    /// gets all useres registered in database
    /// </summary>
    /// <param name="cancellationToken">operation to be cancelled if exception occurs</param>
    /// <returns>returns all useres registered</returns>
    public async Task<IEnumerable<UserEntity>> GetAllAsync(CancellationToken cancellationToken = default)
        => await _dbSession.Connection.QueryAsync<UserEntity>($"{Query}", cancellationToken);

    #endregion

    #region properties

    private string Query => @"SELECT ""Id"", ""UserName"", ""UserEmail"", ""CreatedAt"", ""UpdatedAt"" FROM public.""Users"" ";

    #endregion
}