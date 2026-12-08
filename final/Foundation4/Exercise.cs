public abstract class Exercise
{
    protected string _date;
    protected double _activityLength;
protected string _exersiceType;

    public Exercise(string date, double activityLength)
    {
        SetDate(date);
        SetActivityLength(activityLength);
    }

    public string GetDate()
    {
        return _date;
    }
    public double GetActivityLength()
    {
        return _activityLength;
    }
    public void SetDate(string date)
    {
        _date = date;
    }
    public void SetActivityLength(double activityLength)
    {
        _activityLength = activityLength;
    }

    public string GetSummary()
    {
        return $"{_date} {_exersiceType} ({_activityLength} min): Distance {Math.Round(GetDistance(), 2)} miles, Speed {Math.Round(GetSpeed(), 2)} mph, Pace: {Math.Round(GetPace(), 2)} min per mile";
    }

    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();






}