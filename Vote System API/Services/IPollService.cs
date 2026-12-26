namespace Vote_System_API.Services;

public interface IPollService
{
      Task<IEnumerable<Poll>> GetAllPollsAsync(CancellationToken cancellationToken=default);

    Task<Poll?> GetPollByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Poll?> AddAsync(Poll poll, CancellationToken cancellationToken = default);

     Task<bool> UpdateAsync(int id , Poll updatedPoll, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);

    Task <bool>TogglePublishStatusAsync(int id, CancellationToken cancellationToken = default);
}
