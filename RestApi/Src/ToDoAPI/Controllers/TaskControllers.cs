using Microsoft.AspNetCore.Mvc;

namespace ToDoAPI.Controllers;

[ApiController]
[Route("todo")]

public class TaskController : ControllerBase
{
    private readonly TaskService _service;
    public TaskController(TaskService service)
    {
        _service = service;
    }


    [HttpPost("Lists")]
    public ActionResult<TaskList> CreateList([FromBody] ListDTO LDTO)
    {
        var created = _service.CreateList(LDTO.ListTitle);
        return Ok(created);
    }

    [HttpPost("Lists/{listid}/Tasks")]
    public ActionResult<Tasks> AddTask([FromBody] Tasks t)
    {
        var Added = _service.AddTask(t.Title, t.ListId);
        return Ok(Added);
    }

    [HttpGet("Lists/AllTasks")]
    public ActionResult<List<Tasks>> GetTasks()
    {
        return Ok(_service.GetTasks());
    }

    [HttpPut]
    public IActionResult ComepleteTask(int id)
    {
        return Ok(_service.CompleteTask(id));
    }

    [HttpDelete]
    public IActionResult DeleteTask(int id)
    {
        return Ok(_service.DeleteTask(id));
    }
}
