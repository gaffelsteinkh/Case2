public class TaskService
{
   private readonly AppDbContext _Db;
   public TaskService(AppDbContext db)
    {
        _Db = db;
    }

    public Tasks AddTask(string title, int listid)
    {
        var list = _Db.TaskList.FirstOrDefault(t => t.ListID == listid);
        if(list == null)
        {
            throw new KeyNotFoundException();
        }
        var item = new Tasks {Title=title, ListID=listid, IsComplete=false};
        _Db.Tasks.Add(item);
        _Db.SaveChanges();
        return item;
    }

    public bool CompleteTask(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.ID == id);
        if(task == null)
        {
            throw new KeyNotFoundException();
        }
        return task.IsComplete = true;
        
    }
    public List<Tasks> GetTasks()
    {
        return _tasks.ToList();
    }

    public int DeleteTask(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.ID == id);
        if(task == null)
        {
            throw new KeyNotFoundException();
        }
        _tasks.Remove(task);
        return id;
    }
}