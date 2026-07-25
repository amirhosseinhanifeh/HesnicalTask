using HesnicalTask.Application.DTOs.Products;
using HesnicalTask.Domain.Entities.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace HesnicalTask.Application.Mappings.Products
{
    public static class ProductMappingExtensions
    {
        public static ProductResponse ToResponse(this Product product)
        {
            return new ProductResponse
            {
                Id = product.Id,
                Title = product.Title,
                Price = product.Price,
                Stock = product.Stock,
            };
        }
    }
}
