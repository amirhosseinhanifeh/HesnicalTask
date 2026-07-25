using FluentValidation;

namespace HesnicalTask.Application.Features.Sample;

public class CreateSampleValidator
    : AbstractValidator<CreateSampleCommand>
{
    public CreateSampleValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MinimumLength(3);
    }
}
