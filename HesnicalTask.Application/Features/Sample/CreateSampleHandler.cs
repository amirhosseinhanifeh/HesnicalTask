using FluentResults;
using MediatR;
using HesnicalTask.Infrastructure.Persistence.DbContexts;

namespace HesnicalTask.Application.Features.Sample;

public class CreateSampleHandler(AppDbContext dbContext)
        : IRequestHandler<CreateSampleCommand, Result<Guid>>
{

    public async Task<Result<Guid>> Handle(
        CreateSampleCommand request,
        CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Ok(Guid.NewGuid());
    }
}
