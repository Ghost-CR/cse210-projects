using System;
using System.Diagnostics;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        Stopwatch timer = Stopwatch.StartNew();
        bool breatheIn = true;

        while (timer.Elapsed.TotalSeconds < GetDuration())
        {
            Console.WriteLine(breatheIn ? "Breathe in..." : "Breathe out...");

            int remaining = (int)Math.Ceiling(GetDuration() - timer.Elapsed.TotalSeconds);
            int pause = Math.Min(5, remaining);
            ShowCountDown(pause);

            breatheIn = !breatheIn;
        }

        timer.Stop();
        DisplayEndingMessage();
    }
}
