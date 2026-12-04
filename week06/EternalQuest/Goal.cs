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

    public virtual int GetBonusPoints() => 0;

    public abstract void RecordEvent();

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

    public abstract string GetRepresentation();
}
