// Enhancement: Reflection prompts/questions and listing prompts are not repeated
// until every item in the corresponding list has been used during this program session.
using System;

class Program
{
    static void Main(string[] args)
    {
        BreathingActivity breathingActivity = new BreathingActivity();
        ReflectionActivity reflectionActivity = new ReflectionActivity();
        ListingActivity listingActivity = new ListingActivity();

        bool running = true;
        while (running)
        {
            Console.WriteLine("\nMindfulness Activities");
            Console.WriteLine("  1. Breathing Activity");
            Console.WriteLine("  2. Reflection Activity");
            Console.WriteLine("  3. Listing Activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Choose an activity: ");

            string choice = Console.ReadLine();
            switch (choice?.Trim())
            {
                case "1":
                    breathingActivity.Run();
                    break;
                case "2":
                    reflectionActivity.Run();
                    break;
                case "3":
                    listingActivity.Run();
                    break;
                case "4":
                    running = false;
                    Console.WriteLine("Take care. Goodbye!");
                    break;
                default:
                    Console.WriteLine("Please choose 1, 2, 3, or 4.");
                    break;
            }
        }
    }
}
