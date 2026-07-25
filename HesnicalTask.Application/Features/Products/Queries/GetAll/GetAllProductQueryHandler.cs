using FluentResults;
using HesnicalTask.Application.DTOs.Products;
using HesnicalTask.Application.Features.Products.Queries.GetAll;
using HesnicalTask.Application.Mappings.Products;
using HesnicalTask.Domain.Entities.Products;
using HesnicalTask.Infrastructure.Persistence;
using HesnicalTask.Infrastructure.Persistence.Repositories.Products;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace HesnicalTask.Application.Features.Products.Queries.GetAll
{
    public class GetAllProductQueryHandler(IProductRepository productRepository) : IRequestHandler<GetAllProductQuery, Result<List<ProductResponse>>>
    {

        public async Task<Result<List<ProductResponse>>> Handle(GetAllProductQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var query = productRepository.GetAllAsync();

                var response = await query.Select(x => x.ToResponse()).ToListAsync(cancellationToken);

                return Result.Ok(response);
            }
            catch (Exception ex)
            {
                return Result.Fail<List<ProductResponse>>("متاسفانه خطایی در دیتابیس رخ داده است");
            }
        }
    }
}
