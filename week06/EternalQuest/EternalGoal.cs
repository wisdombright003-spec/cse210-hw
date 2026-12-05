public class EternalGoal: Goal
{
    public EternalGoal(string name, string description, int point): base(name, description, point)
    {

    }

    public override void RecordEvent()
    {
    
    }
    public override bool IsComplete()
    {
        return false;
    }

    public override string GetstringRepresentation()
    {
        return $"Eternal Goal: {_name}; {_description}; {_point}";
    }
}
