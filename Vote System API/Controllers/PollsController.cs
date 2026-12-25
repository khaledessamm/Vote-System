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

    public IActionResult GetAll()
    {
        var response=_pollService.GetAllPolls().Adapt<IEnumerable<PollResponse>>();

        return Ok(response);
    }

    [HttpGet("{id}")]

    public IActionResult Get([FromRoute] int id)
    {
      var poll = _pollService.GetPollById(id);

        var response = poll.Adapt<PollResponse>();

        return poll is null ? NotFound() : Ok(response);
    }

    [HttpPost("Add")]

    public IActionResult Add([FromBody] PollRequest pollRequest)
    {
     var poll = pollRequest.Adapt<Poll>();
        var addedPoll = _pollService.Add(poll);
        return CreatedAtAction(nameof(Get), new { id = addedPoll?.Id }, addedPoll);
    }


    [HttpPut("{id}")]

    public IActionResult Update([FromRoute] int id, [FromBody] PollRequest UpdatedpollRequest)
    {
        var updatedPoll = UpdatedpollRequest.Adapt<Poll>(); 
        var isUpdated = _pollService.Update(id, updatedPoll);
        return isUpdated is false ? NotFound() : NoContent();
    }


    [HttpDelete("{id}")]
    public IActionResult Delete([FromRoute] int id)
    {
        var isDeleted = _pollService.Delete(id);
        return isDeleted is false ? NotFound() : NoContent();
    }

}

