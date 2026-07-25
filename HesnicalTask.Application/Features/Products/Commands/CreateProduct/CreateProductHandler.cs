using FluentResults;
using HesnicalTask.Application.DTOs.Products;
using HesnicalTask.Application.Mappings.Products;
using HesnicalTask.Domain.Entities.Products;
using HesnicalTask.Infrastructure.Persistence;
using HesnicalTask.Infrastructure.Persistence.Repositories.Products;
using MediatR;

namespace HesnicalTask.Application.Features.Products.Commands.CreateProduct
{
    public class CreateProductHandler(IProductRepository productRepository) : IRequestHandler<CreateProductCommand, Result<ProductResponse?>>
    {
        public async Task<Result<ProductResponse?>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {

            var product = new Product(request.Title, request.Price, request.Stock);

            await productRepository.AddAsync(product, cancellationToken);
            await productRepository.SaveChangesAsync(cancellationToken);


            return Result.Ok(product?.ToResponse());
        }
    }
}
