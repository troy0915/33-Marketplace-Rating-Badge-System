using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Seller
{
    public string Name { get; }
    public List<double> Ratings { get; }
    public List<int> Sales { get; } 
    public List<int> Cancellations { get; }

    public double AverageRating => Ratings.Any() ? Ratings.Average() : 0;
    public int TotalSales => Sales.Sum();
    public int TotalCancellations => Cancellations.Sum();
    public double CancellationRate => TotalSales > 0 ? (double)TotalCancellations / TotalSales : 0;

    public string SalesTier
    {
        get
        {
            if (TotalSales >= 1000) return "Platinum";
            if (TotalSales >= 500) return "Gold";
            if (TotalSales >= 100) return "Silver";
            return "Bronze";
        }
    }

    public string Badge
    {
        get
        {
            switch (SalesTier)
            {
                case "Platinum":
                    if (AverageRating >= 4.8 && CancellationRate < 0.02) return "Top Seller";
                    else if (AverageRating >= 4.5) return "Elite Seller";
                    return "Platinum Seller";
                case "Gold":
                    if (AverageRating >= 4.5 && CancellationRate < 0.03) return "Star Seller";
                    return "Gold Seller";
                case "Silver":
                    if (AverageRating >= 4.3) return "Trusted Seller";
                    return "Silver Seller";
                default:
                    return "New Seller";
            }
        }
    }

    public Seller(string name, List<double> ratings, List<int> sales, List<int> cancellations)
    {
        Name = name;
        Ratings = ratings;
        Sales = sales;
        Cancellations = cancellations;

        if (Sales.Count != Cancellations.Count)
            throw new ArgumentException("Sales and Cancellations lists must have same length");
    }

    public override string ToString()
    {
        return $"{Name,-10} Rating: {AverageRating:F2} Sales: {TotalSales,4} CancRate: {CancellationRate:P1} Tier: {SalesTier,-8} Badge: {Badge}";
    }
}
namespace _33__Marketplace_Rating___Badge_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var sellers = new List<Seller>
        {
            new Seller("Alice", new List<double>{5,4.9,4.8,4.7}, new List<int>{300, 400, 350}, new List<int>{2, 1, 3}),
            new Seller("Bob", new List<double>{4.4,4.6,4.5}, new List<int>{100, 120, 90}, new List<int>{5, 3, 2}),
            new Seller("Charlie", new List<double>{4.2,4.0,4.1}, new List<int>{50, 40, 60}, new List<int>{1, 1, 0}),
            new Seller("Diana", new List<double>{4.85,4.9,5}, new List<int>{600, 700, 650}, new List<int>{5, 3, 4})
        };

            var leaderboard = sellers
                .OrderByDescending(s => s.AverageRating)
                .ThenByDescending(s => s.TotalSales)
                .ToList();

            Console.WriteLine("Leaderboard:");
            foreach (var seller in leaderboard)
            {
                Console.WriteLine(seller);
            }
        }
    }
}
