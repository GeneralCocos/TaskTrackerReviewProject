namespace TaskTracker;

public class TaskManager
{
    private const int PercentMultiplier = 100;

    private readonly List<TaskItem> tasks = new();

    public IReadOnlyList<TaskItem> Tasks => tasks;

    public TaskItem AddTask(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Task title cannot be empty.", nameof(title));
        }

        var task = new TaskItem
        {
            Id = GetNextId(),
            Title = title.Trim(),
            IsDone = false
        };

        tasks.Add(task);
        return task;
    }

    public bool MarkDone(int id)
    {
        var task = tasks.FirstOrDefault(t => t.Id == id);

        if (task == null)
        {
            return false;
        }

        task.IsDone = true;
        return true;
    }

    public int GetProgressPercent()
    {
        if (tasks.Count == 0)
        {
            return 0;
        }

        var doneCount = tasks.Count(t => t.IsDone);

        return doneCount * PercentMultiplier / tasks.Count;
    }

    private int GetNextId()
    {
        if (tasks.Count == 0)
        {
            return 1;
        }

        return tasks.Max(t => t.Id) + 1;
    }
}
