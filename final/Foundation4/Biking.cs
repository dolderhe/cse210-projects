class Biking : BaseActivity
{
    // Speed

    public Biking(string date, int length, double distance) : base(date, length)
    {
        SetActivity("Biking");
        SetDistance(distance);
    }
}