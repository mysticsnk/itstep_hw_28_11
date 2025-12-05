namespace itstep_hw_28_11.To_Do_List;

public class ToDoList
{
    public List<Task> Tasks  { get; set; }

    public ToDoList()
    {
        Tasks = new List<Task>();
    }
    public void PrintAll()
    {
        foreach (var task in Tasks)
            task.Print();
    }
    
    public void PrintByStatus(TaskStatus status)
    {
        foreach (var task in Tasks)
            if (task.IsOfStatus(status)) 
                task.Print();
    }
}