public class Gatherings : Event
{
    private string _weather;
    
    public Gatherings(string type, string title, string description, string date, string time, Address address, string weather)
    {
        SetEventType(type);
        SetEventTitle(title);
        SetEventDescription(description);
        SetDate(date);
        SetTime(time);
        SetAddress(address);
        SetWeather(weather);
    }

    public string GetWeather()
    {
        return _weather;
    }
    public void SetWeather(string weather)
    {
        _weather = weather;
    }
    public string GetFullGethering()
    {
        return $"{_eventTitle}: {_eventDescription}, {_date} at {_time} at {_address.GetAddress()}.\nThe weather will be {_weather}, so please dress appropriately ";
    }


}