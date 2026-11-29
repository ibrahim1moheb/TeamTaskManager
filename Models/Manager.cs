namespace TaskApp.Models
{
    public class Manager : User
    {
        public Manager(int id, string name) : base(id, name) { }

        public override string GetRole() => "Manager";
    }
}
