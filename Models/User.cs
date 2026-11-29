using System;

namespace TaskApp.Models
{
    public abstract class User
    {
        public int Id { get; }
        private string _name;

        public string Name
        {
            get => _name;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _name = value.Trim();
            }
        }

        protected User(int id, string name)
        {
            Id = id;
            Name = name;
        }

        // Abstraction: derived classes must define their role
        public abstract string GetRole();

        public virtual void Describe()
        {
            Console.WriteLine($"ID: {Id} | Name: {Name} | Role: {GetRole()}");
        }
    }
}
