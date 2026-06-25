public class TaskService
{
    private readonly AppDbContext _Db;
    public TaskService(AppDbContext db)
    {
        _Db = db;
    }

    public TaskList CreateList(string ListTitle)
    {
        var NewList = new TaskList {ListTitle = ListTitle};
        _Db.TaskList.Add(NewList);
        _Db.SaveChanges();
        return NewList;
    }

    public Tasks AddTask(string title, int listid)
    {
        var list = _Db.TaskList.FirstOrDefault(t => t.Id == listid);
        if (list == null)
        {
            throw new KeyNotFoundException();
        }
        var item = new Tasks { Title = title, ListId = listid, IsComplete = false };
        _Db.Tasks.Add(item);
        _Db.SaveChanges();
        return item;
    }

    public bool CompleteTask(int id)
    {
        var task = _Db.Tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
        {
            throw new KeyNotFoundException();
        }
        task.IsComplete = true;
        _Db.SaveChanges();
        return task.IsComplete;

    }
    public List<Tasks> GetTasks()
    {
        return _Db.Tasks.ToList();
    }

    public int DeleteTask(int id)
    {
        var task = _Db.Tasks.FirstOrDefault(t => t.Id == id);
        if (task == null)
        {
            throw new KeyNotFoundException();
        }
        _Db.Tasks.Remove(task);
        _Db.SaveChanges();
        return id;
    }
}