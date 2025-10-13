using System;

public class StationaryBicycle : Activity
{
    private double _speed;

    public StationaryBicycle(DateTime date, int lenghtActivity, double speed) : base(date, lenghtActivity)
    {
        _speed = speed;
    }

    public override double GetSpeed()
    {
        return _speed;
    }
    public override double GetDistance()
    {
        return (_speed * GetLenght()) / 60;
    }

    public override string GetName()
    {
        return "Cycling";
    }

    public override double GetPace()
    {
        return GetLenght() / GetDistance();
    }
}