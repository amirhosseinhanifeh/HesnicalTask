using FluentValidation;
using HesnicalTask.Application.DTOs.Products;
using HesnicalTask.Application.DTOs.Reservations;
using HesnicalTask.Application.Features.Products.Commands.CreateProduct;
using HesnicalTask.Domain.Entities.Payments;
using HesnicalTask.Infrastructure.Persistence.DbContexts;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HesnicalTask.Api.Endpoints
{
    public static class PaymentEndpoints
    {
        public static IEndpointRouteBuilder MapPaymentEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/payments")
                           .WithTags("Payments");

            group.MapPost("/create", PaymentAsync)
                .WithName("Payment")
                .WithSummary("ثبت پرداخت");




            group.MapPost("/confirm", ConfirmAsync)
                .WithName("ConfirmPayment")
                .WithSummary("تایید پرداخت");


            group.MapGet("{id}", GetAsync)
    .WithName("Get")
    .WithSummary("دریافت پرداخت");

            return group;
        }

        private static async Task<IResult> PaymentAsync(
    [FromBody] ReserveSeatRequest request,
    [FromServices] AppDbContext appDbContext,
    CancellationToken cancellationToken)
        {

            using var transaction = await appDbContext.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                await appDbContext.Payments.AddAsync(new Payment
                {
                    RefrenceCode = "Hes-" + Random.Shared.Next(50000, 99999),
                    Status = PaymentStatus.Pending,
                    UserId = 1
                }, cancellationToken);
                await appDbContext.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);
            }
            catch (Exception)
            {
                await transaction.RollbackAsync(cancellationToken);
            }


            return Results.Ok(); // خروجی 200 همراه با لیست محصولات
        }

        private static async Task<IResult> GetAsync(
    long id,
    [FromServices] AppDbContext appDbContext,
    CancellationToken cancellationToken)
        {

            var payment = await appDbContext.Payments
                .Where(x=>x.Id==id)
                .Select(x => new
                {
                    Status = x.Status,
                    x.ConfirmedAt,
                    x.Id,
                    x.RefrenceCode,
                }).FirstOrDefaultAsync(cancellationToken);
            return Results.Ok(payment);
        }
        private static async Task<IResult> ConfirmAsync(
[FromBody] string refrenceCode,
[FromServices] AppDbContext appDbContext,
CancellationToken cancellationToken)
        {

            using var transaction = await appDbContext.Database.BeginTransactionAsync(cancellationToken);
            try
            {
                var payment = await appDbContext.Payments.FirstOrDefaultAsync(x => x.RefrenceCode == refrenceCode, cancellationToken);
                if (payment == null)
                    throw new Exception("پرداخت یافت نشد");

                payment.Confirm();

                var subscription = await appDbContext.Subscriptions.FirstOrDefaultAsync(cancellationToken);

                if (subscription == null)
                    throw new Exception("اشتراکی یافت نشد");

                var user = await appDbContext.Users.FirstOrDefaultAsync(x => x.Id == payment.UserId, cancellationToken);

                user.SubscriptionId = subscription.Id;

                user.Subscriptions = [];
                user.Subscriptions.Add(subscription);

                await appDbContext.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);
            }
            catch (Exception)
            {
                await transaction.RollbackAsync(cancellationToken);
            }


            return Results.Ok(); // خروجی 200 همراه با لیست محصولات
        }
    }

}
