using System;
using System.Diagnostics;

public class BreathingActivity : Activity
{
    // The base class stores this activity's name and description.
    public BreathingActivity()
        : base(
            "Breathing Activity",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")
    {
    }

    public void Run()
    {
        // The inherited method asks for and saves the total session duration.
        DisplayStartingMessage();

        // Start measuring the session after the preparation message.
        Stopwatch timer = Stopwatch.StartNew();
        bool breatheIn = true;

        // Alternate the breathing instructions until the requested duration is reached.
        while (timer.Elapsed.TotalSeconds < GetDuration())
        {
            Console.WriteLine(breatheIn ? "Breathe in..." : "Breathe out...");

            // Pause for up to five seconds, shortening the last pause if less time remains.
            int remaining = (int)Math.Ceiling(GetDuration() - timer.Elapsed.TotalSeconds);
            int pause = Math.Min(5, remaining);
            ShowCountDown(pause);

            // Switch the instruction for the next cycle.
            breatheIn = !breatheIn;
        }

        timer.Stop();
        DisplayEndingMessage();
    }
}
