public class Swimming: Activity
{
    private int _labs;
    public Swimming(string name, string date, int lenght, int labs): base(name, date, lenght)
    {
        _labs = labs;
    }

    public override double GetDistance()
    {
        double d = _labs * 50 ;
        double distance = d / 10000;
        return distance * 0.62;
    }

    public override double GetSpeed()
    {
        double s = GetDistance() * _length ;
        return s * 60;
    }

    public override double GetPace()
    {
        return _length * GetDistance();
    }

    public override string GetSummary()
    {
        return $"{_date} {_activityName} {_length}min: Distance {GetDistance()} miles, Speed {GetSpeed()} mph, Pace {GetPace()} min per mile";
    }
}