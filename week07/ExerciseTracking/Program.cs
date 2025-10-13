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

        Running running1 = new Running(new DateTime(2025, 02, 18), 60, 20);
        activities.Add(running1);

        StationaryBicycle stationaryBicycle1 = new StationaryBicycle(new DateTime(2023, 02, 26), 80, 30);
        activities.Add(stationaryBicycle1);

        SwimmingLapPool swimmingLapPool1 = new SwimmingLapPool(new DateTime(2026, 10, 10), 15, 5);
        activities.Add(swimmingLapPool1);


        foreach(Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }


    }
}