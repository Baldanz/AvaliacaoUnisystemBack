namespace Unisystem.Avaliacao.Domain.Ports.Repositories.Sql;

public interface ICommand<T> where T : class
{
    #region methods

    Task<T> CreateAsync(T p, CancellationToken cancellationToken = default);

    #endregion
}
