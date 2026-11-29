using System;

class Program
{
    static void Main(string[] args)
    {
        Assignment a1 = new Assignment("Gary Mueras", "Physics");
        Console.WriteLine(a1.GetSummary());

        MathAssignment a2 = new MathAssignment("Gary Mueras", "Quantum Mechanics", "10.10", "9-10");
        Console.WriteLine(a2.GetSummary());
        Console.WriteLine(a2.GetHomework());

        WritingAssignment a3 = new WritingAssignment("Joaquin Rocha", "Asian History", "Gengis Kan Battles");
        Console.WriteLine(a3.GetSummary());
        Console.WriteLine(a3.GetWritingInformation());
    }
}