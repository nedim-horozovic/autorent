using AutoRent.Model.Requests;
using FluentValidation;

namespace AutoRent.Services.Validators
{
    public class FuelTypeUpdateValidator : AbstractValidator<FuelTypeUpdateRequest>
    {
        public FuelTypeUpdateValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Fuel type name is required.")
                .MaximumLength(50).WithMessage("Fuel type name cannot exceed 50 characters.");
        }
    }
}
