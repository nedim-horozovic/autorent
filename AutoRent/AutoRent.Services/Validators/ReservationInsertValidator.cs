using AutoRent.Model.Requests;
using FluentValidation;

namespace AutoRent.Services.Validators
{
    public class ReservationInsertValidator : AbstractValidator<ReservationInsertRequest>
    {
        public ReservationInsertValidator()
        {
            RuleFor(x => x.VehicleId)
                .GreaterThan(0).WithMessage("Vehicle is required.");

            RuleFor(x => x.StartAt)
                .NotEmpty().WithMessage("Start date is required.");

            RuleFor(x => x.EndAt)
                .NotEmpty().WithMessage("End date is required.")
                .GreaterThan(x => x.StartAt).WithMessage("End date must be after the start date.");

            RuleFor(x => x.PickupLocationId)
                .GreaterThan(0).When(x => x.PickupLocationId.HasValue)
                .WithMessage("Pickup location is required.");
        }
    }
}
