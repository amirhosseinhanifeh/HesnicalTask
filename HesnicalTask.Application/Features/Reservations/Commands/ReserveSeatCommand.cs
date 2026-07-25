using FluentResults;
using HesnicalTask.Application.DTOs.Products;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace HesnicalTask.Application.Features.Products.Commands.CreateProduct
{
    public record ReserveSeatCommand(long UserId) : IRequest<Result>;
}
