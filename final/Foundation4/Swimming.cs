class Swimming : BaseActivity
{
    // Number of Laps
        // length of lap is 50 meters
    private double _numLaps;

    public Swimming(string date, int length, double numLaps): base(date, length)
    {
        _numLaps = numLaps;
        SetActivity("Swimming");
    }

    public override void CalculateDistance()
    {
        double calcDistance = _numLaps * (50/1000) * .62;
        SetDistance(calcDistance);
    }

    public override void GetSummary()
    {
    Console.WriteLine($"{GetDate()} {GetActivityName()} ({GetLength()})-Distance {GetDistance()} miles, Speed {CalculateSpeed()} mph, Pace: {CalculatePace()} min per mile");
    
    }

}