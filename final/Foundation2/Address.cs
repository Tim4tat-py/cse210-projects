using System.Data;
using System.IO.Compression;

public class Address
{
    private string _street;
    private string _city;
    private string _stateProvidence;
    private string _country;

    public Address(string street, string city, string state, string country)
    {
        SetCity(city);
        SetStreet(street);
        SetStateProvidence(state);
        SetCoutnry(country);
    }
    public string GetStreet()
    {
        return _street;
    }
    public void SetStreet(string street)
    {
        _street = street;
    }

    public string GetCity()
    {
        return _city;
    }
    public void SetCity(string City)
    {
        _city = City;
    }

    public string GetStateProvidence()
    {
        return _stateProvidence;
    }
    public void SetStateProvidence(string state)
    {
        _stateProvidence = state;
    }

    public string GetCountry()
    {
        return _country;
    }
    public void SetCoutnry(string Country)
    {
        _country = Country;
    }

    public bool IsUSA()
    {
        if (_country == "USA")
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public string GetAddress()
    {
        return $"{_street}\n {_city} {_stateProvidence} {_country}";
    }
}