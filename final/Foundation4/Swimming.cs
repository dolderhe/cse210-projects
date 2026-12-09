class Swimming : BaseActivity
{
    // Number of Laps
        // length of lap is 50 meters
    private double _numLaps;

    public Swimming(string date, int length, double numLaps): base(date, length)
    {
        _numLaps = numLaps;
        SetActivity("Swimming");
        CalculateDistance();
    }

    public override void CalculateDistance()
    {
        double calcDistance = Math.Round(_numLaps * (50.0/1000) * .62, 2);
        SetDistance(calcDistance);
    }

}