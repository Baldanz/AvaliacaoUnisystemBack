using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Unisystem.Avaliacao.Api.Common;
using Unisystem.Avaliacao.Api.Features.Authentication.Create;
using Unisystem.Avaliacao.Api.Features.Authentication.Login;
using Unisystem.Avaliacao.Application.Handlers.Auth.Login.Authentication;
using Unisystem.Avaliacao.Application.Handlers.Auth.Login.Create;

namespace Unisystem.Avaliacao.Api.Features.Authentication
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : BaseController
    {
        #region attributes

        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        #endregion

        #region constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="LoginController"/> class.
        /// </summary>
        /// <param name="mediator">prepare the handle delegation</param>
        /// <param name="mapper">object mapping</param>
        public LoginController(IMediator mediator,
            IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        #endregion

        #region methods


        [HttpPost]
        [ProducesResponseType(typeof(ApiResponseWithData<LoginCreateResponse>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateLogin([FromBody] LoginCreateRequest request, CancellationToken cancellationToken)
        {
            var validator = new LoginCreateRequestValidator();
            var validationResult = await validator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

            var command = _mapper.Map<LoginCreateCommand>(request);
            var response = await _mediator.Send(command, cancellationToken);

            return Created(string.Empty, new ApiResponseWithData<LoginCreateResponse>
            {
                Success = true,
                Message = "Login criado com sucessso.",
                Data = _mapper.Map<LoginCreateResponse>(response)
            });
        }

        /// <summary>
        /// Retrieves a user by their ID
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>The user details if found</returns>
        [HttpGet("{login}/{password}")]
        [ProducesResponseType(typeof(ApiResponseWithData<LoginResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetLogin([FromRoute] string login, string password, CancellationToken cancellationToken = default)
        {
            var request = new LoginRequest() { UserLogin = login, UserPassword = password };
            var command = _mapper.Map<LoginCommand>(request);
            var response = await _mediator.Send(command, cancellationToken);

            return Created(string.Empty, new ApiResponseWithData<LoginResponse> {

                Success = true,
                Message = "Token gerado com sucesso",
                Data = _mapper.Map<LoginResponse>(response)

            });
        }

        #endregion
    }
}
