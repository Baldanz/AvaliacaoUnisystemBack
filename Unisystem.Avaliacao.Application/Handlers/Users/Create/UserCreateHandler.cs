using AutoMapper;
using FluentValidation;
using MediatR;
using Unisystem.Avaliacao.Domain.Entities.User;
using Unisystem.Avaliacao.Domain.Ports.Repositories.Sql;

namespace Unisystem.Avaliacao.Application.Handlers.Users.Create;

public class UserCreateHandler : IRequestHandler<UserCreateCommand, UserCreateResult>
{
    #region attributes

    private readonly IMapper _mapper;
    private readonly ICommand<UserEntity> _command;
    private readonly IQuery<UserEntity> _query;

    #endregion

    #region constructors

    /// <summary>
    /// UserCreateHandler class constructor
    /// </summary>
    /// <param name="mapper">mapper to map between domain and application models</param>
    /// <param name="command">command to register useer</param>
    /// <param name="query">query to get the user</param>
    public UserCreateHandler(IMapper mapper, 
        ICommand<UserEntity> command, 
        IQuery<UserEntity> query)
    {
        _mapper = mapper;
        _command = command;
        _query = query;
    }

    #endregion

    #region methods

    /// <summary>
    /// Handles the UserCreateCommand to create a new user.
    /// </summary>
    /// <param name="request">user data collection to create user</param>
    /// <param name="cancellationToken">cancel when operation throws exception</param>
    /// <returns>returns the user data created</returns>
    /// <exception cref="ValidationException">validation exception thrown</exception>
    public async Task<UserCreateResult> Handle(UserCreateCommand request, CancellationToken cancellationToken)
    {
        var validator = new UserCreateValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
     
        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var userQueryResult = await _query.GetAllAsync(cancellationToken);
        var userResult = userQueryResult.FirstOrDefault(x => x.UserEmail == request.UserEmail);

        if (userResult != null)
            throw new ValidationException($@"E-mail { userResult.UserEmail } cadastrado para o usuário {userResult.UserName}");
        else
        {
            var user = _mapper.Map<UserEntity>(request);
            var userCreateResult = await _command.CreateAsync(user, cancellationToken);

            userQueryResult = await _query.GetAllAsync(cancellationToken);
            userResult = userQueryResult.FirstOrDefault(x => x.UserEmail == request.UserEmail);

            return _mapper.Map<UserCreateResult>(userResult);
        }
    }

    #endregion
}
