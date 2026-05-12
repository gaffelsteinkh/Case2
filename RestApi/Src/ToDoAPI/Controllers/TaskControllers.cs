using Microsoft.AspNetCore.Mvc;

namespace ToDoAPI.Controllers;

[ApiController]
[Route("api/todo")]

public class TaskController : ControllerBase
{
    private readonly TaskService _service;
    public TaskController(TaskService service)
    {
        _service = service;
    }

    [HttpPost]
    public ActionResult<TaskList> CreateList([FromBody] TaskDTO dto)
    {
        var created = _service.CreateList(dto.ListId, dto.ListTitle);
        return Ok(created);
    }
    [HttpPost("{listid}/Tasks")]
    public ActionResult<Tasks> AddTask([FromBody] Tasks t)
    {
        var Added = _service.AddTask(t.Title, t.ListID);
        return Ok(Added);
    }

    [HttpGet]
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
