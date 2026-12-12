
using System;
using System.Collections.Generic;
using System.Linq;

public class Order
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; }
    public string Category { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsDelivered { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        List<Order> orders = new List<Order>
        {
            new Order { OrderId = 101, CustomerName = "Renuka", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },
            new Order { OrderId = 102, CustomerName = "Prajith Kumar", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
            new Order { OrderId = 103, CustomerName = "Varshini", Category = "Fashion", TotalAmount = 150.00m, IsDelivered = false },
            new Order { OrderId = 104, CustomerName = "Poovizhi", Category = "Beauty", TotalAmount = 350.00m, IsDelivered = true },
            new Order { OrderId = 105, CustomerName = "Reshma", Category = "Groceries", TotalAmount = 800.00m, IsDelivered = false },
            new Order { OrderId = 106, CustomerName = "Praveen", Category = "Home Appliances", TotalAmount = 90.00m, IsDelivered = true }
        };

        int totalOrders = orders.Count();

        var customerNames = orders.Select(o => o.CustomerName);

        var highValueOrders = orders.Where(o => o.TotalAmount > 500);

        decimal lowestOrder = orders.Min(o => o.TotalAmount);

        var sortedOrders = orders.OrderByDescending(o => o.TotalAmount);

        int deliveredCount = orders.Count(o => o.IsDelivered);

        var categorySales = orders
            .GroupBy(o => o.Category)
            .Select(g => new
            {
                Category = g.Key,
                TotalSales = g.Sum(o => o.TotalAmount)
            });

        decimal highestOrder = orders.Max(o => o.TotalAmount);

        var deliveredOrders = orders.Where(o => o.IsDelivered);

        var topThreeOrders = orders
            .OrderByDescending(o => o.TotalAmount)
            .Take(3);

        decimal averageOrderAmount = orders.Average(o => o.TotalAmount);

        decimal totalRevenue = orders.Sum(o => o.TotalAmount);

        Console.WriteLine("===== E-COMMERCE SALES ANALYTICS =====");

        Console.WriteLine("\nTotal Orders: " + totalOrders);
        Console.WriteLine("Total Revenue: " + totalRevenue);
        Console.WriteLine("Average Order Amount: " + averageOrderAmount);
        Console.WriteLine("Highest Order: " + highestOrder);
        Console.WriteLine("Lowest Order: " + lowestOrder);
        Console.WriteLine("Delivered Orders: " + deliveredCount);

        Console.WriteLine("\nCustomer Names:");
        Console.WriteLine(string.Join(", ", customerNames));

        Console.WriteLine("\nHigh Value Orders:");
        Console.WriteLine(string.Join(", ", highValueOrders.Select(o => o.CustomerName)));

        Console.WriteLine("\nDelivered Customers:");
        Console.WriteLine(string.Join(", ", deliveredOrders.Select(o => o.CustomerName)));

        Console.WriteLine("\nOrders Sorted by Amount:");
        Console.WriteLine(string.Join(Environment.NewLine,
            sortedOrders.Select(o => o.CustomerName + " - " + o.TotalAmount)));

        Console.WriteLine("\nCategory-wise Sales:");
        Console.WriteLine(string.Join(Environment.NewLine,
            categorySales.Select(g => g.Category + " - " + g.TotalSales)));

        Console.WriteLine("\nTop Three Orders:");
        Console.WriteLine(string.Join(Environment.NewLine,
            topThreeOrders.Select(o => o.CustomerName + " - " + o.TotalAmount)));
    }
}
