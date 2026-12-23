namespace Vote_System_API.Services;

public interface IPollService
{
    public IEnumerable<Poll> GetAllPolls();

    public Poll? GetPollById(int id);

    public Poll?  Add(Poll poll);

    public bool Update(int id , Poll updatedPoll);

    public bool Delete(int id);
}
