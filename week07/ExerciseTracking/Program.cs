using System;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        Running running = new Running(new DateTime(2025, 10, 13), 30, 10);
        activities.Add(running);

        StationaryBicycle stationaryBicycle = new StationaryBicycle(new DateTime(2025, 10, 14), 95, 30);
        activities.Add(stationaryBicycle);

        SwimmingLapPool swimmingLapPool = new SwimmingLapPool(new DateTime(2024, 07, 09), 45, 15);
        activities.Add(swimmingLapPool);

        foreach(Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }


    }
}