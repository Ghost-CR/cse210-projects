// Enhancement: Reflection prompts/questions and listing prompts are not repeated
// until every item in the corresponding list has been used during this program session.
// The prompts and questions do not repeat until their lists have been used.
using System;

class Program
{
    static void Main(string[] args)
    {
        // Create each activity once so its random prompt history is preserved
        // if the user selects that activity again from the menu.
        BreathingActivity breathingActivity = new BreathingActivity();
        ReflectionActivity reflectionActivity = new ReflectionActivity();
        ListingActivity listingActivity = new ListingActivity();

        bool running = true;
        // Repeat the menu until the user chooses to quit.
        while (running)
        {
            Console.WriteLine("\nMindfulness Activities");
            Console.WriteLine("  1. Breathing Activity");
            Console.WriteLine("  2. Reflection Activity");
            Console.WriteLine("  3. Listing Activity");
            Console.WriteLine("  4. Quit");
            Console.Write("Choose an activity: ");

            string choice = Console.ReadLine();
            // Each menu choice delegates the activity to its Run() method.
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
                    // An invalid choice does not start an activity.
                    Console.WriteLine("Please choose 1, 2, 3, or 4.");
                    break;
            }
        }
    }
}
