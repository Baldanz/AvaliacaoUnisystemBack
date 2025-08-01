using AutoMapper;
using MediatR;
using Unisystem.Avaliacao.Domain.Entities.User;
using Unisystem.Avaliacao.Domain.Ports.Repositories.Sql;

namespace Unisystem.Avaliacao.Application.Handlers.Users.List;

public class UserListHandler : IRequestHandler<UserListCommand, IEnumerable<UserListResult>>
{
    #region attributes

    private readonly IMapper _mapper;
    private readonly IQuery<UserEntity> _query;

    #endregion

    #region constructors

    /// <summary>
    /// UserListHandler class constructor
    /// </summary>
    /// <param name="mapper">mapper to map between domain and application models</param>
    /// <param name="query">query to get the user</param>
    public UserListHandler(IMapper mapper, IQuery<UserEntity> query)
    {
        _mapper = mapper;
        _query = query;
    }

    #endregion

    #region methods

    /// <summary>
    /// Handles the UserListCommand to retrieve a list of users.
    /// </summary>
    /// <param name="request">user data collection to create user</param>
    /// <param name="cancellationToken">cancel when operation throws exception</param>
    /// <returns>returns the user records</returns>
    public async Task<IEnumerable<UserListResult>> Handle(UserListCommand request, CancellationToken cancellationToken)
    {
        var userQueryResult = await _query.GetAllAsync(cancellationToken);
        return userQueryResult == null
            ? throw new KeyNotFoundException("Nenhum usuário encontrado")
            : _mapper.Map<IEnumerable<UserListResult>>(userQueryResult);
    }

    #endregion
}