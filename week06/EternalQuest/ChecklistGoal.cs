// A goal that counts events, awards points each time, and grants a bonus at its target.
public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(
        string shortName,
        string description,
        int points,
        int target,
        int bonus,
        int amountCompleted = 0
    ) : base(shortName, description, points)
    {
        // Validate saved or newly entered values before storing the checklist progress.
        if (target <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(target), "The target must be greater than zero.");
        }

        if (amountCompleted < 0 || amountCompleted > target)
        {
            throw new ArgumentOutOfRangeException(nameof(amountCompleted));
        }

        _amountCompleted = amountCompleted;
        _target = target;
        _bonus = bonus;
    }

    // Adds one completion until the target is reached.
    public override void RecordEvent()
    {
        if (!IsComplete())
        {
            _amountCompleted++;
        }
    }

    // The manager checks this after recording an event to award the one-time bonus.
    public override bool IsComplete() => _amountCompleted >= _target;

    // Supplies the completion bonus to GoalManager when the target is met.
    public override int GetBonusPoints() => _bonus;

    public override string GetDetailsString()
    {
        return $"{base.GetDetailsString()} -- Completed {_amountCompleted}/{_target} times " +
            $"(bonus: {_bonus} points)";
    }

    // Persists the target, bonus, and current count along with the shared goal data.
    public override string GetRepresentation()
    {
        return $"ChecklistGoal|{EncodeField(GetShortName())}|{EncodeField(GetDescription())}|" +
            $"{GetPoints()}|{_target}|{_bonus}|{_amountCompleted}";
    }
}
