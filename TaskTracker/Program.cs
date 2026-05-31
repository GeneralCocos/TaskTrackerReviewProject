using TaskTracker;

var manager = new TaskManager();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("TaskTracker");
    Console.WriteLine("1. Add task");
    Console.WriteLine("2. Show tasks");
    Console.WriteLine("3. Mark task as done");
    Console.WriteLine("4. Show progress");
    Console.WriteLine("0. Exit");
    Console.Write("Choose action: ");

    var input = Console.ReadLine();

    if (input == "0")
    {
        break;
    }

    if (input == "1")
    {
        Console.Write("Enter task title: ");
        var title = Console.ReadLine();

        try
        {
            manager.AddTask(title ?? string.Empty);
            Console.WriteLine("Task added.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
    else if (input == "2")
    {
        if (manager.Tasks.Count == 0)
        {
            Console.WriteLine("Task list is empty.");
            continue;
        }

        foreach (var task in manager.Tasks)
        {
            var status = task.IsDone ? "Done" : "Not done";
            Console.WriteLine($"{task.Id}. {task.Title} - {status}");
        }
    }
    else if (input == "3")
    {
        Console.Write("Enter task id: ");
        var idText = Console.ReadLine();

        if (int.TryParse(idText, out var id))
        {
            var isMarked = manager.MarkDone(id);

            Console.WriteLine(isMarked
                ? "Task marked as done."
                : "Task not found.");
        }
        else
        {
            Console.WriteLine("Invalid id.");
        }
    }
    else if (input == "4")
    {
        Console.WriteLine($"Progress: {manager.GetProgressPercent()}%");
    }
    else
    {
        Console.WriteLine("Unknown action.");
    }
}
