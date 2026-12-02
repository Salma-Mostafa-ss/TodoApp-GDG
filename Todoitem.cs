using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

public class TodoItem
{
    public string Title { get; set; } = "";
    public bool IsDone { get; set; }
}

public static class TodoStorage
{
    public static List<TodoItem> Load(string path)
    {
        try
        {
            if (!File.Exists(path))
            {
                return new List<TodoItem>();
            }

            string json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<TodoItem>>(json) ?? new List<TodoItem>();
        }
        catch (JsonException)
        {
            Console.WriteLine("The tasks file is damaged. Starting with an empty list.");
            return new List<TodoItem>();
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Could not read the file: {ex.Message}");
            return new List<TodoItem>();
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("No permission to read the tasks file.");
            return new List<TodoItem>();
        }
    }

    public static void Save(List<TodoItem> tasks, string path)
    {
        try
        {
            string json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(path, json);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Could not save the file: {ex.Message}");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("No permission to write the tasks file.");
        }
    }
}