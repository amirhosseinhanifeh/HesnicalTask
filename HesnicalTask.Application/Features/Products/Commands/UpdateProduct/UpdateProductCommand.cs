using FluentResults;
using HesnicalTask.Application.DTOs.Products;
using HesnicalTask.Application.Features.Products.Commands.DeleteProduct;
using MediatR;

namespace HesnicalTask.Application.Features.Products.Commands.UpdateProduct
{
    public record UpdateProductCommand(long? Id, string Title,
decimal Price,
int Stock) : IRequest<Result<ProductResponse?>>;
}