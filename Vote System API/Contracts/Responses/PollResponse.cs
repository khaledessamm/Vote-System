namespace Vote_System_API.Contracts.Responses;

public record PollResponse
    (
    int Id,
    string Title,
    string Description,
    bool IsPublished,
    DateOnly StartsAt,
    DateOnly EndsAt
    );

