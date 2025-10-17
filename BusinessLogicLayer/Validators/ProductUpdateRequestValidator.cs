using eCommerce.BusinessLogicLayer.DTO;
using FluentValidation;

namespace eCommerce.BusinessLogicLayer.Validators;

public class ProductUpdateRequestValidator : AbstractValidator<ProductUpdateRequest>
{
    public ProductUpdateRequestValidator()
    {
        RuleFor(product => product.ProductID)
       .NotEmpty().WithMessage("Product ID is required.");

        RuleFor(product => product.ProductName)
            .NotEmpty().WithMessage("Product name is required.");

        RuleFor(product => product.Category)
            .IsInEnum().WithMessage("Invalid category.");

        RuleFor(product => product.Price)
            .InclusiveBetween(0, double.MaxValue).WithMessage($"Unit Price should between 0 to {double.MaxValue}");

        RuleFor(product => product.QuantityInStock)
       .InclusiveBetween(0, int.MaxValue).WithMessage($"Quantity in Stock should between 0 to {int.MaxValue}");

    }

}
