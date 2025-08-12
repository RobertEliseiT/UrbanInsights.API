using FluentValidation;
using UrbanInsights.API.DTOs;

namespace UrbanInsights.API.Validators
{
    public class CreateCityDtoValidator : AbstractValidator<CreateCityDto>
    {
        public CreateCityDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("City name is required")
                .Length(1, 100).WithMessage("City name must be between 1 and 100 characters")
                .Matches(@"^[a-zA-Z\s\-']+$").WithMessage("City name can only contain letters, spaces, hyphens and apostrophes");

            RuleFor(x => x.State)
                .MaximumLength(100).WithMessage("State must not exceed 100 characters")
                .When(x => !string.IsNullOrEmpty(x.State));

            RuleFor(x => x.Country)
                .NotEmpty().WithMessage("Country is required")
                .Length(1, 100).WithMessage("Country must be between 1 and 100 characters");

            RuleFor(x => x.TouristRating)
                .InclusiveBetween(1, 5).WithMessage("Tourist rating must be between 1 and 5");

            RuleFor(x => x.YearEstablished)
                .Must(BeAValidYear).WithMessage(x => $"Year must be between 3000 BC and {DateTime.Now.Year}")
                .When(x => x.YearEstablished.HasValue);

            RuleFor(x => x.EstimatedPopulation)
                .GreaterThan(0).WithMessage("Population must be greater than 0")
                .LessThanOrEqualTo(10_000_000_000L).WithMessage("Population cannot exceed 10 billion");

            When(x => x.YearEstablished > 1900, () => {
                RuleFor(x => x.EstimatedPopulation)
                    .GreaterThanOrEqualTo(100)
                    .WithMessage("Cities established after 1900 should have at least 100 inhabitants");
            });
        }

        private bool BeAValidYear(int? year)
        {
            if (!year.HasValue) return true;

            var currentYear = DateTime.Now.Year;
            return year.Value >= -3000 && year.Value <= currentYear;
        }
    }
}