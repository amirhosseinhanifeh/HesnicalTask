using FluentValidation;
using HesnicalTask.Application.DTOs.Products;
using HesnicalTask.Application.Features.Products.Commands.CreateProduct;
using HesnicalTask.Application.Features.Products.Commands.DeleteProduct;
using HesnicalTask.Application.Features.Products.Commands.UpdateProduct;
using HesnicalTask.Application.Features.Products.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HesnicalTask.Api.Endpoints.Products
{
    public static class ProductEndpoints
    {
        public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/products")
                           .WithTags("Products");

            group.MapPost("/", CreateProduct).WithName("CreateProduct")
                .WithSummary("ایجاد محصول جدید و انتشار رویداد");

            group.MapGet("/", GetAll)
                .WithSummary("لیست محصولات");

            group.MapPut("/{id}", UpdateProduct)
                .WithSummary("ویرایش محصول");

            group.MapDelete("/{id}", DeleteProduct)
                .WithSummary("حذف محصول");

            return group;

        }

        // منطق متدها را به صورت Private Static پایین همان کلاس بنویس
        private static async Task<IResult> CreateProduct(
            [FromServices] IValidator<CreateProductRequest> validator,
            [FromBody] CreateProductRequest request,
            ISender mediator,
            CancellationToken cancellationToken)
        {
            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                return Results.BadRequest(validationResult.Errors.Select(error => error.ErrorMessage));
            }

            var result = await mediator.Send(new CreateProductCommand(request.Title, request.Price, request.Stock), cancellationToken);
            if (result.IsSuccess)
            {
                return Results.Ok(result); // خروجی 200 همراه با لیست محصولات
            }

            return Results.BadRequest(result.Errors); // خروجی 400 در صورت خطا
        }

        private static async Task<IResult> UpdateProduct(long? id, [FromServices] IValidator<UpdateProductRequest> validator,
            [FromBody] UpdateProductRequest request,
            ISender mediator,
            CancellationToken cancellationToken)
        {
            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                return Results.BadRequest(validationResult.Errors.Select(error => error.ErrorMessage));
            }

            var result = await mediator.Send(new UpdateProductCommand(id.Value, request.Title, request.Price, request.Stock), cancellationToken);
            if (result.IsSuccess)
            {
                return Results.Ok(result); // خروجی 200 همراه با محصول
            }

            return Results.BadRequest(result.Errors); // خروجی 400 در صورت خطا
        }

        private static async Task<IResult> DeleteProduct(long? id,
            ISender mediator,
            CancellationToken cancellationToken)
        {
            if (id == null) throw new Exception("محصول یافت نشد");

            var result = await mediator.Send(new DeleteProductCommand(id), cancellationToken);
            if (result.IsSuccess)
            {
                return Results.Ok(result); // خروجی 200 همراه با محصول
            }

            return Results.BadRequest(result.Errors); // خروجی 400 در صورت خطا
        }
        private static async Task<IResult> GetAll(ISender mediator,
                    CancellationToken cancellationToken)
        {
            var result = await mediator.Send(new GetAllProductQuery(), cancellationToken);
            if (result.IsSuccess)
            {
                return Results.Ok(result); // خروجی 200 همراه با لیست محصولات
            }

            return Results.BadRequest(result); // خروجی 400 در صورت خطا
        }
    }
}
