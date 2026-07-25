using FluentResults;
using HesnicalTask.Application.DTOs.Products;
using HesnicalTask.Application.Mappings.Products;
using HesnicalTask.Domain.Entities.Products;
using HesnicalTask.Domain.Entities.Reservation;
using HesnicalTask.Infrastructure.Persistence;
using HesnicalTask.Infrastructure.Persistence.DbContexts;
using HesnicalTask.Infrastructure.Persistence.Repositories.Products;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HesnicalTask.Application.Features.Products.Commands.CreateProduct
{
    public class ReserveSeatHandler(AppDbContext _context) : IRequestHandler<ReserveSeatCommand, Result>
    {
        private static readonly SemaphoreSlim _lock = new SemaphoreSlim(1);
        public async Task<Result> Handle(ReserveSeatCommand request, CancellationToken cancellationToken)
        {

            await _lock.WaitAsync(cancellationToken);

            await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
            try
            {


                var seat =
                    await _context.Seats
                    .FromSqlRaw("""
                SELECT *
                FROM Seats WITH (UPDLOCK, ROWLOCK)
                WHERE Id = 1
            """)
                    .FirstAsync(cancellationToken);

                if (seat == null)
                    throw new ArgumentException("صندلی موجود نیست");

                if (seat.IsReserved)
                    throw new Exception("صندلی vip رزرو شده است.");

                seat.Reserve(request.UserId);

                await _context.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                return Result.Ok();
            }
            catch(Exception e)
            {
                await transaction.RollbackAsync(cancellationToken);
                return Result.Fail(e.Message);

            }
            finally
            {
                _lock.Release();

            }
        }

    }
}
