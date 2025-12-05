using itstep_hw_28_11.To_Do_List;
using TaskStatus = itstep_hw_28_11.To_Do_List.TaskStatus;

var myList = new ToDoList();
myList.Tasks.Add(new itstep_hw_28_11.To_Do_List.Task()
{
    Name = "Wash the dishes",
    Description =  "Just wash the dishes bro",
    Status = TaskStatus.NotStarted
});

Console.WriteLine("-- Printing all --");
myList.PrintAll();
Console.WriteLine("-- Printing all deferred --");
myList.PrintByStatus(TaskStatus.Deferred);
Console.WriteLine("-- Printing all not started --");
myList.PrintByStatus(TaskStatus.NotStarted);
