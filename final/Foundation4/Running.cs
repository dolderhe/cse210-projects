class Running : BaseActivity
{
    // Distance method override
    public Running(string date, int length, double distance) : base(date, length)
    {
        SetActivity("Running");
        SetDistance(distance);
    }

}