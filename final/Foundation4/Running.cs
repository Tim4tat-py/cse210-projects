public class Running : Exercise
{
    private double _distance;

    public Running(double distance, string date, int activityLength) : base(date, activityLength)
    {
        SetDistance(distance);
        _exersiceType = "Running";
    }

    public void SetDistance(double distance)
    {
        _distance = distance;
    }

    public override double GetDistance()
    {
        return _distance;
    }
    public override double GetPace()
    {
        return _activityLength / GetDistance();
    }
    public override double GetSpeed()
    {
        return 60 / GetPace();
    }


}