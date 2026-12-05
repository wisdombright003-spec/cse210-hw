using System.Diagnostics;
using System.Drawing;

public abstract class Goal
{
    protected string _name;
    protected string _description;
    protected int _point;

    public Goal(string name, string description, int point)
    {
        _name = name;
        _description = description;
        _point = point;
    }

    public string GetName()
    {
        return _name;
    }

    public int GetPoint()
    {
        return _point;
    }

    public abstract void RecordEvent();

    public abstract bool IsComplete();

    public virtual string GetDetailsString()
    {
        return $"{_name} ({_description})";
    }

    public abstract string GetstringRepresentation();
    

}