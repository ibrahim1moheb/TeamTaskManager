using System;
using TaskApp.Interfaces;
using TaskApp.Models;
using TaskApp.Services;

namespace TaskApp.Menus
{
    public class ManagerMenu : IMenu
    {
        private readonly StaffService _staffService;
        private readonly TaskService _taskService;

        public ManagerMenu(StaffService staffService, TaskService taskService)
        {
            _staffService = staffService;
            _taskService = taskService;
        }

        public void Display()
        {
            while (true)
            {
                Console.WriteLine("\n=== Manager Menu ===");
                Console.WriteLine("1. View all staff");
                Console.WriteLine("2. Add staff");
                Console.WriteLine("3. Edit staff");
                Console.WriteLine("4. Remove staff");
                Console.WriteLine("5. Create and assign task");
                Console.WriteLine("6. View all tasks");
                Console.WriteLine("0. Logout");
                Console.Write("Choose an option: ");

                switch (Console.ReadLine())
                {
                    case "1": ViewAllStaff(); break;
                    case "2": AddStaff(); break;
                    case "3": EditStaff(); break;
                    case "4": RemoveStaff(); break;
                    case "5": CreateAndAssignTask(); break;
                    case "6": ViewAllTasks(); break;
                    case "0": return;
                    default: Console.WriteLine("Invalid choice. Try again."); break;
                }
            }
        }

        private void ViewAllStaff()
        {
            Console.WriteLine("\n--- All Users ---");
            foreach (var user in _staffService.GetAll())
            {
                user.Describe();
                Console.WriteLine("-----------------");
            }
        }

        private void AddStaff()
        {
            Console.Write("Enter new Staff ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            Console.Write("Enter Staff Name: ");
            string name = Console.ReadLine();

            _staffService.Add(new Staff(id, name));
        }

        private void EditStaff()
        {
            Console.Write("Enter Staff ID to edit: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            Console.Write("Enter new Name: ");
            _staffService.Edit(id, Console.ReadLine());
        }

        private void RemoveStaff()
        {
            Console.Write("Enter Staff ID to remove: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            _staffService.Remove(id);
        }

        private void CreateAndAssignTask()
        {
            Console.Write("Enter Task ID: ");
            if (!int.TryParse(Console.ReadLine(), out int taskId))
            {
                Console.WriteLine("Invalid Task ID.");
                return;
            }

            Console.Write("Enter Task Title: ");
            string title = Console.ReadLine();

            Console.Write("Enter Task Description: ");
            string description = Console.ReadLine();

            Console.Write("Enter Staff ID to assign: ");
            if (!int.TryParse(Console.ReadLine(), out int staffId) || _staffService.GetById(staffId) == null)
            {
                Console.WriteLine("Error: Staff ID does not exist.");
                return;
            }

            _taskService.Add(new TaskItem(taskId, title, description, staffId));
        }

        private void ViewAllTasks()
        {
            Console.WriteLine("\n--- All Tasks ---");
            foreach (var task in _taskService.GetAll())
            {
                string status = task.IsDone ? "Done" : "Pending";
                Console.WriteLine($"ID: {task.Id} | Title: {task.Title} | Staff ID: {task.StaffId} | Status: {status}");
            }
        }
    }
}
