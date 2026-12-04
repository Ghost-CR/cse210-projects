// A one-time goal that becomes complete after its event is recorded.
public class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(
        string shortName,
        string description,
        int points,
        bool isComplete = false
    ) : base(shortName, description, points)
    {
        _isComplete = isComplete;
    }

    // Marks this goal complete; GoalManager awards its points for this event.
    public override void RecordEvent()
    {
        _isComplete = true;
    }

    // Reports completion so the manager can prevent duplicate rewards.
    public override bool IsComplete() => _isComplete;

    // Saves the goal's description, points, and completion state on one line.
    public override string GetRepresentation()
    {
        return $"SimpleGoal|{EncodeField(GetShortName())}|{EncodeField(GetDescription())}|" +
            $"{GetPoints()}|{_isComplete}";
    }
}
