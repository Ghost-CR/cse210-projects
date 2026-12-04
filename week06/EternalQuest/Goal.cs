using System.Diagnostics.Contracts;

public abstract class Goal
{
    string _shortName;
    string _description;
    int _points;

    public Goal(string shortName, string description, int points)
    {
        _shortName = shortName;
        _description = description;
        _points = points;
    }

    public string GetDescription()
    {
        return _description;
    }

    public string GetShortName()
    {
        return _shortName;
    }

    public int GetPoints()
    {
        return _points;
    }
    public virtual int GetBonusPoints()
    {
        return 0;
    }

    public abstract void RecordEvent();
    public abstract bool IsComplete();
    public virtual string GetDetailsString()
    {
        string status = IsComplete() ? "[X]" : "[ ]";

        return $"{status} {GetShortName()} ({GetDescription()}) -- " +
            $"{GetPoints()} points";
    }
    public abstract string GetRepresentation();
}