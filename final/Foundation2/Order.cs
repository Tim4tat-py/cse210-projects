using System.Globalization;
using System.Numerics;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;

public class Order
{
    private List<Product> _products;
    private Customer _customer;

    public Order(List<Product> p, Customer c)
    {
        SetProducts(p);
        SetCustomer(c);
    }

    public void SetProducts(List<Product> product)
    {
        _products = product;
    }
    public void SetCustomer(Customer person)
    {
        _customer = person;
    }

    public double GetTotalFinal()
    {
        double total = 0;
        foreach (Product product in _products)
        {
            double number = product.GetTotalSigle();
            total = total + number;
        }

        if (_customer.IsUSA() == true)
        {
            total = total + 5;
        }
        else
        {
            total = total + 35;
        }
        return total;
    }

    public string GetPackingLabel()
    {
        string pLabel = "";
        foreach (Product product in _products)
        {
            string pName = product.GetName();
            string pID = product.GetProductID();

            pLabel = pLabel += $"{pName}: {pID}\n";
        }
        return pLabel;
    }

    public string GetShippingLabel()
    {
        string sAddress = _customer.GetAddress();
        string sName = _customer.GetCustomerName();
        string sLabel = $"{sName}\n {sAddress}";
        return sLabel;
    }
}