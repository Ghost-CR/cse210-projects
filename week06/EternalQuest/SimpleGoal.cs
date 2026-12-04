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

    public override void RecordEvent()
    {
        _isComplete = true;
    }

    public override bool IsComplete() => _isComplete;

    public override string GetRepresentation()
    {
        return $"SimpleGoal|{EncodeField(GetShortName())}|{EncodeField(GetDescription())}|" +
            $"{GetPoints()}|{_isComplete}";
    }
}
