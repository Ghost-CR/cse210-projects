using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;

public class ListingActivity : Activity
{
    // These prompts offer positive topics for the user to list.
    private readonly List<string> _prompts = new List<string>
    {
        "Who are people that you appreciate?",
        "What are some personal strengths of yours?",
        "Who are people that you have helped this week?",
        "When have you felt the Holy Ghost this month?",
        "Who are some of your personal heroes?"
    };

    // Track prompts that have not appeared yet to avoid repeats until the list is used.
    private readonly List<string> _unusedPrompts = new List<string>();

    // Store this session's responses so their count can be displayed at the end.
    private readonly List<string> _responses = new List<string>();

    // Pass this activity's information to the base class for the shared messages.
    public ListingActivity()
        : base(
            "Listing Activity",
            "This activity will help you reflect on the good things in your life by listing as many things as you can in a certain area.")
    {
    }

    public void Run()
    {
        // Start each session with an empty response list.
        _responses.Clear();
        DisplayStartingMessage();

        // Present the topic and give the user a few seconds to think before listing items.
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
        // Select a prompt using the no-repeat random selector in Activity.
        return GetRandomUnusedItem(_prompts, _unusedPrompts);
    }

    private void GetListFromUser()
    {
        // Read individual keys so the timer can end even if the user does not press Enter.
        Console.WriteLine("Type one item at a time and press Enter. Your time starts now.");
        Console.Write("> ");

        // Stopwatch limits the activity; StringBuilder holds the response being typed.
        Stopwatch timer = Stopwatch.StartNew();
        StringBuilder currentResponse = new StringBuilder();

        while (timer.Elapsed.TotalSeconds < GetDuration())
        {
            // Briefly wait when no key is pressed to avoid an unnecessary busy loop.
            if (!Console.KeyAvailable)
            {
                Thread.Sleep(50);
                continue;
            }

            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter)
            {
                // Enter saves the current response and starts a new one.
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
                // Backspace lets the user correct the current response.
                if (currentResponse.Length > 0)
                {
                    currentResponse.Remove(currentResponse.Length - 1, 1);
                    Console.Write("\b \b");
                }
            }
            else if (!char.IsControl(key.KeyChar))
            {
                // Add and display ordinary characters as the user types.
                currentResponse.Append(key.KeyChar);
                Console.Write(key.KeyChar);
            }
        }

        // Save any partial response that was being typed when time expired.
        StoreResponse(currentResponse.ToString());
        Console.WriteLine();
        timer.Stop();
    }

    private void StoreResponse(string response)
    {
        // Trim whitespace and ignore blank entries so only real responses are counted.
        string trimmedResponse = response.Trim();
        if (!string.IsNullOrWhiteSpace(trimmedResponse))
        {
            _responses.Add(trimmedResponse);
        }
    }
}
