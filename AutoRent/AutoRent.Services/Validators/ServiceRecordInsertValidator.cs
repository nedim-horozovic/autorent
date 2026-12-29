using AutoRent.Model.Requests;
using FluentValidation;

namespace AutoRent.Services.Validators
{
    public class ServiceRecordInsertValidator : AbstractValidator<ServiceRecordInsertRequest>
    {
        public ServiceRecordInsertValidator()
        {
            RuleFor(x => x.VehicleId)
                .GreaterThan(0).WithMessage("Vehicle is required.");

            RuleFor(x => x.ServiceDate)
                .NotEmpty().WithMessage("Service date is required.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required.")
                .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters.");
        }
    }
}
