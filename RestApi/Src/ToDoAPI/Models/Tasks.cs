public class Tasks
{
    public int Id { get; set; }
    public string Title { get; set; }
    public int ListId { get; set; }
    public bool IsComplete { get; set; }
    public TaskList? List { get; set; }

}