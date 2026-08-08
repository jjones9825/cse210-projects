using System;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        
        List<Activity> activities = new List<Activity>();

        Running running = new Running("03 August 2026", 30, 3.0);

        Cycling cycling = new Cycling("04 August 2026", 45, 12.0);

        Swimming swimming = new Swimming("05 August 2026", 40, 20);
    
        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);
    
        foreach(Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    
    }
}