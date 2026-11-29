using System;
using System.Collections.Generic;
using System.Threading;

public class Activity
{
    private readonly string _name;
    private readonly string _description;
    private int _duration;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public void DisplayStartingMessage()
    {
        Console.WriteLine();
        Console.WriteLine($"--- {_name} ---");
        Console.WriteLine(_description);

        Console.Write("How long, in seconds, would you like for your session? ");
        while (!int.TryParse(Console.ReadLine(), out _duration) || _duration <= 0)
        {
            Console.Write("Please enter a positive whole number of seconds: ");
        }

        Console.WriteLine("Get ready...");
        ShowSpinner(3);
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("You have done a great job! Thank you for taking time to care for yourself.");
        ShowSpinner(2);
        Console.WriteLine($"You completed the {_name} for {_duration} seconds.");
        ShowSpinner(3);
        Console.WriteLine();
    }

    protected void ShowSpinner(int seconds)
    {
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
        for (int count = seconds; count > 0; count--)
        {
            string display = $"{count}...";
            Console.Write(display);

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
        return _duration;
    }

    // Enhancement: select prompts and questions randomly without repeating them
    // until every item in that activity's list has been used.
    protected string GetRandomUnusedItem(List<string> allItems, List<string> unusedItems)
    {
        if (allItems.Count == 0)
        {
            return string.Empty;
        }

        if (unusedItems.Count == 0)
        {
            unusedItems.AddRange(allItems);
        }

        int index = Random.Shared.Next(unusedItems.Count);
        string selectedItem = unusedItems[index];
        unusedItems.RemoveAt(index);
        return selectedItem;
    }
}
