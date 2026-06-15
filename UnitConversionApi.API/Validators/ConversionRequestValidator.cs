using FluentValidation;
using UnitConversionApi.API.DTOs;

namespace UnitConversionApi.API.Validators
{
    public class ConversionRequestValidator
    : AbstractValidator<ConversionRequest>
    {
        public ConversionRequestValidator()
        {
            RuleFor(x => x.Value)
                .NotNull();

            RuleFor(x => x.FromUnit)
                .NotEmpty();

            RuleFor(x => x.ToUnit)
                .NotEmpty();
        }
    }
}
