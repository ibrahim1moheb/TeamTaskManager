using System;
using TaskApp.Interfaces;
using TaskApp.Models;
using TaskApp.Services;

namespace TaskApp.Menus
{
    public class StaffMenu : IMenu
    {
        private readonly Staff _currentStaff;
        private readonly TaskService _taskService;

        public StaffMenu(Staff currentStaff, TaskService taskService)
        {
            _currentStaff = currentStaff;
            _taskService = taskService;
        }

        public void Display()
        {
            while (true)
            {
                Console.WriteLine($"\n=== Staff Menu ({_currentStaff.Name}) ===");
                Console.WriteLine("1. View assigned tasks");
                Console.WriteLine("2. View task details");
                Console.WriteLine("3. Mark task as done");
                Console.WriteLine("4. Rename task");
                Console.WriteLine("0. Logout");
                Console.Write("Choose an option: ");

                switch (Console.ReadLine())
                {
                    case "1": ViewAssignedTasks(); break;
                    case "2": ViewTaskDetails(); break;
                    case "3": MarkTaskAsDone(); break;
                    case "4": RenameTask(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid choice. Try again."); break;
                }
            }
        }

        private void ViewAssignedTasks()
        {
            Console.WriteLine("\n--- Your Assigned Tasks ---");
            var myTasks = _taskService.GetByStaffId(_currentStaff.Id);

            if (myTasks.Count == 0)
            {
                Console.WriteLine("You have no tasks assigned.");
                return;
            }

            foreach (var task in myTasks)
            {
                string status = task.IsDone ? "Done" : "Pending";
                Console.WriteLine($"ID: {task.Id} | Title: {task.Title} | Status: {status}");
            }
        }

        private void ViewTaskDetails()
        {
            TaskItem task = GetOwnedTask();
            if (task == null) return;

            Console.WriteLine("\n--- Task Details ---");
            Console.WriteLine($"ID: {task.Id}");
            Console.WriteLine($"Title: {task.Title}");
            Console.WriteLine($"Description: {task.Description}");
            Console.WriteLine($"Status: {(task.IsDone ? "Done" : "Pending")}");
        }

        private void MarkTaskAsDone()
        {
            TaskItem task = GetOwnedTask();
            if (task == null) return;

            task.MarkDone();
            Console.WriteLine("Task marked as Done!");
        }

        private void RenameTask()
        {
            TaskItem task = GetOwnedTask();
            if (task == null) return;

            Console.Write("Enter new title: ");
            string newTitle = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(newTitle))
            {
                Console.WriteLine("Title cannot be empty.");
                return;
            }

            Console.Write("Enter suffix (or press Enter to skip): ");
            string suffix = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(suffix))
                task.Rename(newTitle);
            else
                task.Rename(newTitle, suffix);

            Console.WriteLine($"Task renamed to: {task.Title}");
        }

        private TaskItem GetOwnedTask()
        {
            Console.Write("Enter Task ID: ");
            if (!int.TryParse(Console.ReadLine(), out int taskId))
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
    }
}
