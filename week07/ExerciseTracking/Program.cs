using System;
using System.Buffers;

class Program
{
    static void Main(string[] args)
    {
        ActivityManger maneger = new ActivityManger();
        maneger.AddActivity(new Running("Running", "Mon 7th Dec", 20, 300));
        maneger.AddActivity(new Swimming("Swimming", "Tue 8th Dec", 40, 100));
        maneger.AddActivity(new Cycling("Cycling", "Wed 9th Dec", 10, 1000));

        maneger.DisplaySummary();
        
    }
}