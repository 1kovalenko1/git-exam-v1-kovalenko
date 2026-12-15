var tasks = new List<Task>();
AddTask(tasks, "Первая задача", Priority.Medium);
Console.WriteLine($"Задач добавлено: {tasks.Count}");

MarkDone(tasks, 1);
Console.WriteLine($"Задача 1 выполнена: {tasks[0].Done}");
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

static void MarkDone(List<Task> tasks, int id)
{
    var task = tasks.FirstOrDefault(t => t.Id == id);
    if (task is null)
        throw new ArgumentException($"Задача с Id={id} не найдена.");
    task.Done = true;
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