public class Swimming : Exercise
{
    private double _lapNumber;
    public Swimming(double lapNumber, string date, int activityLength) : base(date, activityLength)
    {
        SetLapNumber(lapNumber);
        _exersiceType = "Swimming";
    }
    public void SetLapNumber(double lapNumber)
    {
        _lapNumber = lapNumber;
    }
    public double GetLapNumber()
    {
        return _lapNumber;
    }
    public override double GetDistance()
    {
        return _lapNumber * 50 / 1000 * 0.62;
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