internal abstract class User
{
   public int Id { get; }
   private string _name;
   public string Name
    {
        get {  return _name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Please enter a valid name!");
            }
            else
            {
                _name = value;
            }
        }
    }
   
   protected User(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public abstract void ShowMenue();

    public virtual void Describe()
    {
        Console.WriteLine($"Id: {Id}\nName: {Name}");
    }
}
