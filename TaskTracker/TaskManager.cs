namespace TaskTracker;

public class TaskManager
{
    private readonly List<TaskItem> tasks = new();

    public IReadOnlyList<TaskItem> Tasks => tasks;

    public TaskItem AddTask(string title)
    {
        var task = new TaskItem
        {
            Id = tasks.Count + 1,
            Title = title,
            IsDone = false
        };

        tasks.Add(task);
        return task;
    }

    public bool MarkDone(int id)
    {
        var task = tasks.FirstOrDefault(t => t.Id == id);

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

        return doneCount * 100 / tasks.Count;
    }
}
