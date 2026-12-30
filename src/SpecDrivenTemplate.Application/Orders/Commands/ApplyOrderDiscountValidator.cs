using FluentValidation;
using SpecDrivenTemplate.Domain.Orders;

namespace SpecDrivenTemplate.Application.Orders;

public sealed class ApplyOrderDiscountValidator : AbstractValidator<ApplyOrderDiscountCommand>
{
    public ApplyOrderDiscountValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.DiscountPercentage)
            .InclusiveBetween(Order.MinDiscountPercentage, Order.MaxDiscountPercentage)
            .WithMessage($"O desconto deve estar entre {Order.MinDiscountPercentage}% e {Order.MaxDiscountPercentage}%.")
            .PrecisionScale(5, 2, ignoreTrailingZeros: true)
            .WithMessage("O desconto deve ter no máximo 2 casas decimais.");
    }
}

