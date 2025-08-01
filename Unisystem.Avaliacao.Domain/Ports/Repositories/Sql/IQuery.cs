namespace Unisystem.Avaliacao.Domain.Ports.Repositories.Sql;

public interface IQuery<T> where T : class
{
    #region methods

    Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);

    #endregion
}
