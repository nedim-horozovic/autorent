using AutoRent.Model.Requests;
using FluentValidation;

namespace AutoRent.Services.Validators
{
    public class VehicleCategoryUpdateValidator : AbstractValidator<VehicleCategoryUpdateRequest>
    {
        public VehicleCategoryUpdateValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Category name is required.")
                .MaximumLength(100).WithMessage("Category name cannot exceed 100 characters.");

            RuleFor(x => x.Description)
                .MaximumLength(300).WithMessage("Category description cannot exceed 300 characters.");
        }
    }
}
