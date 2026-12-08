public class Receptions : Event
{
    public string _rSVP;

    public Receptions(string type, string title, string description, string date, string time, Address address, string rsvp)
    {
        SetEventType(type);
        SetEventTitle(title);
        SetEventDescription(description);
        SetDate(date);
        SetTime(time);
        SetAddress(address);
        SetRSVP(rsvp);
    }
    public string GetrSVP()
    {
        return _rSVP;
    }
    public void SetRSVP(string rsvp)
    {
        _rSVP = rsvp;
    }
    public string GetFullReception()
    {
        return $"{_eventTitle}: {_eventDescription}, {_date} at {_time} at {_address.GetAddress}.\nPlease RSVP at {_rSVP}.";
    }
}