using System;
using System.Collections.Generic;
using TaskApp.Models;

internal class TaskService : ITaskService
{
    #region Attributes
    private List<TaskItem> _tasks;
    #endregion

    #region Constructor
    public TaskService()
    {
        _tasks = new List<TaskItem>
        {
            new TaskItem(101, "Build Models", "Create User, Manager, Staff classes", 3),
            new TaskItem(102, "Build Menus", "Create ManagerMenu and StaffMenu", 2)
        };
    }
    #endregion

    #region Methods
    public List<TaskItem> GetAll()
    {
        return _tasks;
    }

    public TaskItem GetById(int id)
    {
        foreach (TaskItem task in _tasks)
        {
            if (task.Id == id)
            {
                return task;
            }
        }
        return null;
    }

    public List<TaskItem> GetByStaffId(int staffId)
    {
        List<TaskItem> staffTasks = new List<TaskItem>();
        foreach (TaskItem task in _tasks)
        {
            if (task.StaffId == staffId)
            {
                staffTasks.Add(task);
            }
        }
        return staffTasks;
    }

    public void Add(TaskItem task)
    {
        if (task != null && GetById(task.Id) == null)
        {
            _tasks.Add(task);
            Console.WriteLine("Task created and assigned successfully.");
        }
        else
        {
            Console.WriteLine("Error: Invalid task or ID already exists.");
        }
    }

    public void Edit(int id, string newTitle, string newDescription, int newStaffId)
    {
        TaskItem task = GetById(id);
        if (task != null)
        {
            task.Rename(newTitle);
            task.Description = newDescription;
            task.StaffId = newStaffId;
            Console.WriteLine("Task updated successfully.");
        }
        else
        {
            Console.WriteLine("Task not found.");
        }
    }

    public void Remove(int id)
    {
        TaskItem task = GetById(id);
        if (task != null)
        {
            _tasks.Remove(task);
            Console.WriteLine("Task removed successfully.");
        }
        else
        {
            Console.WriteLine("Task not found.");
        }
    }
    #endregion
}
