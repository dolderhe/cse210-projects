class Product
{
    private string _productName;
    private string _productID;
    private double _unitPrice;
    private int _quantity;

    public Product(string productName, string productID, double unitPrice, int quantity)
    {
        _productName = productName;
        _productID = productID;
        _unitPrice = unitPrice;
        _quantity = quantity;
    }

    public double CalculateProductCost()
    {
        return _unitPrice * _quantity;
    }

    public string GetProductName()
    {
        return _productName;
    }

    public string GetProductID()
    {
        return _productID;
    }

}