using System;
using System.Collections.Generic;
using System.Threading;

public class Activity
{
    // These values are shared by all activities and are provided by each derived class.
    private readonly string _name;
    private readonly string _description;
    private int _duration;

    // A derived class passes its name and description to this base class.
    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public void DisplayStartingMessage()
    {
        // Show the shared introduction and save a valid duration chosen by the user.
        Console.WriteLine();
        Console.WriteLine($"--- {_name} ---");
        Console.WriteLine(_description);

        Console.Write("How long, in seconds, would you like for your session? ");
        while (!int.TryParse(Console.ReadLine(), out _duration) || _duration <= 0)
        {
            Console.Write("Please enter a positive whole number of seconds: ");
        }

        // The animation signals that the activity is about to begin.
        Console.WriteLine("Get ready...");
        ShowSpinner(3);
    }

    public void DisplayEndingMessage()
    {
        // All activities share this closing message and duration summary.
        Console.WriteLine();
        Console.WriteLine("You have done a great job! Thank you for taking time to care for yourself.");
        ShowSpinner(2);
        Console.WriteLine($"You completed the {_name} for {_duration} seconds.");
        ShowSpinner(3);
        Console.WriteLine();
    }

    protected void ShowSpinner(int seconds)
    {
        // Rotate through four symbols four times per second during the pause.
        string[] frames = { "|", "/", "-", "\\" };
        int frame = 0;

        for (int tick = 0; tick < seconds * 4; tick++)
        {
            Console.Write(frames[frame]);
            Thread.Sleep(250);
            Console.Write("\b \b");
            frame = (frame + 1) % frames.Length;
        }

        Console.WriteLine();
    }

    protected void ShowCountDown(int seconds)
    {
        // Keep each number visible for about one second while its characters are erased.
        for (int count = seconds; count > 0; count--)
        {
            string display = $"{count}...";
            Console.Write(display);

            // Divide about one second among all characters in the countdown display.
            int delayPerCharacter = 1000 / display.Length;
            for (int i = 0; i < display.Length; i++)
            {
                Thread.Sleep(delayPerCharacter);
                Console.Write("\b \b");
            }
        }

        Console.WriteLine();
    }

    protected int GetDuration()
    {
        // Let derived classes read the duration without accessing the private field.
        return _duration;
    }

    // Enhancement: select prompts and questions randomly without repeating them
    // until every item in that activity's list has been used.
    protected string GetRandomUnusedItem(List<string> allItems, List<string> unusedItems)
    {
        // Return an empty string if there are no items to choose from.
        if (allItems.Count == 0)
        {
            return string.Empty;
        }

        // Refill the available list after every item has been used.
        if (unusedItems.Count == 0)
        {
            unusedItems.AddRange(allItems);
        }

        // Choose an available item and remove it so it will not repeat yet.
        int index = Random.Shared.Next(unusedItems.Count);
        string selectedItem = unusedItems[index];
        unusedItems.RemoveAt(index);
        return selectedItem;
    }
}
