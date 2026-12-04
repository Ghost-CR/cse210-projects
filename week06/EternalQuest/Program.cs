// Enhancement: The score unlocks four ranks, with progress and rank-up notices.
// The rank is derived from the saved score, so it is restored automatically when goals load.
class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
