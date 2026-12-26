namespace Vote_System_API.Contracts.Requests;

public record PollRequest(
      string Title,
    string Description,
    bool IsPublished,
    DateOnly StartsAt,
    DateOnly EndsAt
);

