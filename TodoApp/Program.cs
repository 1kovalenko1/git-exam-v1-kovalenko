var tasks = new List<Task>();
AddTask(tasks, "Первая задача");
Console.WriteLine($"Задач добавлено: {tasks.Count}");

static void AddTask(List<Task> tasks, string title)
{
    tasks.Add(new Task
    {
        Id = tasks.Count + 1,
        Title = title.Trim(),
        Done = false
    });
}

class Task
{
    public int Id { get; set; }
    public string Title { get; set; } = String.Empty;
    public bool Done { get; set; }
}