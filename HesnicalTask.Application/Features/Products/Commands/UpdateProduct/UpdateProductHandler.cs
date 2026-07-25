using FluentResults;
using HesnicalTask.Application.DTOs.Products;
using HesnicalTask.Infrastructure.Persistence.Repositories.Products;
using MediatR;

namespace HesnicalTask.Application.Features.Products.Commands.UpdateProduct
{
    public class UpdateProductHandler(IProductRepository productRepository) : IRequestHandler<UpdateProductCommand, Result<ProductResponse?>>
    {
        public async Task<Result<ProductResponse?>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {

            if (request.Id == null)
                throw new Exception("شناسه نمیتواند خالی باشد");

            var product = await productRepository.GetByIdAsync(request.Id.Value, cancellationToken);

            if (product == null)
                throw new Exception("محصول یافت نشد");

            product.Update(request.Title,request.Price,request.Stock);

            productRepository.Update(product);
            await productRepository.SaveChangesAsync(cancellationToken);

            return Result.Ok();
        }
    }
}