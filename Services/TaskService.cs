using System;
using System.Collections.Generic;
using TaskApp.Models;

namespace TaskApp.Services
{
    public class TaskService
    {
        private readonly List<TaskItem> _tasks = new()
        {
            new TaskItem(101, "Build Models", "Create User, Manager, Staff classes", 3),
            new TaskItem(102, "Build Menus", "Create ManagerMenu and StaffMenu", 2)
        };

        public List<TaskItem> GetAll() => _tasks;

        public TaskItem GetById(int id) => _tasks.Find(t => t.Id == id);

        public List<TaskItem> GetByStaffId(int staffId) => _tasks.FindAll(t => t.StaffId == staffId);

        public void Add(TaskItem task)
        {
            if (task == null || GetById(task.Id) != null)
            {
                Console.WriteLine("Error: Invalid task or ID already exists.");
                return;
            }

            _tasks.Add(task);
            Console.WriteLine("Task created and assigned successfully.");
        }

        public void Remove(int id)
        {
            TaskItem task = GetById(id);
            if (task == null)
            {
                Console.WriteLine("Task not found.");
                return;
            }

            _tasks.Remove(task);
            Console.WriteLine("Task removed successfully.");
        }
    }
}
