using System;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        Running running = new Running(new DateTime(13,10,2025), 30, 10);
        activities.Add(running);

        StationaryBicycle stationaryBicycle = new StationaryBicycle(new DateTime(14,10,2025), 95, 30);
        activities.Add(stationaryBicycle);

        SwimmingLapPool swimmingLapPool = new SwimmingLapPool(new DateTime(15, 12, 2025), 45, 15);
        activities.Add(swimmingLapPool);

        foreach(Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }


    }
}