public class Lecture : Event
{
    private string _speaker;
    private int _capacity;

    public Lecture(string type, string title, string description, string date, string time, Address address, string speaker, int capacity)
    {
        SetEventType(type);
        SetEventTitle(title);
        SetEventDescription(description);
        SetDate(date);
        SetTime(time);
        SetAddress(address);
        SetSpeaker(speaker);
        SetCapacity(capacity);
    }
    public string GetSpeaker()
    {
        return _speaker;
    }
    public int GetCapacity()
    {
        return _capacity;
    }
    public void SetSpeaker(string speaker)
    {
        _speaker = speaker;
    }
    public void SetCapacity(int capacity)
    {
        _capacity = capacity;
    }

    public string GetFullLecture()
    {
        return $"{_eventTitle}: {_eventDescription}, {_date} at {_time} at {_address.GetAddress()}.\n{_speaker} will speak. Capacity: {_capacity}";
    }






}