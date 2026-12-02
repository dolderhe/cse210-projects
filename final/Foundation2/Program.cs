using System;

class Program
{
    static void Main(string[] args)
    {
        Address JohnsAddress = new Address("1307 S 49th W", "Rexburg", "Idaho", "USA");
        Customer John = new Customer("John Henry", JohnsAddress);
        Order JohnsOrder = new Order(John);
        Product banana = new Product("Banana", "34590B", .15, 6);
        Product orange = new Product("Orange", "34580O", .65, 3);
        Product computer = new Product("Laptop", "45098L", 123, 1);
        JohnsOrder.AddProductToOrder(banana);
        JohnsOrder.AddProductToOrder(orange);
        JohnsOrder.AddProductToOrder(computer);

        JohnsOrder.MakePackingLabel();
        JohnsOrder.MakeShippingLabel();

        Console.WriteLine();

        Address HermansAddress = new Address("80 E 340 S", "Vancouver City", "Vancouver", "Canada");
        Customer Herman = new Customer("Herman Dolder", HermansAddress);
        Order HermansOrder = new Order(Herman);
        Product bookshelf = new Product("Bookshelf", "93480B", 50.99, 2);
        
        HermansOrder.AddProductToOrder(computer);
        HermansOrder.AddProductToOrder(bookshelf);

        HermansOrder.MakePackingLabel();
        HermansOrder.MakeShippingLabel();
        


    }
}