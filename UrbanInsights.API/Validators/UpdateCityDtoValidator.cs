using FluentValidation;
using UrbanInsights.API.DTOs;

namespace UrbanInsights.API.Validators
{
    public class UpdateCityDtoValidator : AbstractValidator<UpdateCityDto>
    {
        public UpdateCityDtoValidator()
        {
            RuleFor(x => x.TouristRating)
                .InclusiveBetween(1, 5).WithMessage("Tourist rating must be between 1 and 5");

            RuleFor(x => x.YearEstablished)
                .Must(BeAValidYear).WithMessage(x => $"Year must be between 3000 BC and {DateTime.Now.Year}")
                .When(x => x.YearEstablished.HasValue);

            RuleFor(x => x.EstimatedPopulation)
                .GreaterThan(0).WithMessage("Population must be greater than 0")
                .LessThanOrEqualTo(10_000_000_000L).WithMessage("Population cannot exceed 10 billion");
        }

        private bool BeAValidYear(int? year)
        {
            if (!year.HasValue) return true;

            var currentYear = DateTime.Now.Year;
            return year.Value >= -3000 && year.Value <= currentYear;
        }
    }
}