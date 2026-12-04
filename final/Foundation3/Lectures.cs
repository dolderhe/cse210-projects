class Lectures : BaseEvent
{
    // Has a speaker and limited capacity
    private string _eventSpeaker;
    private int _eventCapacity;

    public Lectures(string title, string description, string date, string time, Address address, string eventSpeaker, int eventCapacity) : 
        base(title, description, date, time, address)
    {
        _eventCapacity = eventCapacity;
        _eventSpeaker = eventSpeaker;
        SetEventType("Lecture");
    }


    public override void DisplayFull()
    {
        base.DisplayFull();
        Console.WriteLine($"\nEvent Speaker: {_eventSpeaker}\nMax Capacity: {_eventCapacity}\n");
    }

}