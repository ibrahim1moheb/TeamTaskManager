using System;
using TaskApp.Interfaces;
using TaskApp.Menus;
using TaskApp.Models;
using TaskApp.Services;

namespace TaskApp
{
    class Program
    {
        static void Main()
        {
            var staffService = new StaffService();
            var taskService = new TaskService();

            while (true)
            {
                Console.WriteLine("\n=== Task Management System ===");
                Console.Write("Enter your User ID (or 0 to Exit): ");

                if (!int.TryParse(Console.ReadLine(), out int userId))
                {
                    Console.WriteLine("Invalid input.");
                    continue;
                }

                if (userId == 0) break;

                User user = staffService.GetById(userId);
                if (user == null)
                {
                    Console.WriteLine("User not found.");
                    continue;
                }

                // Polymorphism via Interface
                IMenu menu = user is Manager
                    ? new ManagerMenu(staffService, taskService)
                    : new StaffMenu((Staff)user, taskService);

                menu.Display();
            }

            Console.WriteLine("Goodbye!");
        }
    }
}
