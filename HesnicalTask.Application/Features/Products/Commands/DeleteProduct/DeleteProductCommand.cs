using FluentResults;
using HesnicalTask.Application.DTOs.Products;
using HesnicalTask.Application.Features.Products.Commands.CreateProduct;
using HesnicalTask.Domain.Entities.Products;
using MediatR;

namespace HesnicalTask.Application.Features.Products.Commands.DeleteProduct
{
    public record DeleteProductCommand(long? Id) : IRequest<Result>;
}