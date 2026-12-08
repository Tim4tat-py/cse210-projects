public class Biking : Exercise
{
    private double _speed;

    public Biking(double speed, string date, int activityLength) : base(date, activityLength)
    {
        SetSpeed(speed);
        _exersiceType = "Biking";
    }
    public void SetSpeed(double speed)
    {
        _speed = speed;
    }
    public override double GetDistance()
    {
        return _activityLength / 60 * GetSpeed();
    }
    public override double GetPace()
    {
        return 60 / GetSpeed();
    }
    public override double GetSpeed()
    {
        return _speed;
    }

}