using AutoRent.Model.Requests;
using FluentValidation;

namespace AutoRent.Services.Validators
{
    public class CountryUpdateValidator : AbstractValidator<CountryUpdateRequest>
    {
        public CountryUpdateValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Country name is required.")
                .MaximumLength(100).WithMessage("Country name cannot exceed 100 characters.");

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Country code is required.")
                .Length(2, 3).WithMessage("Country code must be 2 or 3 characters.")
                .Matches("^[A-Za-z]+$").WithMessage("Country code must contain only letters.");
        }
    }
}
