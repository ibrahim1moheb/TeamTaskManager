using System;
using System.Collections.Generic;
using TaskApp.Models;

internal class StaffMenu
{
    #region Attributes
    private Staff _currentStaff;
    private TaskService _taskService;
    #endregion

    #region Constructor
    public StaffMenu(Staff currentStaff, TaskService taskService)
    {
        _currentStaff = currentStaff;
        _taskService = taskService;
    }
    #endregion

    #region Methods
    public void Display()
    {
        bool running = true;
        while (running)
        {
            Console.WriteLine($"\n=== Staff Menu ({_currentStaff.Name}) ===");
            Console.WriteLine("1. View assigned tasks");
            Console.WriteLine("2. View task details");
            Console.WriteLine("3. Mark task as done");
            Console.WriteLine("4. Rename task");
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
                    ViewAssignedTasks();
                    break;
                case 2:
                    ViewTaskDetails();
                    break;
                case 3:
                    MarkTaskAsDone();
                    break;
                case 4:
                    RenameTask();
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

    private void ViewAssignedTasks()
    {
        Console.WriteLine("\n--- Your Assigned Tasks ---");
        List<TaskItem> myTasks = _taskService.GetByStaffId(_currentStaff.Id);

        if (myTasks.Count == 0)
        {
            Console.WriteLine("You have no tasks assigned.");
            return;
        }

        foreach (TaskItem task in myTasks)
        {
            string status = task.IsDone ? "Done" : "Pending";
            Console.WriteLine($"ID: {task.Id} | Title: {task.Title} | Status: {status}");
        }
    }

    private void ViewTaskDetails()
    {
        TaskItem task = GetOwnedTask();
        if (task != null)
        {
            string status = task.IsDone ? "Done" : "Pending";
            Console.WriteLine("\n--- Task Details ---");
            Console.WriteLine($"ID: {task.Id}");
            Console.WriteLine($"Title: {task.Title}");
            Console.WriteLine($"Description: {task.Description}");
            Console.WriteLine($"Status: {status}");
        }
    }

    private void MarkTaskAsDone()
    {
        TaskItem task = GetOwnedTask();
        if (task != null)
        {
            task.MarkDone();
            Console.WriteLine("Task marked as Done!");
        }
    }

    private void RenameTask()
    {
        TaskItem task = GetOwnedTask();
        if (task != null)
        {
            Console.Write("Enter new title: ");
            string newTitle = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(newTitle))
        {
            Console.WriteLine("Title cannot be empty.");
            return;

            Console.Write("Enter suffix (or press Enter to skip): ");
            string suffix = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(suffix))
            {
                task.Rename(newTitle);
            }
            else
            {
                task.Rename(newTitle, suffix);
            }
            Console.WriteLine($"Task renamed to: {task.Title}");
        }
    }

    private TaskItem GetOwnedTask()
    {
        Console.Write("Enter Task ID: ");
        int taskId;
        if (!int.TryParse(Console.ReadLine(), out taskId))
        {
            Console.WriteLine("Invalid Task ID.");
            return null;
        }

        TaskItem task = _taskService.GetById(taskId);
        if (task == null || task.StaffId != _currentStaff.Id)
        {
            Console.WriteLine("Task not found or not assigned to you.");
            return null;
        }

        return task;
    }
    #endregion
}
