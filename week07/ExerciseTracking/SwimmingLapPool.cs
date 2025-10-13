using System;

public class SwimmingLapPool : Activity
{
    private double _numberOfLaps;
    public SwimmingLapPool(DateTime date, int lenghtActivity, double numberOfLaps) : base(date, lenghtActivity)
    {
        _numberOfLaps = numberOfLaps;
    }

    public override double GetDistance()
    {
        return (_numberOfLaps * 50) / 1000;
    }

    public override double GetSpeed()
    {
        return (GetDistance() / GetLenght()) * 60.0;
    }
    public override double GetPace()
    {
        return GetLenght() / GetDistance();
    }

    public override string GetName()
    {
        return "Swimming";
    }
}