using Mapster;
using Vote_System_API.Contracts.Requests;
using Vote_System_API.Contracts.Responses;

namespace Vote_System_API.Controllers;


[Route("api/[controller]")]
[ApiController]
public class PollsController(IPollService pollService) : ControllerBase
{
    private readonly IPollService _pollService = pollService;

    [HttpGet("GetAll")]

    public async Task<IActionResult> GetAll(CancellationToken cancellationToken = default)
    {
        var response = (await _pollService.GetAllPollsAsync(cancellationToken)).Adapt<IEnumerable<PollResponse>>();

        return Ok(response);
    }

    [HttpGet("{id}")]

    public async Task<IActionResult>Get([FromRoute] int id, CancellationToken cancellationToken = default)
    {
        var poll = await _pollService.GetPollByIdAsync(id, cancellationToken);

        var response = poll.Adapt<PollResponse>();

        return poll is null ? NotFound() : Ok(response);
    }

    [HttpPost("Add")]

    public async Task<IActionResult >Add([FromBody] PollRequest pollRequest, CancellationToken cancellationToken = default)
    {
        var poll = pollRequest.Adapt<Poll>();
        var addedPoll =await  _pollService.AddAsync(poll, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = addedPoll?.Id }, addedPoll);
    }


    [HttpPut("{id}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] PollRequest UpdatedpollRequest, CancellationToken cancellationToken = default)

    {
        var updatedPoll = UpdatedpollRequest.Adapt<Poll>();
        var isUpdated = await _pollService.UpdateAsync(id, updatedPoll, cancellationToken);
        return isUpdated is false ? NotFound() : NoContent();
    }


    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken = default)
    {
        var isDeleted = await _pollService.DeleteAsync(id, cancellationToken);
        return isDeleted is false ? NotFound() : NoContent();
    }

    [HttpPut("{id}/togglepublish")]
    public async Task<IActionResult> TogglePublish([FromRoute] int id,  CancellationToken cancellationToken = default)

    {
       
        var isUpdated = await _pollService.TogglePublishStatusAsync(id, cancellationToken);
        return isUpdated is false ? NotFound() : NoContent();
    }

}

