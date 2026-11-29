namespace TaskApp.Models
{
    public class TaskItem
    {
        public int Id { get; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int StaffId { get; set; }
        public bool IsDone { get; private set; }

        public TaskItem(int id, string title, string description, int staffId)
        {
            Id = id;
            Title = title;
            Description = description;
            StaffId = staffId;
            IsDone = false;
        }

        public void MarkDone() => IsDone = true;

        // Polymorphism (Method Overloading)
        public void Rename(string title)
        {
            if (!string.IsNullOrWhiteSpace(title))
                Title = title.Trim();
        }

        public void Rename(string title, string suffix)
        {
            if (string.IsNullOrWhiteSpace(title)) return;

            Title = string.IsNullOrWhiteSpace(suffix)
                ? title.Trim()
                : $"{title.Trim()} - {suffix.Trim()}";
        }
    }
}
