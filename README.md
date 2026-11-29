# Task Management System (TaskApp)

A simple C# console application demonstrating the four pillars of Object-Oriented Programming (OOP).

## Structure
- `Interfaces/IMenu.cs` - Abstraction via Interface
- `Models/` - `User` (Abstract Class), `Manager`, `Staff`, `TaskItem`
- `Services/` - `StaffService`, `TaskService`
- `Menus/` - `ManagerMenu`, `StaffMenu` (implementing `IMenu`)
- `Program.cs` - Application entry point

## Default Users
- **ID 1**: Ibrahim (Manager)
- **ID 2**: Hassan (Staff)
- **ID 3**: Yousef (Staff)

## How to Run
```bash
dotnet run
```
