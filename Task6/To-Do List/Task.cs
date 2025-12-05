namespace itstep_hw_28_11.To_Do_List;

public enum TaskStatus
{
    NotStarted,
    InProgress,
    Completed,
    Deferred
}

public class Task
{
    public string Name { get; set; }
    public string Description { get; set; }
    public TaskStatus Status { get; set; }
    
    public void ChangeStatus(TaskStatus newStatus)
    {
        Status = newStatus;
    }

    public void Print()
    {
        Console.WriteLine("Task info: ");
        Console.WriteLine($"-- {Name}");
        Console.WriteLine($"-- {Description}");
        Console.WriteLine($"-- {Status}");
    }

    public bool IsOfStatus(TaskStatus status)
    {
        return Status == status;
    }
}