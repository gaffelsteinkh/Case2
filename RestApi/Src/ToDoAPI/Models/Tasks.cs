public class Tasks
{
    int Id {get;set;}
    string Title {get;set;}
    bool IsComplete {get;set;}
    string ListTitle {get;set;}

    public Tasks(int id, string title, string listtitle)
    {
        Id = id;
        Title = title;
        ListTitle = listtitle;
        IsComplete = false;


    }

}