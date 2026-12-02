# Todo App

A simple C# console app to manage your daily tasks. Tasks are saved in a JSON file, so they are still there when you reopen the app.

## Features
- Add a task
- Show all tasks
- Mark a task as done
- Delete a task
- Automatic saving to `tasks.json`
- Safe file handling with try / catch

## Requirements
- [.NET SDK](https://dotnet.microsoft.com/download) 6.0 or newer

## How to run
```
dotnet run
```

## Project structure
| File | Purpose |
|---|---|
| `Program.cs` | Menu and user interaction |
| `Todoitem.cs` | `TodoItem` (the task) and `TodoStorage` (saving/loading JSON) |