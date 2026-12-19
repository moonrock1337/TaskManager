using System.Globalization;

namespace TaskManager;

internal class Program
{
    private static readonly List<TaskItem> Tasks = [];
    private static int _nextId = 1;

    private static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\nМенеджер задач");
            Console.WriteLine("1. Добавить задачу");
            Console.WriteLine("2. Показать задачи");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие: ");
            switch (Console.ReadLine())
            {
                case "1": AddTask(); break;
                case "2": ListTasks(); break;
                case "0": return;
                default: Console.WriteLine("Неизвестная команда."); break;
            }
        }
    }

    private static void AddTask()
    {
        Console.Write("Название: ");
        var title = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Название не может быть пустым.");
            return;
        }
        Console.Write("Срок (гггг-мм-дд): ");
        if (!TryReadDate(out var dueDate))
        {
            Console.WriteLine("Введите корректную дату в формате гггг-мм-дд.");
            return;
        }
        Tasks.Add(new TaskItem { Id = _nextId++, Title = title, DueDate = dueDate });
        Console.WriteLine("Задача добавлена.");
    }

    private static void ListTasks()
    {
        if (Tasks.Count == 0)
        {
            Console.WriteLine("Список задач пуст.");
            return;
        }
        foreach (var task in Tasks)
        {
            var status = task.IsCompleted ? "выполнена" : "открыта";
            Console.WriteLine($"ID: {task.Id} | {task.Title} | срок: {task.DueDate:yyyy-MM-dd} | {status}");
        }
    }

    private static bool TryReadDate(out DateOnly date) =>
        DateOnly.TryParseExact(Console.ReadLine(), "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out date);
}
