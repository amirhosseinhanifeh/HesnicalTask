using FluentResults;
using HesnicalTask.Infrastructure.Persistence.Repositories.Products;
using MediatR;

namespace HesnicalTask.Application.Features.Products.Commands.DeleteProduct
{
    public class DeleteProductHandler(IProductRepository productRepository) : IRequestHandler<DeleteProductCommand, Result>
    {
        public async Task<Result> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {

            if(request.Id ==null)
                throw new Exception("شناسه نمیتواند خالی باشد");

            var product =await productRepository.GetByIdAsync(request.Id.Value,cancellationToken);

            if (product == null)
                throw new Exception("محصول یافت نشد");

            productRepository.Delete(product);
            await productRepository.SaveChangesAsync(cancellationToken);

            return Result.Ok();
        }
    }
}