public class TaskList
{
    public string? ListTitle { get; set; }
    public int Id { get; set; }
    public List<Tasks> task { get; set; } = new();

}