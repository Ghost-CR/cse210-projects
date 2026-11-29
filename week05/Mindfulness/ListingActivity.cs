using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;

public class ListingActivity : Activity
{
    private readonly List<string> _prompts = new List<string>
    {
        "Who are people that you appreciate?",
        "What are some personal strengths of yours?",
        "Who are people that you have helped this week?",
        "When have you felt the Holy Ghost this month?",
        "Who are some of your personal heroes?"
    };

    private readonly List<string> _unusedPrompts = new List<string>();
    private readonly List<string> _responses = new List<string>();

    public ListingActivity()
        : base(
            "Listing Activity",
            "This activity will help you reflect on the good things in your life by listing as many things as you can in a certain area.")
    {
    }

    public void Run()
    {
        _responses.Clear();
        DisplayStartingMessage();

        Console.WriteLine();
        Console.WriteLine("List as many responses as you can for this prompt:");
        Console.WriteLine($"--- {GetRandomPrompt()} ---");
        Console.WriteLine("Take a moment to think about it.");
        ShowCountDown(5);

        GetListFromUser();

        Console.WriteLine();
        Console.WriteLine($"You listed {_responses.Count} item(s).");
        DisplayEndingMessage();
    }

    private string GetRandomPrompt()
    {
        return GetRandomUnusedItem(_prompts, _unusedPrompts);
    }

    private void GetListFromUser()
    {
        Console.WriteLine("Type one item at a time and press Enter. Your time starts now.");
        Console.Write("> ");

        Stopwatch timer = Stopwatch.StartNew();
        StringBuilder currentResponse = new StringBuilder();

        while (timer.Elapsed.TotalSeconds < GetDuration())
        {
            if (!Console.KeyAvailable)
            {
                Thread.Sleep(50);
                continue;
            }

            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter)
            {
                StoreResponse(currentResponse.ToString());
                currentResponse.Clear();
                Console.WriteLine();

                if (timer.Elapsed.TotalSeconds < GetDuration())
                {
                    Console.Write("> ");
                }
            }
            else if (key.Key == ConsoleKey.Backspace)
            {
                if (currentResponse.Length > 0)
                {
                    currentResponse.Remove(currentResponse.Length - 1, 1);
                    Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                currentResponse.Append(key.KeyChar);
                Console.Write(key.KeyChar);
            }
        }

        StoreResponse(currentResponse.ToString());
        Console.WriteLine();
        timer.Stop();
    }

    private void StoreResponse(string response)
    {
        string trimmedResponse = response.Trim();
        if (!string.IsNullOrWhiteSpace(trimmedResponse))
        {
            _responses.Add(trimmedResponse);
        }
    }
}
