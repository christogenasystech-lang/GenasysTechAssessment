using FluentValidation;
using Genasys.OrderProcessing.Contracts.Requests;

namespace Genasys.OrderProcessing.Application.Validators
{
    public class CreateOrderRequestValidator : AbstractValidator<CreateOrderRequest>
    {
        public CreateOrderRequestValidator()
        {
            RuleFor(v => v.CustomerId)
                .NotEmpty().WithMessage("CustomerId is required.")
                .MaximumLength(50).WithMessage("CustomerId must not exceed 50 characters.");

            RuleFor(v => v.Items)
                .NotEmpty().WithMessage("Order must contain at least one item.");

            RuleForEach(v => v.Items).SetValidator(new CreateOrderItemRequestValidator());
        }
    }

    public class CreateOrderItemRequestValidator : AbstractValidator<CreateOrderItemRequest>
    {
        public CreateOrderItemRequestValidator()
        {
            RuleFor(v => v.ProductId)
                .NotEmpty().WithMessage("ProductId is required.");

            RuleFor(v => v.Quantity)
                .GreaterThan(0).WithMessage("Quantity must be greater than 0.");

            RuleFor(v => v.UnitPrice)
                .GreaterThan(0).WithMessage("UnitPrice must be greater than 0.");
        }
    }
}
