public class CheckListGoal: Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public CheckListGoal(string name, string description, int point,  int target, int bonus ,int amountCompleted = 0): base(name, description, point)
    {
        _target = target;
        _bonus = bonus;
        _amountCompleted = amountCompleted;
    }

    public int GetBonus()
    {
        return _bonus;
    }

    public int GetTaget()
    {
        return _target;
    }

    public override void RecordEvent()
    {
        if (_amountCompleted < _target)
        {
            _amountCompleted ++;
        }
    }
    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    public override string GetDetailsString()
    {
        return $"{_name} ({_description}) - Currently completed: {_amountCompleted}/{_target}";
    } 

    public override string GetstringRepresentation()
    {
        return $"Checklist Goal: {_name}; {_description};{_point}; {_amountCompleted}; {_target}; {_bonus}";
    }
}