using System;
using System.Collections;

class Order
{
    private List<Product> _products;
    private Customer _customer;

    public Order(Customer customer)
    {
        _customer = customer;
        _products = new List<Product>();
    }

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public double CalculateTotalCost()
    {
        double total = 0;
        int shipping;

        foreach (Product product in _products)
        {
            total += product.GetTotalCost();
        }
        if (_customer.LivesInUSA())
        {
            shipping = 5;
        }
        else
        {
            shipping = 35;
        }
        return Math.Round(total + shipping, 2);
    }

    public string GetPackingLabel()
    {
        string packingLabel = "";
        foreach(Product product in _products)
        {
            packingLabel += $"Product: {product.GetName()}\n";
            packingLabel += $"ProductID: {product.GetProductId()}\n\n";
        }
        return packingLabel;
    }

    public string GetShippingLabel()
    {
        return $"{_customer.GetCustomerName()}\n{_customer.GetCustomerAddress().GetFullAddress()}";

    }

}