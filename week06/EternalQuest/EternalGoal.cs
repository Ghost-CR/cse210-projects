public class EternalGoal : Goal
{
    public EternalGoal(string shortName, string description, int points)
        : base(shortName, description, points)
    {
    }

    // Eternal goals can be recorded repeatedly, so they never become complete.
    public override void RecordEvent()
    {
    }

    public override bool IsComplete() => false;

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
