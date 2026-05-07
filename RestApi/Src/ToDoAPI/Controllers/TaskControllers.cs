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
    public ActionResult<Tasks> AddTask([FromBody] TaskDTO dto)
    {
        var created = _service.AddTask(dto.Title, dto.ListTitle);
        return Ok(created);
    }

    [HttpGet]
    public ActionResult<List<Tasks>> GetTasks()
    {
        return Ok(_service.GetTasks());
    }
}
