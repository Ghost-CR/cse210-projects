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

    public override void RecordEvent()
    {
        if (!IsComplete())
        {
            _amountCompleted++;
        }
    }

    public override bool IsComplete() => _amountCompleted >= _target;

    public override int GetBonusPoints() => _bonus;

    public override string GetDetailsString()
    {
        return $"{base.GetDetailsString()} -- Completed {_amountCompleted}/{_target} times " +
            $"(bonus: {_bonus} points)";
    }

    public override string GetRepresentation()
    {
        return $"ChecklistGoal|{EncodeField(GetShortName())}|{EncodeField(GetDescription())}|" +
            $"{GetPoints()}|{_target}|{_bonus}|{_amountCompleted}";
    }
}
