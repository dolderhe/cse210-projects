class Receptions : BaseEvent
{
    // requires rsvp or registration beforehand
    private string _email;

    public Receptions(string title, string description, string date, string time, Address address, string email) : 
            base(title, description, date, time, address)
    {
        SetEventType("Reception");
        _email = email;
    }


    public override void DisplayFull()
    {
        base.DisplayFull();
        Console.WriteLine($"RSVP here: {_email}\n");
    }
}