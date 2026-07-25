using FluentValidation;
using HesnicalTask.Application.DTOs.Products;
using HesnicalTask.Application.DTOs.Reservations;
using HesnicalTask.Application.Features.Products.Commands.CreateProduct;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HesnicalTask.Api.Endpoints.Reservations
{
    public static class ReservationEndpoints
    {
        public static IEndpointRouteBuilder MapReserveEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/reserve")
                           .WithTags("Reservations");

            group.MapPost("/", ReserveAsync).WithName("Reserve")
                .WithSummary("رزرو صندلی");

            return group;
        }

        private static async Task<IResult> ReserveAsync(
    [FromBody] ReserveSeatRequest request,
    ISender mediator,
    CancellationToken cancellationToken)
        {

            var result = await mediator.Send(new ReserveSeatCommand(request.UserId), cancellationToken);
            if (result.IsSuccess)
            {
                return Results.Ok(result); // خروجی 200 همراه با لیست محصولات
            }

            return Results.BadRequest(result.Errors); // خروجی 400 در صورت خطا
        }
    }
}
