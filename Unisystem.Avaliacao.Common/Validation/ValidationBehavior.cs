using FluentValidation;
using MediatR;

namespace Unisystem.Avaliacao.Common.Validation
{
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    {
        #region attributes

        private readonly IEnumerable<IValidator<TRequest>> _validators;

        #endregion

        #region constructors

        /// <summary>
        /// ValidationBehavior class constructor
        /// </summary>
        /// <param name="validators"></param>
        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
            => _validators = validators;

        #endregion

        #region methods

        /// <summary>
        /// Validates the request using the provided validators before proceeding to the next handler in the pipeline.
        /// </summary>
        /// <param name="request">requester to handle operation</param>
        /// <param name="next">next delegation</param>
        /// <param name="cancellationToken">required when operation is about to be cancelled</param>
        /// <returns></returns>
        /// <exception cref="ValidationException">throws the exception</exception>
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (_validators.Any())
            {
                var context = new ValidationContext<TRequest>(request);

                var validationResults = await Task.WhenAll(
                    _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

                var failures = validationResults
                    .SelectMany(r => r.Errors)
                    .Where(f => f != null)
                    .ToList();

                if (failures.Count != 0)
                {
                    throw new ValidationException(failures);
                }
            }

            return await next();
        }

        #endregion
    }
}
