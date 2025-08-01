using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Unisystem.Avaliacao.Api.Common;
using Unisystem.Avaliacao.Api.Controllers.Users.List;
using Unisystem.Avaliacao.Api.Features.Users.Create;
using Unisystem.Avaliacao.Application.Handlers.Users.Create;
using Unisystem.Avaliacao.Application.Handlers.Users.List;

namespace Unisystem.Avaliacao.Api.Features.Users
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : BaseController
    {
        #region attributes

        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        #endregion

        #region constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="UserController"/> class.
        /// </summary>
        /// <param name="mediator">prepare the handle delegation</param>
        /// <param name="mapper">object mapping</param>
        public UserController(IMediator mediator, IMapper mapper) 
        { 
            _mediator = mediator;
            _mapper = mapper;
        }

        #endregion

        #region methods

        /// <summary>
        /// Creates a new user
        /// </summary>
        /// <param name="request">The user creation request</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The created user details</returns>
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        [ProducesResponseType(typeof(ApiResponseWithData<UserCreateResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateUser([FromBody] UserCreateRequest request, CancellationToken cancellationToken)
        {
            var validator = new UserCreateRequestValidator();
            var validationResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

            var command = _mapper.Map<UserCreateCommand>(request);
            var response = await _mediator.Send(command, cancellationToken);
            
            return Created(string.Empty, new ApiResponseWithData<UserCreateResponse>
            {
                Success = true,
                Message = "Usuário criado com sucesso",
                Data = _mapper.Map<UserCreateResponse>(response)
            });             
        }

        /// <summary>
        /// Retrieves a user by their ID
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The user details if found</returns>
        [HttpGet]
        [Authorize(Roles = "Administrador")]
        [ProducesResponseType(typeof(ApiResponseWithData<IEnumerable<UserListResponse>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ListUser([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
        {
            var request = new UserListRequest();
            var command = _mapper.Map<UserListCommand>(request);
            var response = await _mediator.Send(command, cancellationToken);
            var result = response.ToList();
            var paginatedList = new PaginatedList<UserListResult>(result, result.Count, pageNumber, pageSize);

            return OkPaginated(paginatedList);
        }

        #endregion
    }
}
