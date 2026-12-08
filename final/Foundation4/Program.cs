using System;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
        List<Exercise> activities = [];
        Swimming swimming = new Swimming(20, "12/7/2026", 30);
        Running running = new Running(5, "1/5/2027", 60);
        Biking biking = new Biking(20, "3/3/2027", 40);

        activities.Add(swimming);
        activities.Add(running);
        activities.Add(biking);

        foreach (Exercise item in activities)
        {
            Console.WriteLine(item.GetSummary());
        }
    }
}