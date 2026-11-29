using System;
using System.Collections.Generic;
using System.Diagnostics;

public class ReflectionActivity : Activity
{
    private readonly List<string> _prompts = new List<string>
    {
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something really difficult.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you did something truly selfless."
    };

    private readonly List<string> _questions = new List<string>
    {
        "Why was this experience meaningful to you?",
        "Have you ever done anything like this before?",
        "How did you get started?",
        "How did you feel when it was complete?",
        "What made this time different from other times when you were not as successful?",
        "What is your favorite thing about this experience?",
        "What could you learn from this experience that applies to other situations?",
        "What did you learn about yourself through this experience?",
        "How can you keep this experience in mind in the future?"
    };

    private readonly List<string> _unusedPrompts = new List<string>();
    private readonly List<string> _unusedQuestions = new List<string>();

    public ReflectionActivity()
        : base(
            "Reflection Activity",
            "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.")
    {
    }

    public void Run()
    {
        DisplayStartingMessage();
        DisplayPrompt();

        Stopwatch timer = Stopwatch.StartNew();
        DisplayQuestions(timer);
        timer.Stop();

        DisplayEndingMessage();
    }

    private string GetRandomPrompt()
    {
        return GetRandomUnusedItem(_prompts, _unusedPrompts);
    }

    private string GetRandomQuestion()
    {
        return GetRandomUnusedItem(_questions, _unusedQuestions);
    }

    private void DisplayPrompt()
    {
        Console.WriteLine();
        Console.WriteLine("Consider the following experience:");
        Console.WriteLine($"--- {GetRandomPrompt()} ---");
    }

    private void DisplayQuestions(Stopwatch timer)
    {
        while (timer.Elapsed.TotalSeconds < GetDuration())
        {
            Console.WriteLine();
            Console.WriteLine(GetRandomQuestion());

            int remaining = (int)Math.Ceiling(GetDuration() - timer.Elapsed.TotalSeconds);
            int pause = Math.Min(5, remaining);
            ShowSpinner(pause);
        }
    }
}
