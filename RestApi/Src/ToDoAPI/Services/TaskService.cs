public class TaskService
{
    private readonly List<Tasks> _tasks = new();
    private int nextid = 1;
    public Tasks AddTask(string title, string listtitle)
    {
        var item = new Tasks(nextid++, title, listtitle);
        _tasks.Add(item);
        return item;
    }

    public List<Tasks> GetTasks()
    {
        return _tasks.ToList();
    }
}