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
           
        }
}
