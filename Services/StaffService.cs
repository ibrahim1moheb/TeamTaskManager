using System;
using System.Collections.Generic;
using TaskApp.Models;

namespace TaskApp.Services
{
    public class StaffService
    {
        private readonly List<User> _users = new()
        {
            new Manager(1, "Ibrahim"),
            new Staff(2, "Hassan"),
            new Staff(3, "Yousef")
        };

        public List<User> GetAll() => _users;

        public User GetById(int id) => _users.Find(u => u.Id == id);

        public void Add(User user)
        {
            if (user == null || GetById(user.Id) != null)
            {
                Console.WriteLine("Error: Invalid user or ID already exists.");
                return;
            }

            _users.Add(user);
            Console.WriteLine("Staff added successfully.");
        }

        public void Edit(int id, string newName)
        {
            User user = GetById(id);
            if (user == null)
            {
                Console.WriteLine("User not found.");
                return;
            }

            user.Name = newName;
            Console.WriteLine("Staff updated successfully.");
        }

        public void Remove(int id)
        {
            User user = GetById(id);
            if (user == null)
            {
                Console.WriteLine("User not found.");
                return;
            }

            _users.Remove(user);
            Console.WriteLine("Staff removed successfully.");
        }
    }
}
