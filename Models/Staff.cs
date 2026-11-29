namespace TaskApp.Models
{
    public class Staff : User
    {
        public Staff(int id, string name) : base(id, name) { }

        public override string GetRole() => "Staff";
    }
}
