using System;
using System.Collections.Generic;
using TaskApp.Models;

internal class ManagerMenu
{
    #region Attributes
    private StaffService _staffService;
    private TaskService _taskService;
    #endregion

    #region Constructor
    public ManagerMenu(StaffService staffService, TaskService taskService)
    {
        _staffService = staffService;
        _taskService = taskService;
    }
    #endregion

    #region Methods
    public void Display()
    {
        bool running = true;
        while (running)
        {
            Console.WriteLine("\n=== Manager Menu ===");
            Console.WriteLine("1. View all staff");
            Console.WriteLine("2. Add staff");
            Console.WriteLine("3. Edit staff");
            Console.WriteLine("4. Remove staff");
            Console.WriteLine("5. Create and assign task");
            Console.WriteLine("6. View all tasks");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");

            int choice;
            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    ViewAllStaff();
                    break;
                case 2:
                    AddStaff();
                    break;
                case 3:
                    EditStaff();
                    break;
                case 4:
                    RemoveStaff();
                    break;
                case 5:
                    CreateAndAssignTask();
                    break;
                case 6:
                    ViewAllTasks();
                    break;
                case 0:
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }
        }
    }

    private void ViewAllStaff()
    {
        Console.WriteLine("\n--- All Users ---");
        List<User> users = _staffService.GetAll();
        foreach (User user in users)
        {
            user.Describe();
            Console.WriteLine("-----------------");
        }
    }

    private void AddStaff()
    {
        Console.Write("Enter new Staff ID: ");
        int id;
        if (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        Console.Write("Enter Staff Name: ");
        string name = Console.ReadLine();

        Staff newStaff = new Staff(id, name);
        _staffService.Add(newStaff);
    }

    private void EditStaff()
    {
        Console.Write("Enter Staff ID to edit: ");
        int id;
        if (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        Console.Write("Enter new Name: ");
        string newName = Console.ReadLine();

        _staffService.Edit(id, newName);
    }

    private void RemoveStaff()
    {
        Console.Write("Enter Staff ID to remove: ");
        int id;
        if (!int.TryParse(Console.ReadLine(), out id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        _staffService.Remove(id);
    }

    private void CreateAndAssignTask()
    {
        Console.Write("Enter Task ID: ");
        int taskId;
        if (!int.TryParse(Console.ReadLine(), out taskId))
        {
            Console.WriteLine("Invalid Task ID.");
            return;
        }

        Console.Write("Enter Task Title: ");
        string title = Console.ReadLine();

        Console.Write("Enter Task Description: ");
        string description = Console.ReadLine();

        Console.Write("Enter Staff ID to assign this task to: ");
        int staffId;
        if (!int.TryParse(Console.ReadLine(), out staffId))
        {
            Console.WriteLine("Invalid Staff ID.");
            return;
        }

        if (_staffService.GetById(staffId) == null)
        {
            Console.WriteLine("Error: Staff ID does not exist.");
            return;
        }

        TaskItem newTask = new TaskItem(taskId, title, description, staffId);
        _taskService.Add(newTask);
    }

    private void ViewAllTasks()
    {
        Console.WriteLine("\n--- All Tasks ---");
        List<TaskItem> tasks = _taskService.GetAll();
        foreach (TaskItem task in tasks)
        {
            string status = task.IsDone ? "Done" : "Pending";
            Console.WriteLine($"ID: {task.Id} | Title: {task.Title} | Staff ID: {task.StaffId} | Status: {status}");
        }
    }
    #endregion
}
