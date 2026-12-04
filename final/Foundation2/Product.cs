public class Product
{
    private string _productName;
    private string _productID;
    private double _pricePerUnit;
    private int _quantity;

    public Product(string name, string ID, double ppu, int quantity)
    {
        SetName(name);
        SetProductID(ID);
        SetPricePerUnit(ppu);
        SetQuantity(quantity);
    }
    public string GetName()
    {
        return _productName;
    }
    public void SetName(string name)
    {
        _productName = name;
    }

    public string GetProductID()
    {
        return _productID;
    }
    public void SetProductID(string productID)
    {
        _productID = productID;
    }
    public double GetPricePerUnit()
    {
        return _pricePerUnit;
    }
    public void SetPricePerUnit(double ppu)
    {
        _pricePerUnit = ppu;
    }
    public int GetQuantity()
    {
        return _quantity;
    }
    public void SetQuantity(int quantity)
    {
        _quantity = quantity;
    }

    public double GetTotalSigle()
    {
        return _pricePerUnit * _quantity;
    }

}