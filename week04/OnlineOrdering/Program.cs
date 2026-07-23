using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("123 N Main St", "Mesa", "AZ", "USA");
        Address address2 = new Address("118 Boulevard Saint-Germain", "75006", "Paris", "France");

        Customer customer1 = new Customer("Julie Jones", address1);
        Customer customer2 = new Customer("Camille Espresso", address2);

        Product product1 = new Product("Milk", "M100", 4.25, 2);
        Product product2 = new Product("Hair Brush", "HB115", 15.50, 1);
        Product product3 = new Product("Drill", "D120", 100.99, 1);
        Product product4 = new Product("Baguette", "B130", 2.50, 5);
        Product product5 = new Product("Croissant", "C300", .50, 100);

        Order order1 = new Order(customer1);
        Order order2 = new Order(customer2);

        order1.AddProduct(product1);
        order1.AddProduct(product2);
        order1.AddProduct(product3);

        order2.AddProduct(product1);
        order2.AddProduct(product2);
        order2.AddProduct(product4);
        order2.AddProduct(product5);

        Console.WriteLine("----------Order 1----------");
        Console.WriteLine("-----Shipping Label-----");
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine("-----Packing Label-----");
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine("------Total-----");
        Console.WriteLine($"${order1.CalculateTotalCost()}");
        Console.WriteLine("---------------------------");

        Console.WriteLine("----------Order 2----------");
        Console.WriteLine("-----Shipping Label-----");
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine("-----Packing Label-----");
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine("------Total-----");
        Console.WriteLine($"${order2.CalculateTotalCost()}");
        Console.WriteLine("---------------------------");
        
    }
}