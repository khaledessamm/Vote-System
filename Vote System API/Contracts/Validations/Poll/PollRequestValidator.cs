using FluentValidation;
using Vote_System_API.Contracts.Requests;

namespace Vote_System_API.Contracts.Validations.Poll;

public class PollRequestValidator : AbstractValidator<PollRequest>
{
    public PollRequestValidator()
        {
        RuleFor(t => t.Title)
            .NotEmpty().
            WithMessage("Title is required")
            .Length(3, 100);

        RuleFor(p=>p.StartsAt)
            .NotEmpty()
            .WithMessage("Start date is required")
            .LessThan(p => p.EndsAt)
            .WithMessage("Start date must be less than end date")
            .GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.Now));

        RuleFor(p => p.EndsAt)
            .NotEmpty()
            .GreaterThan(DateOnly.FromDateTime(DateTime.Now))
            .GreaterThan(p => p.StartsAt)

            .WithMessage("End date is required");


    }
}
