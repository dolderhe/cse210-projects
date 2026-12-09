using System;

class Program
{
    static void Main(string[] args)
    {
        List<BaseActivity> _activities = new List<BaseActivity>();

        Running myRunning = new Running("07 Nov 2005", 30, 4.3);
        _activities.Add(myRunning);

        Swimming mySwimming = new Swimming("03 July 2027", 40, 30);
        _activities.Add(mySwimming);

        Biking myBike = new Biking("12 Dec 2026", 34, 4.5);
        _activities.Add(myBike);

        foreach(BaseActivity activity in _activities)
        {
            activity.GetSummary();
        }
    }
}