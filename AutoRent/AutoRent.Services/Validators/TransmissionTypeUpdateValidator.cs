using AutoRent.Model.Requests;
using FluentValidation;

namespace AutoRent.Services.Validators
{
    public class TransmissionTypeUpdateValidator : AbstractValidator<TransmissionTypeUpdateRequest>
    {
        public TransmissionTypeUpdateValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Transmission type name is required.")
                .MaximumLength(50).WithMessage("Transmission type name cannot exceed 50 characters.");
        }
    }
}
