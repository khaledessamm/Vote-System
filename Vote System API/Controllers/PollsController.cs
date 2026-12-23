namespace Vote_System_API.Controllers;


[Route("api/[controller]")]
[ApiController]
public class PollsController(IPollService pollService) : ControllerBase
{
    private readonly IPollService _pollService = pollService;

    [HttpGet("GetAll")]

    public IActionResult GetAll()
    {
        return Ok(_pollService.GetAllPolls());
    }

    [HttpGet("{id}")]

    public IActionResult Get(int id)
    {
      var poll = _pollService.GetPollById(id);
   
        return poll is null ? NotFound() : Ok(poll);
    }

    [HttpPost("Add")]

    public IActionResult Add([FromBody] Poll poll)
    {
     
        var addedPoll = _pollService.Add(poll);
        return CreatedAtAction(nameof(Get), new { id = addedPoll?.Id }, addedPoll);
    }


    [HttpPut("{id}")]

    public IActionResult Update(int id, [FromBody] Poll updatedPoll)
    {
        var isUpdated = _pollService.Update(id, updatedPoll);
        return isUpdated is false ? NotFound() : NoContent();
    }


    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var isDeleted = _pollService.Delete(id);
        return isDeleted is false ? NotFound() : NoContent();
    }

}

