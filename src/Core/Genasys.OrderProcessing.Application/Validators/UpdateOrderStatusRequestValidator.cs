using FluentValidation;
using Genasys.OrderProcessing.Contracts.Requests;
using Genasys.OrderProcessing.Domain.Enums;

namespace Genasys.OrderProcessing.Application.Validators
{
    public class UpdateOrderStatusRequestValidator : AbstractValidator<UpdateOrderStatusRequest>
    {
        public UpdateOrderStatusRequestValidator()
        {
            RuleFor(v => v.Status)
                .NotEmpty()
                .Must(BeValidStatus).WithMessage($"Invalid status. Must be one of: {string.Join(", ", Enum.GetNames(typeof(OrderStatus)))}");
        }

        private bool BeValidStatus(string status)
        {
            return Enum.TryParse<OrderStatus>(status, true, out _);
        }
    }
}
