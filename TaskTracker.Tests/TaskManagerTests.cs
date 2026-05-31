using Xunit;

namespace TaskTracker.Tests;

public class TaskManagerTests
{
    [Fact]
    public void AddTask_ShouldAddTask_WhenTitleIsValid()
    {
        var manager = new TaskManager();

        var task = manager.AddTask("Learn GitHub review");

        Assert.Equal(1, task.Id);
        Assert.Equal("Learn GitHub review", task.Title);
        Assert.False(task.IsDone);
        Assert.Single(manager.Tasks);
    }

    [Fact]
    public void AddTask_ShouldTrimTitle()
    {
        var manager = new TaskManager();

        var task = manager.AddTask("  Write tests  ");

        Assert.Equal("Write tests", task.Title);
    }

    [Fact]
    public void AddTask_ShouldThrowException_WhenTitleIsEmpty()
    {
        var manager = new TaskManager();

        Assert.Throws<ArgumentException>(() => manager.AddTask(""));
    }

    [Fact]
    public void AddTask_ShouldThrowException_WhenTitleContainsOnlySpaces()
    {
        var manager = new TaskManager();

        Assert.Throws<ArgumentException>(() => manager.AddTask("   "));
    }

    [Fact]
    public void MarkDone_ShouldReturnTrue_WhenTaskExists()
    {
        var manager = new TaskManager();
        var task = manager.AddTask("Complete project");

        var result = manager.MarkDone(task.Id);

        Assert.True(result);
        Assert.True(task.IsDone);
    }

    [Fact]
    public void MarkDone_ShouldReturnFalse_WhenTaskDoesNotExist()
    {
        var manager = new TaskManager();

        var result = manager.MarkDone(999);

        Assert.False(result);
    }

    [Fact]
    public void GetProgressPercent_ShouldReturnZero_WhenTaskListIsEmpty()
    {
        var manager = new TaskManager();

        var result = manager.GetProgressPercent();

        Assert.Equal(0, result);
    }

    [Fact]
    public void GetProgressPercent_ShouldReturnCorrectValue()
    {
        var manager = new TaskManager();

        var firstTask = manager.AddTask("Task 1");
        manager.AddTask("Task 2");
        manager.AddTask("Task 3");
        manager.AddTask("Task 4");

        manager.MarkDone(firstTask.Id);

        var result = manager.GetProgressPercent();

        Assert.Equal(25, result);
    }

    [Fact]
    public void GetProgressPercent_ShouldReturnHundred_WhenAllTasksAreDone()
    {
        var manager = new TaskManager();

        var firstTask = manager.AddTask("Task 1");
        var secondTask = manager.AddTask("Task 2");

        manager.MarkDone(firstTask.Id);
        manager.MarkDone(secondTask.Id);

        var result = manager.GetProgressPercent();

        Assert.Equal(100, result);
    }
}
