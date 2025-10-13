using System;

public class Running : Activity
{
    private double _distance;
    public Running(DateTime date, int lenghtActivity, double distance) : base(date, lenghtActivity)
    {
        _distance = distance;
    }
    public override double GetDistance()
    {
        return _distance;
    }
    public override double GetSpeed()
    {
        return (GetDistance() / GetLenght()) * 60;
    }
    public override string GetName()
    {
        return "Running";
    }

    public override double GetPace()
    {
        return GetLenght() / GetDistance();
    }

}