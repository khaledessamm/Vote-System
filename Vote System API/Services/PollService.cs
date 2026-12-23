

namespace Vote_System_API.Services;

public class PollService : IPollService
{
    private readonly List<Poll> polls = new List<Poll>
    {
        new Poll { Id = 1, Title = "Poll 1", Description = "Description for Poll 1" },
        new Poll { Id = 2, Title = "Poll 2", Description = "Description for Poll 2" },
        new Poll { Id = 3, Title = "Poll 3", Description = "Description for Poll 3" }
    };
    public IEnumerable<Poll> GetAllPolls()
    {
        return polls;
    }

    public Poll? GetPollById(int id)
    {
        return polls.SingleOrDefault(p => p.Id == id);
    }

    public Poll? Add(Poll poll)
    {
        poll.Id = polls.Count() + 1;
        polls.Add(poll);
        return poll;
    }

    public bool Update(int id, Poll updatedPoll)
    {
        var poll = GetPollById(id);

        if (poll is null) return false;
       
        poll.Title = updatedPoll.Title;
        poll.Description = updatedPoll.Description;

        return true;
    }

    public bool Delete(int id)
    {
        var poll = GetPollById(id);
        if (poll is null) return false;
        polls.Remove(poll);
        return true;
    }
}
