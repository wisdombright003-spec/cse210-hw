public class SimpleGoal: Goal
{
    private bool _isComplete;

    public SimpleGoal(string name, string description, int point, bool isComplete = false): base(name, description, point)
    {
        _isComplete = isComplete;
    }

    public override void RecordEvent()
    {
        if (_isComplete == false)
        {
            _isComplete = true;
        }
    }
    public override bool IsComplete()
    {
        return _isComplete;
    }

    public void SetComplete(bool complete)
    {
        _isComplete = complete;
    }

    public override string GetstringRepresentation()
    {
        return $"Simple Goal: {_name}; {_description}; {_point} ; {_isComplete}";
    }
}