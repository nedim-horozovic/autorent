using AutoRent.Model.Requests;
using FluentValidation;

namespace AutoRent.Services.Validators
{
    public class PickupLocationUpdateValidator : AbstractValidator<PickupLocationUpdateRequest>
    {
        public PickupLocationUpdateValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Pickup location name is required.")
                .MaximumLength(100).WithMessage("Pickup location name cannot exceed 100 characters.");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Pickup location address is required.")
                .MaximumLength(200).WithMessage("Pickup location address cannot exceed 200 characters.");

            RuleFor(x => x.CityId)
                .GreaterThan(0).WithMessage("City is required.");
        }
    }
}
