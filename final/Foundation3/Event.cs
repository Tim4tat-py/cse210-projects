using System.IO.Compression;

public class Event
{
    protected string _eventType;
    protected string _eventTitle;
    protected string _eventDescription;
    protected string _date;
    protected string _time;
    protected Address _address;

    public string GetEventType()
    {
        return _eventType;
    }
    public string GetEventTitle()
    {
        return _eventTitle;
    }
    public string GetEventDescription()
    {
        return _eventDescription;
    }
    public string GetDate()
    {
        return _date;
    }
    public string GetTime()
    {
        return _time;
    }
    public Address GetAddress()
    {
        return _address;
    }

    public void SetEventType(string eventType)
    {
        _eventType = eventType;
    }
    public void SetEventTitle(string eventTitle)
    {
        _eventTitle = eventTitle;
    }
    public void SetEventDescription(string eventDescription)
    {
        _eventDescription = eventDescription;
    }
    public void SetDate(string date)
    {
        _date = date;
    }
    public void SetTime(string time)
    {
        _time = time;
    }
    public void SetAddress(Address address)
    {
        _address = address;
    }

    public string GetStandardDetails()
    {
        return $"{_eventTitle}: {_eventDescription}, {_date} at {_time} at {_address.GetAddress()}.";
    }
    public string GetShort()
    {
        return $"{_eventType}: {_eventTitle}, {_date}";
    }
}