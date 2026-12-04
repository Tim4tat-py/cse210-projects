using System;

class Program
{
    static void Main(string[] args)
    {
        Product apple = new Product("Apple", "1101", 0.30, 5);
        Product banana = new Product("Banana", "1004", 0.25, 3);
        Product soda = new Product("Soda", "2013", 1.00, 1);
        Product chips = new Product("Chips", "2004", 2.50, 2); 

        List<Product> O1 = [apple, banana];
        List<Product> O2 = [soda, chips];
        
        
        Address adderss1 = new Address("101 S 200 N", "Rexburg", "Idaho", "USA");
        Customer customer1 = new Customer("Jack", adderss1);

        Address address2 = new Address("154 W 19 S", "Perth", "Western Australia", "Australia");
        Customer customer2 = new Customer("Rick", address2);

        Order order1 = new Order(O1, customer1);
        Order order2 = new Order(O2, customer2);

        Console.Clear();
        Console.WriteLine("Packing Label:");
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine("Shipping Label:");
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine("Total Price pluse Shipping:");
        Console.WriteLine($"${order1.GetTotalFinal()}");
        Console.WriteLine();
        Console.WriteLine("Packing Label:");
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine("Shipping Label:");
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine("Total Price pluse Shipping:");
        Console.WriteLine($"${order2.GetTotalFinal()}");
    }
}