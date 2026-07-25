using FluentResults;
using MediatR;

namespace HesnicalTask.Application.Features.Sample;

public record CreateSampleCommand(string Name)
    : IRequest<Result<Guid>>;
