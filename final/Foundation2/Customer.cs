using System.Security;

public class Customer
{
    private string _customerName;
    private Address _address;

    public Customer(string customerName, Address address)
    {
        _customerName = customerName;
        _address = address;
    }

    public void SetCustomerName(string name)
    {
        _customerName = name;
    }
    public string GetCustomerName()
    {
        return _customerName;
    }
    public void SetAddress(Address address)
    {
        _address = address;
    }
    public string GetAddress()
    {
        return _address.GetAddress();
    }
    public bool IsUSA()
    {
        if (_address.IsUSA() == true)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}