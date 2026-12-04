// Coordinates the menu, goal list, scoring, and saving/loading for the application.
public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    // Runs the menu and routes each choice to the goal operation that handles it.
    public void Start()
    {
        Console.Write("Player name: ");
        string playerName = ReadNonEmptyText();

        bool keepRunning = true;
        while (keepRunning)
        {
            Console.WriteLine();
            DisplayPlayerInfo(playerName);
            Console.WriteLine("Eternal Quest");
            Console.WriteLine("1. Create a new goal");
            Console.WriteLine("2. List goals");
            Console.WriteLine("3. Record an event");
            Console.WriteLine("4. Save goals");
            Console.WriteLine("5. Load goals");
            Console.WriteLine("6. Quit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine()?.Trim() ?? string.Empty;
            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoalDetails();
                    break;
                case "3":
                    RecordEvent();
                    break;
                case "4":
                    SaveGoals();
                    break;
                case "5":
                    LoadGoals();
                    break;
                case "6":
                    keepRunning = false;
                    Console.WriteLine("Keep working toward your goals!");
                    break;
                default:
                    Console.WriteLine("Please choose 1, 2, 3, 4, 5, or 6.");
                    break;
            }
        }
    }

    // Shows the score and the rank calculated from that score.
    public void DisplayPlayerInfo(string playerName)
    {
        string rank = GetRankTitle(_score);
        int nextRankScore = GetNextRankScore(_score);

        Console.WriteLine($"Player: {playerName} | Score: {_score} | Rank: {rank}");
        if (nextRankScore == 0)
        {
            Console.WriteLine("You have reached the highest rank!");
        }
        else
        {
            Console.WriteLine($"Points to next rank: {nextRankScore - _score}");
        }
    }

    // Lists goal names with indexes that can be used when recording an event.
    public void ListGoalNames()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("There are no goals yet.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }
    }

    // Uses polymorphism: each goal builds its own status and progress text.
    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("There are no goals yet.");
            return;
        }

        Console.WriteLine("Your goals:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    // Collects goal details and constructs the selected derived goal type.
    public void CreateGoal()
    {
        Console.WriteLine("Choose a goal type:");
        Console.WriteLine("1. Simple goal");
        Console.WriteLine("2. Eternal goal");
        Console.WriteLine("3. Checklist goal");
        int choice = ReadInt("Goal type: ", 1, 3);

        string shortName = ReadRequiredValue("Short name: ");
        string description = ReadRequiredValue("Description: ");
        int points = ReadInt("Points earned for each event: ", 0, int.MaxValue);

        switch (choice)
        {
            case 1:
                _goals.Add(new SimpleGoal(shortName, description, points));
                break;
            case 2:
                _goals.Add(new EternalGoal(shortName, description, points));
                break;
            case 3:
                int target = ReadInt("How many times must you complete it? ", 1, int.MaxValue);
                int bonus = ReadInt("Bonus points when the goal is complete: ", 0, int.MaxValue);
                _goals.Add(new ChecklistGoal(shortName, description, points, target, bonus));
                break;
        }

        Console.WriteLine("Goal created.");
    }

    // Calls the selected goal's behavior, then awards its points and any completion bonus.
    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("Create or load a goal before recording an event.");
            return;
        }

        ListGoalDetails();
        int choice = ReadInt("Which goal did you accomplish? ", 1, _goals.Count);
        Goal selectedGoal = _goals[choice - 1];

        // Completed one-time goals cannot award points again.
        if (selectedGoal.IsComplete())
        {
            Console.WriteLine("That goal is already complete.");
            return;
        }

        string previousRank = GetRankTitle(_score);
        selectedGoal.RecordEvent();
        _score += selectedGoal.GetPoints();

        if (selectedGoal.IsComplete())
        {
            _score += selectedGoal.GetBonusPoints();
            if (selectedGoal.GetBonusPoints() > 0)
            {
                Console.WriteLine($"Goal complete! Bonus: {selectedGoal.GetBonusPoints()} points.");
            }
        }

        Console.WriteLine($"Event recorded. You earned {selectedGoal.GetPoints()} points.");
        Console.WriteLine($"Current score: {_score}");

        string currentRank = GetRankTitle(_score);
        if (currentRank != previousRank)
        {
            Console.WriteLine($"Rank up! You are now a {currentRank}.");
        }
    }

    // Writes the score and each goal's type-specific representation to a text file.
    public void SaveGoals()
    {
        string fileName = ReadFileName("File name to save to (goals.txt): ");
        var lines = new List<string> { $"Score|{_score}" };

        foreach (Goal goal in _goals)
        {
            lines.Add(goal.GetRepresentation());
        }

        try
        {
            File.WriteAllLines(fileName, lines);
            Console.WriteLine($"Saved {_goals.Count} goal(s) and your score to '{fileName}'.");
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            Console.WriteLine($"Could not save the goals: {ex.Message}");
        }
    }

    // Recreates goal objects from saved lines and restores the saved score and progress.
    public void LoadGoals()
    {
        string fileName = ReadFileName("File name to load (goals.txt): ");

        try
        {
            string[] lines = File.ReadAllLines(fileName);
            var loadedGoals = new List<Goal>();
            int loadedScore = 0;
            bool foundScore = false;

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                string[] parts = line.Split('|');
                if (parts[0] == "Score")
                {
                    if (parts.Length != 2 || !int.TryParse(parts[1], out loadedScore))
                    {
                        throw new FormatException("The saved score is invalid.");
                    }

                    foundScore = true;
                    continue;
                }

                if (parts.Length < 4)
                {
                    throw new FormatException($"Invalid goal data: {line}");
                }

                string shortName = Uri.UnescapeDataString(parts[1]);
                string description = Uri.UnescapeDataString(parts[2]);
                if (!int.TryParse(parts[3], out int points) || points < 0)
                {
                    throw new FormatException($"Invalid points value: {parts[3]}");
                }

                switch (parts[0])
                {
                    case "SimpleGoal":
                        if (parts.Length != 5 || !bool.TryParse(parts[4], out bool isComplete))
                        {
                            throw new FormatException($"Invalid simple goal data: {line}");
                        }

                        loadedGoals.Add(new SimpleGoal(shortName, description, points, isComplete));
                        break;

                    case "EternalGoal":
                        if (parts.Length != 4)
                        {
                            throw new FormatException($"Invalid eternal goal data: {line}");
                        }

                        loadedGoals.Add(new EternalGoal(shortName, description, points));
                        break;

                    case "ChecklistGoal":
                        if (parts.Length != 7 ||
                            !int.TryParse(parts[4], out int target) ||
                            !int.TryParse(parts[5], out int bonus) ||
                            !int.TryParse(parts[6], out int amountCompleted))
                        {
                            throw new FormatException($"Invalid checklist goal data: {line}");
                        }

                        loadedGoals.Add(new ChecklistGoal(
                            shortName, description, points, target, bonus, amountCompleted));
                        break;

                    default:
                        throw new FormatException($"Unknown goal type: {parts[0]}");
                }
            }

            if (!foundScore)
            {
                throw new FormatException("The save file does not contain a score.");
            }

            // Replace the current session only after the entire file has loaded successfully.
            _goals = loadedGoals;
            _score = loadedScore;
            Console.WriteLine($"Loaded {_goals.Count} goal(s). Current score: {_score}");
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"Could not find '{fileName}'. Check the file name and try again.");
        }
        catch (Exception ex) when (
            ex is IOException ||
            ex is UnauthorizedAccessException ||
            ex is FormatException ||
            ex is ArgumentOutOfRangeException)
        {
            Console.WriteLine($"Could not load the goals: {ex.Message}");
        }
    }

    // Ranks add a score-based reward layer and are recalculated from the saved score.
    private static string GetRankTitle(int score)
    {
        if (score >= 700)
        {
            return "Eternal Legend";
        }

        if (score >= 300)
        {
            return "Goal Champion";
        }

        if (score >= 100)
        {
            return "Quest Explorer";
        }

        return "Goal Seeker";
    }

    private static int GetNextRankScore(int score)
    {
        if (score < 100)
        {
            return 100;
        }

        if (score < 300)
        {
            return 300;
        }

        if (score < 700)
        {
            return 700;
        }

        return 0;
    }

    // Keeps asking until the user enters a whole number within the allowed range.
    private static int ReadInt(string prompt, int minimum, int maximum)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine()?.Trim() ?? string.Empty;

            if (int.TryParse(input, out int value) && value >= minimum && value <= maximum)
            {
                return value;
            }

            Console.WriteLine($"Enter a whole number from {minimum} to {maximum}.");
        }
    }

    // Reads a nonblank name or description from the user.
    private static string ReadRequiredValue(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Console.ReadLine()?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Console.WriteLine("This value cannot be blank.");
        }
    }

    private static string ReadNonEmptyText()
    {
        return ReadRequiredValue(string.Empty);
    }

    // Uses goals.txt when the user leaves the file name blank.
    private static string ReadFileName(string prompt)
    {
        Console.Write(prompt);
        string fileName = Console.ReadLine()?.Trim() ?? string.Empty;
        return string.IsNullOrWhiteSpace(fileName) ? "goals.txt" : fileName;
    }
}
