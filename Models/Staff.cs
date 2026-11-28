class Staff : User
{
    public Staff(int id, string name) : base(id, name)
    {
    }
    public override void ShowMenue()
    {
        //Should the business logic define something specific here, or can I put anything?
    }

    public override void Describe()
    {
        base.Describe();
        //Should the business logic define something specific here, or can I put anything?
    }
}
