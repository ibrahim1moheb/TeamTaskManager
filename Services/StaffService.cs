using System;
using System.Collections.Generic;

internal class StaffService : IStaffService
{
    #region Attributes
    private List<User> _users;
    #endregion

    #region Constructor
    public StaffService()
    {
        _users = new List<User>
        {
            new Manager(1, "Ibrahim"),
            new Staff(2, "Hassan"),
            new Staff(3, "Yousef")
        };
    }
    #endregion

    #region Methods
    public List<User> GetAll()
    {
        return _users;
    }

    public User GetById(int id)
    {
        foreach (User user in _users)
        {
            if (user.Id == id)
            {
                return user;
            }
        }
        return null;
    }

    public void Add(User user)
    {
        if (user != null && GetById(user.Id) == null)
        {
            _users.Add(user);
            Console.WriteLine("Staff added successfully.");
        }
        else
        {
            Console.WriteLine("Error: Invalid user or ID already exists.");
        }
    }

    public void Edit(int id, string newName)
    {
        User user = GetById(id);
        if (user != null)
        {
            user.Name = newName;
            Console.WriteLine("Staff updated successfully.");
        }
        else
        {
            Console.WriteLine("User not found.");
        }
    }

    public void Remove(int id)
    {
        User user = GetById(id);
        if (user != null)
        {
            _users.Remove(user);
            Console.WriteLine("Staff removed successfully.");
        }
        else
        {
            Console.WriteLine("User not found.");
        }
    }
    #endregion
}
