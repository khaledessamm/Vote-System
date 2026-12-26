

using Vote_System_API.Presistence;

namespace Vote_System_API.Services;

public class PollService(ApplicationDbContext context) : IPollService
{

    private readonly ApplicationDbContext _Context = context;


    public async Task<IEnumerable<Poll>> GetAllPollsAsync(CancellationToken cancellationToken = default)
    {
        return await _Context.Polls.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<Poll?> GetPollByIdAsync(int id,CancellationToken cancellationToken= default)
    {
        return await _Context.Polls.AsNoTracking().SingleOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<Poll?> AddAsync(Poll poll, CancellationToken cancellationToken = default)
    {
    
        await _Context.Polls.AddAsync(poll, cancellationToken);
        await _Context.SaveChangesAsync(cancellationToken);

        return poll;
    }

    public async Task<bool> UpdateAsync (int id, Poll updatedPoll, CancellationToken cancellationToken = default)
    {
        var poll = await _Context.Polls.FindAsync(id, cancellationToken);

        if (poll is null) return false;

        poll.Title = updatedPoll.Title;
        poll.Description = updatedPoll.Description;
        poll.StartsAt = updatedPoll.StartsAt;
        poll.EndsAt = updatedPoll.EndsAt;
        
        await _Context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool >DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var IsExist =await _Context.Polls.FindAsync(id, cancellationToken);
        if (IsExist is null) return false;
        _Context.Polls.Remove(IsExist);
        await _Context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> TogglePublishStatusAsync(int id, CancellationToken cancellationToken = default)
    {
        var poll = await _Context.Polls.FindAsync(id, cancellationToken);

        if (poll is null) return false;

        poll.IsPublished = !poll.IsPublished;
      
        await _Context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
