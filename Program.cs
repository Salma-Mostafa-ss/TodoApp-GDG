using System;
using System.Collections.Generic;

const string FilePath = "tasks.json";
List<TodoItem> tasks = TodoStorage.Load(FilePath);

bool running = true;
while (running)
{
    ShowMenu();
    Console.Write("Choose: ");
    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1": AddTask(); break;
        case "2": ShowTasks(); break;
        case "3": MarkTaskAsDone(); break;
        case "4": DeleteTask(); break;
        case "5": running = false; break;
        default: Console.WriteLine("Invalid choice, try again."); break;
    }
}

Console.WriteLine("Goodbye!");

void ShowMenu()
{
    Console.WriteLine();
    Console.WriteLine("=== Todo App ===");
    Console.WriteLine("1. Add task");
    Console.WriteLine("2. Show tasks");
    Console.WriteLine("3. Mark task as done");
    Console.WriteLine("4. Delete task");
    Console.WriteLine("5. Exit");
}

void AddTask()
{
    Console.Write("Enter task: ");
    string? title = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(title))
    {
        Console.WriteLine("Task can't be empty.");
        return;
    }

    tasks.Add(new TodoItem { Title = title.Trim() });
    TodoStorage.Save(tasks, FilePath);
    Console.WriteLine("Task added!");
}

void ShowTasks()
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("No tasks yet.");
        return;
    }

    for (int i = 0; i < tasks.Count; i++)
    {
        string mark = tasks[i].IsDone ? "x" : " ";
        Console.WriteLine($"{i + 1}. [{mark}] {tasks[i].Title}");
    }
}

void MarkTaskAsDone()
{
    int index = AskForTaskNumber();
    if (index == -1) return;

    tasks[index].IsDone = true;
    TodoStorage.Save(tasks, FilePath);
    Console.WriteLine("Task marked as done!");
}

void DeleteTask()
{
    int index = AskForTaskNumber();
    if (index == -1) return;

    tasks.RemoveAt(index);
    TodoStorage.Save(tasks, FilePath);
    Console.WriteLine("Task deleted!");
}

int AskForTaskNumber()
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("No tasks yet.");
        return -1;
    }

    ShowTasks();
    Console.Write("Task number: ");

    if (int.TryParse(Console.ReadLine(), out int number) && number >= 1 && number <= tasks.Count)
    {
        return number - 1;
    }

    Console.WriteLine("Invalid task number.");
    return -1;
}
