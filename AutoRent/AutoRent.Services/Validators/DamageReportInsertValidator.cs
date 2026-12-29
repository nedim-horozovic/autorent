using AutoRent.Model.Requests;
using AutoRent.Services;
using FluentValidation;

namespace AutoRent.Services.Validators
{
    public class DamageReportInsertValidator : AbstractValidator<DamageReportInsertRequest>
    {
        public DamageReportInsertValidator()
        {
            RuleFor(x => x.ReservationId)
                .GreaterThan(0).WithMessage("Reservation is required.");

            RuleFor(x => x.Type)
                .NotEmpty().WithMessage("Report type is required.")
                .Must(type => DamageReportStateMachine.TryParseType(type, out _))
                .WithMessage("Type must be Malfunction, Physical damage or Functional issue.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required.")
                .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters.");
        }
    }
}
