class BaseEvent
{
    //title, description, date, time, and address(location)
    private string _title;
    private string _description;
    private string _date;
    private string _time;
    private string _address;

    private string _eventType;


    public BaseEvent(string title, string description, string date, string time, Address address)
    {
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address.FormatAddress();
    }
    // method displays full details

    public virtual void DisplayFull()
    {
        Console.WriteLine($"{_eventType}:\n{_title}: {_description}\non {_date} at {_time}\n\n{_address}");
    }

    // method displays standard details
    public virtual void DisplayStandard()
    {
        Console.WriteLine($"{_title}: {_description}\non {_date} at {_time}\n{_address}\n");
    }

    // method displays short description
    public virtual void DisplayShort()
    {
        Console.WriteLine($"{_eventType}: {_title} on {_date}\n");
    }

    public void SetEventType(string eventType)
    {
        _eventType = eventType;
    }
}