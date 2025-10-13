using System;

public abstract class Activity
{
    private DateTime _date;
    private int _lenghtActivity;

    public Activity(DateTime date, int lenghtActivity)
    {
        _date = date;
        _lenghtActivity = lenghtActivity;
    }

    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();
    public abstract string GetName();

    public int GetLenght()
    {
        return _lenghtActivity;
    }

    public DateTime GetDateTime()
    {
        return _date;
    }
    public string GetSummary()
    {
        return $"{_date: dd MMM yyyy} - {GetName()} ({_lenghtActivity} min) - Distance: {GetDistance()} Km - Speed: {GetSpeed()} - Pace: {GetPace()} min per km.";
    }
}