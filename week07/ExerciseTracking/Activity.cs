public abstract class Activity
{
    protected string _activityName;
    protected string _date;
    protected int _length;

    public Activity(string activityName, string date, int lenght)
    {
        _date = date;
        _length = lenght;
        _activityName = activityName;
    } 

    public abstract double GetDistance();
    public abstract double GetSpeed();

    public abstract double GetPace();

    public abstract string GetSummary();
    


}