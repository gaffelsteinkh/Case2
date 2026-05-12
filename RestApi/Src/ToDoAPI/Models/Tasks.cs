public class Tasks
{
    public int ID { get; set; }
    public required string Title { get; set; }
    public int ListID { get; set; }
    public bool IsComplete { get; set; }
    public TaskList? List { get; set; }

}