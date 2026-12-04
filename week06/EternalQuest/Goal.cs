// Base class for shared goal data and behavior. Derived classes define their own progress rules.
public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;

    protected Goal(string shortName, string description, int points)
    {
        _shortName = shortName;
        _description = description;
        _points = points;
    }

    public string GetDescription() => _description;

    public string GetShortName() => _shortName;

    public int GetPoints() => _points;

    // Most goals have no completion bonus; ChecklistGoal overrides this method.
    public virtual int GetBonusPoints() => 0;

    // Each derived goal handles an event according to its own rules.
    public abstract void RecordEvent();

    // The manager uses this result to display status and decide whether the goal can be recorded again.
    public abstract bool IsComplete();

    // Derived goals can add their own progress details to this shared format.
    public virtual string GetDetailsString()
    {
        string status = IsComplete() ? "[X]" : "[ ]";
        return $"{status} {_shortName} ({_description}) -- {_points} points";
    }

    // Goal fields are escaped so names and descriptions can safely contain '|'.
    protected static string EncodeField(string value) =>
        Uri.EscapeDataString(value ?? string.Empty);

    // Each derived goal serializes its specific fields so the manager can save and restore it.
    public abstract string GetRepresentation();
}
