using FluentResults;
using HesnicalTask.Application.DTOs.Products;
using HesnicalTask.Domain.Entities.Products;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace HesnicalTask.Application.Features.Products.Queries.GetAll
{
    public class GetAllProductQuery : IRequest<Result<List<ProductResponse>>>
    {

    };
}
