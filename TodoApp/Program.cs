var tasks = new List<Task>();
AddTask(tasks, "Первая задача", Priority.Medium);
Console.WriteLine($"Задач добавлено: {tasks.Count}");

static void AddTask(List<Task> tasks, string title, Priority priority)
{
    tasks.Add(new Task
    {
        Id = tasks.Count + 1,
        Title = title.Trim(),
        Done = false,
        Priority = priority
    });
}

enum Priority
{
    High,
    Medium,
    Low
}

class Task
{
    public int Id { get; set; }
    public string Title { get; set; } = String.Empty;
    public bool Done { get; set; }
    public Priority Priority { get; set; }
}