using AutoRent.Model;
using AutoRent.Model.Requests;
using FluentValidation;

namespace AutoRent.Services.Validators
{
    public class VehicleUpdateValidator : AbstractValidator<VehicleUpdateRequest>
    {
        public VehicleUpdateValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Vehicle name is required.")
                .MaximumLength(100).WithMessage("Vehicle name cannot exceed 100 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Vehicle description cannot exceed 1000 characters.");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("Category is required.");

            RuleFor(x => x.DailyPrice)
                .GreaterThan(0).WithMessage("Daily price must be greater than 0.");

            RuleFor(x => x.RegistrationNumber)
                .NotEmpty().WithMessage("Registration number is required.")
                .MaximumLength(20).WithMessage("Registration number cannot exceed 20 characters.");

            RuleFor(x => x.FuelTypeId)
                .GreaterThan(0).WithMessage("Fuel type is required.");

            RuleFor(x => x.TransmissionTypeId)
                .GreaterThan(0).WithMessage("Transmission type is required.");

            RuleFor(x => x.PickupLocationId)
                .GreaterThan(0).WithMessage("Pickup location is required.");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status is required.")
                .Must(status => Enum.TryParse<VehicleStatus>(status, true, out _))
                .WithMessage("Status must be Available, Rented or InService.");

            RuleFor(x => x)
                .Must(x => x.Seats.HasValue || x.CapacityKg.HasValue)
                .WithMessage("Seats or capacity is required.");

            RuleFor(x => x.Seats)
                .GreaterThan(0).When(x => x.Seats.HasValue)
                .WithMessage("Seats must be greater than 0.");

            RuleFor(x => x.CapacityKg)
                .GreaterThan(0).When(x => x.CapacityKg.HasValue)
                .WithMessage("Capacity must be greater than 0.");
        }
    }
}
