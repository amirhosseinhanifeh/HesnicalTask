using FluentResults;
using FluentValidation;
using MediatR;

namespace HesnicalTask.Application.Behaviors;

public class ValidationBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);
        var failures = _validators
            .Select(v => v.Validate(context))
            .SelectMany(v => v.Errors)
            .Where(e => e != null)
            .ToList();

        if (failures.Any())
        {
            var errors = failures
                .Select(f => new Error(f.ErrorMessage));

            return (dynamic)Result.Fail(errors);
        }

        return await next();
    }
}
