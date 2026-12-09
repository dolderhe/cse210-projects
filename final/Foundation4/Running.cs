class Running : BaseActivity
{
    // Distance method override

    public Running(string date, int length, double distance) : base(date, length)
    {
        SetActivity("Running");
        SetDistance(distance);
    }




    public override void GetSummary()
    {
        Console.WriteLine($"{GetDate()} {GetActivityName()} ({GetLength()})-Distance {GetDistance()} miles, Speed {CalculateSpeed()} mph, Pace: {CalculatePace()} min per mile");
    }
}