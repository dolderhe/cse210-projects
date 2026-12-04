class Outdoors : BaseEvent
{
    // no limit on attendance but needs to track weather
    private string _weather;

    public Outdoors(string title, string description, string date, string time, Address address, string weather) : 
            base(title, description, date, time, address)
    {
        SetEventType("Outdoors");
        _weather = weather;
    }

    public override void DisplayFull()
    {
        base.DisplayFull();
        Console.WriteLine($"Weather will be: {_weather}\n");
    }

}