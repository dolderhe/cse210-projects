class Order
{
    private List<Product> products = [];
    private Customer _customer;
    private double _totalCost;

    public Order(Customer customer)
    {
        _customer = customer;
    }

    public void AddProductToOrder(Product product)
    {
        products.Add(product);
    }

    private double CalculateTotalCost()
    {
        foreach(Product product in products)
        {
            _totalCost += product.CalculateProductCost();        
        }

        _totalCost += CalculateShipping();

        return _totalCost;
    }

    private int CalculateShipping()
    {
        if (_customer.LivesInUSA())
        {
            return 5;
        }
        else
        {
            return 35;        
        }
    }

    public void MakeShippingLabel()
    {
        Console.WriteLine("--Shipping To--");
        Console.WriteLine($"{_customer.GetCustomerName()}");
        Console.WriteLine($"{_customer.GetAddress()}");
        
    }

    public void MakePackingLabel()
    {
        Console.WriteLine("--Package Contains--\n");
        foreach(Product product in products)
        {
            Console.WriteLine($"  --{product.GetProductName()} {product.GetProductID()}--  ");
        }
        Console.WriteLine($"\n--Total Cost: {CalculateTotalCost()}--  \n");
    }


}