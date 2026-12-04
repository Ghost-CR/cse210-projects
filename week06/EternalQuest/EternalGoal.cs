// A repeatable goal that earns points on every event and never becomes complete.
public class EternalGoal : Goal
{
    public EternalGoal(string shortName, string description, int points)
        : base(shortName, description, points)
    {
    }

    // No completion state changes; GoalManager still awards points each time this event is selected.
    public override void RecordEvent()
    {
    }

    // Returning false keeps this goal available for future events.
    public override bool IsComplete() => false;

    // Saves the data needed to rebuild this eternal goal when loading.
    public override string GetRepresentation()
    {
        return $"EternalGoal|{EncodeField(GetShortName())}|{EncodeField(GetDescription())}|" +
            $"{GetPoints()}";
    }

    public override string GetDetailsString()
    {
        return $"{base.GetDetailsString()} (repeatable)";
    }
}
