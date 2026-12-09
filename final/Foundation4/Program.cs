using System;

class Program
{
    static void Main(string[] args)
    {
        // Running myRunning = new Running("07-22-2005", 30, 4.3);
        // myRunning.GetSummary();

        Swimming mySwimming = new Swimming("03-21-2027", 40, 30);
        mySwimming.CalculateDistance();
        Console.WriteLine(mySwimming.GetDistance());
        // mySwimming.GetSummary();
    }
}