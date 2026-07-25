using FluentValidation;
using HesnicalTask.Application.DTOs.Products;
using HesnicalTask.Application.Features.Products.Commands.CreateProduct;

namespace HesnicalTask.Application.Features.Products.Validators;


public sealed class CreateProductValidator
    : AbstractValidator<CreateProductRequest>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.Title)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Product title is required")
            .MinimumLength(3)
            .WithMessage("Product title must have at least 3 characters")
            .MaximumLength(200)
            .WithMessage("Product title cannot exceed 200 characters");


        RuleFor(x => x.Price)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Price is required")
            .GreaterThan(0)
            .WithMessage("Price must be greater than zero");


        RuleFor(x => x.Stock)
            .Cascade(CascadeMode.Stop)
            .GreaterThanOrEqualTo(0)
            .WithMessage("Stock must be zero or greater");
    }
}
