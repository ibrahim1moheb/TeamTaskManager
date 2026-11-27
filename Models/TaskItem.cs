namespace TaskApp.Models;

public class TaskItem
{
    private string _title = string.Empty;

    public int Id { get; }

    public string Title
    {
        get => _title;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Task title cannot be empty.", nameof(value));
            }

            _title = value.Trim();
        }
    }

    public int StaffId { get; set; }
    public string Description { get; set; }
    public bool IsDone { get; private set; }

    public TaskItem(int id, string title, string description, int staffId)
    {
        Id = id;
        Title = title;
        Description = description ?? string.Empty;
        StaffId = staffId;
        IsDone = false;
    }

    public void MarkDone()
    {
        IsDone = true;
    }

    public void Rename(string title)
    {
        Title = title;
    }

    public void Rename(string title, string suffix)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Task title cannot be empty.", nameof(title));
        }

        Title = string.IsNullOrWhiteSpace(suffix)
            ? title.Trim()
            : $"{title.Trim()} ({suffix.Trim()})";
    }
}
