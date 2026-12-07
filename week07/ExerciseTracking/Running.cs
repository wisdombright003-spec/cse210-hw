using System.Runtime.CompilerServices;

public class Running: Activity
{
    private float _distance;
    public Running(string name, string date, int lenght, float distance): base(name, date, lenght)
    {
        _distance = distance;
    }

    public override double GetDistance()
    {
        return _distance;
    }

    public override double GetSpeed()
    {
        double s = _distance * _length ;
        return s * 60;
    }

    public override double GetPace()
    {
        return _length * _distance;
    }

    public override string GetSummary()
    {
        return $"{_date} {_activityName} {_length}min: Distance {_distance} miles, Speed {GetSpeed()} mph, Pace {GetPace()} min per mile";
    }
}