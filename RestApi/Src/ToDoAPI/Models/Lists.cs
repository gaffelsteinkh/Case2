public class TaskList
{
    public int ListID { get; set; }
    public required string ListTitle { get; set; }
    public List<Tasks> task { get; set; } = new();

}