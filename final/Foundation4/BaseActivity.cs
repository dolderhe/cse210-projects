class BaseActivity
{
    // Date and Length
    private string _date;
    private int _length; // in minutes

    private double _distance;
    private string _activity;
    private List<BaseActivity> _activityList;


    public BaseActivity(string date, int length)
    {
        _date = date;
        _length = length;
        SetActivity("Base Activity");
    }

    public void SetActivity(string activity)
    {
        _activity = activity;
    }

    public void SetDistance(double distance)
    {
        _distance = distance;
    }

    public string GetActivityName()
    {
        return _activity;
    }
    public string GetDate()
    {
        return _date;
    }

    public int GetLength()
    {
        return _length;
    }

    public double GetDistance()
    {
        return _distance;
    }

    // Distance, Speed, Pace METHODS
    
    public virtual void CalculateDistance()
    {
        
    }
    public virtual double CalculateSpeed()
    {
        return _distance / _length * 60;;
    }

    public virtual double CalculatePace()
    {
        return _length / _distance;
    } 

    // Summary (day month year activity (length)-Distance, Speed, Pace)
    public virtual void GetSummary()
    {
        Console.WriteLine($"{GetDate()} {GetActivityName()} ({GetLength()})-Distance {GetDistance()} miles, Speed {CalculateSpeed()} mph, Pace: {CalculatePace()} min per mile");
    }
}