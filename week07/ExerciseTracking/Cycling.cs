public class Cycling: Activity
{
    private float _speed;
    public Cycling(string name, string date, int lenght, float speed): base(name, date, lenght)
    {
        _speed = speed;
    }

    public override double GetDistance()
    {
        double d = _speed * _length;
        return d * 60;
    }

    public override double GetSpeed()
    {
        return _speed;
    }

    public override double GetPace()
    {
        return 60 / _speed;
    }

    public override string GetSummary()
    {
        return $"{_date} {_activityName} {_length}min: Distance {GetDistance()} miles, Speed {GetSpeed()} mph, Pace {GetPace():F2} min per mile";
    }
}