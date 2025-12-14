using System;
using BikeStore.Data;
using BikeStore.Models;
using Microsoft.EntityFrameworkCore;

ApplicationDbContext db = new();

do
{

    Console.WriteLine("\n1-List all customers' first and last names along with their email addresses.");
    Console.WriteLine("2- Retrieve all orders processed by a specific staff member (e.g., staff_id = 3).");
    Console.WriteLine("3- Get all products that belong to a category named \"Mountain Bikes\".");
    Console.WriteLine("4-Count the total number of orders per store.");
    Console.WriteLine("5- List all orders that have not been shipped yet (shipped_date is null).");
    Console.WriteLine("6- Display each customer’s full name and the number of orders they have placed.");
    Console.WriteLine("7- List all products that have never been ordered (not found in order_items).");
    Console.WriteLine("8- Display products that have a quantity of less than 5 in any store stock.");
    Console.WriteLine("9- Retrieve the first product from the products table.");
    Console.WriteLine("10- Retrieve all products from the products table with a certain model year.");
    Console.WriteLine("11- Display each product with the number of times it was ordered.");
    Console.WriteLine("12- Count the number of products in a specific category.");
    Console.WriteLine("13- Calculate the average list price of products.");
    Console.WriteLine("14- Retrieve a specific product from the products table by ID.");
    Console.WriteLine("15- List all products that were ordered with a quantity greater than 3 in any order.");
    Console.WriteLine("16- Display each staff member’s name and how many orders they processed.");
    Console.WriteLine("17- List active staff members only (active = true) along with their phone numbers.");
    Console.WriteLine("18- List all products with their brand name and category name.");
    Console.WriteLine("19- Retrieve orders that are completed.");
    Console.WriteLine("20- List each product with the total quantity sold (sum of quantity from order_items).");

    Console.WriteLine("Enter Your Selection: ");
    string selection = Console.ReadLine();

    switch (selection)
    {
        case "1":
            {
                var result = db.Customers
    .Select(c => new
    {
        c.FirstName,
        c.LastName,
        c.Email
    });
               foreach (var item in result)
                {
                    Console.WriteLine($"{item.FirstName} {item.LastName} - {item.Email}");
                }

            }
            break;
        case "2":
            {
                var result = db.Orders
    .Where(o => o.StaffId == 3);

                foreach (var item in result)
                {
                    Console.WriteLine(
                        $"OrderId: {item.OrderId}, Date: {item.OrderDate}, Total: {item.RequiredDate}"
                    );
                }
            }
            break;
        case "3":
            {
                var result = db.Products.Include(p => p.Category);
                foreach (var item in result)
                {
                    Console.WriteLine($"{item.ProductName} - {item.ListPrice} - {item.Category.CategoryName}");
                }

            }
            break;
        case "4":

            {
                var result = db.Orders
    .GroupBy(o => o.StoreId)
    .Select(g => new
    {
        StoreId = g.Key,
        TotalOrders = g.Count()
    });
                foreach (var item in result)
                {
                    Console.WriteLine($"StoreId: {item.StoreId}, Orders Count: {item.TotalOrders}");
                }

            }

            break;
        case "5":

            {
                var result = db.Orders
           .Where(o => o.ShippedDate == null);
                foreach (var order in result)
                {
                    Console.WriteLine($"OrderId: {order.OrderId}, OrderDate: {order.OrderDate}");
                }
            }

            break;
        case "6":

            {
                var result = db.Customers.Include(c => c.Orders)
                    .Select(c => new
                    {
                        FullName = c.FirstName + " " + c.LastName,
                        OrdersCount = c.Orders.Count()
                    });
                foreach (var item in result)
                {
                    Console.WriteLine($"{item.FullName} - Orders Count: {item.OrdersCount}");
                }
            }

            break;
        case "7":
            {
                var result = db.Products
    .Where(p => !db.OrderItems.Any(oi => oi.ProductId == p.ProductId))
    .Select(p => new
    {
        p.ProductId,
        p.ProductName,
        p.ListPrice
    });
                foreach (var item in result)
                {
                    Console.WriteLine($"{item.ProductId} - {item.ProductName} - {item.ListPrice}");
                }

            }
            break;
        case "8":
            {
                var result = db.Products
                           .Where(p => db.Stocks.Any(s => s.ProductId == p.ProductId && s.Quantity < 5));
                foreach (var item in result)
                {
                    Console.WriteLine($"{item.ProductId} - {item.ProductName}");
                }
            }
            break;
        case "9":
            {
                var firstProduct = db.Products.First();
                Console.WriteLine($"First Product: {firstProduct.ProductId} - {firstProduct.ProductName} - {firstProduct.ListPrice}");
            }
            break;
        case "10":
            {
                int modelYear = Convert.ToInt32(Console.ReadLine());
                var result = db.Products
                     .Where(p => p.ModelYear == modelYear);
                foreach (var item in result)
                {
                    Console.WriteLine($"{item.ProductId} - {item.ProductName} ({item.ModelYear})");
                }
            }
            break;
        case "11":
            {
                string productName = Console.ReadLine();
                var result = db.Products.Include(p => p.OrderItems)
               .Select(p => new
               {
                   productName = p.ProductName,
                   OrderCount = p.OrderItems.Count()
               });

                foreach (var item in result)
                {
                    Console.WriteLine($"{item.productName} - Ordered: {item.OrderCount} times");
                }
            }
            break;
        case "12":
            {
                string categoryName = Console.ReadLine();
                int count = db.Products
          .Join(db.Categories, p => p.CategoryId, c => c.CategoryId, (p, c) => new { p, c })
          .Count(x => x.c.CategoryName == categoryName);

            }
            break;
        case "13":
            {
                var averagePrice = db.Products.Average(p => p.ListPrice);
                Console.WriteLine($"Average List Price: {averagePrice:C}");
            }
            break;
            case "14":
            {
                int productId = Convert.ToInt32(Console.ReadLine());
                var product = db.Products.Find(productId);
                    Console.WriteLine($"Product Found: {product.ProductId} - {product.ProductName} - {product.ListPrice}");
            }
            break;
            case "15":
            {

                var result = db.Products
                    .Where(p => db.OrderItems.Any(oi => oi.ProductId == p.ProductId && oi.Quantity > 3));
                foreach (var product in result)
                {
                    Console.WriteLine($"{product.ProductId} - {product.ProductName}");
                }
            }
            break;
            case "16":
            {
                                var result = db.Staffs.Include(s => s.Orders)
                    .Select(s => new
                    {
                        FullName = s.FirstName + " " + s.LastName,
                        OrdersCount = s.Orders.Count()
                    });
                foreach (var item in result)
                {
                    Console.WriteLine($"{item.FullName} - Orders Processed: {item.OrdersCount}");
                }
            }
            break;
        case "17":
            {
                var result = db.Staffs
                    .Where(s => s.Active == 1) 
                    .Select(s => new
                    {
                        FullName = s.FirstName + " " + s.LastName, 
                        s.Phone 
                    });
                foreach (var item in result)
                {
                    Console.WriteLine($"{item.FullName} - Phone: {item.Phone}");
                }

            }
            break;
            case "18":
            {
                var products = db.Products
              .Include(p => p.Brand)
              .Include(p => p.Category);

                foreach (var item in products)
                {
                    Console.WriteLine($"{item.ProductName} - Brand: {item.Brand.BrandName}, Category: {item.Category.CategoryName}");
                }
            }
            break;
            case "19":
            {
                var completedOrders = db.Orders
           .Where(o => o.OrderStatus == 1);

                // Output
                foreach (var o in completedOrders)
                {
                    Console.WriteLine($"OrderId: {o.OrderId}, Date: {o.OrderDate}, Completed: {o.OrderStatus}");
                }
            }
            break;
            case "20":
            {
                var result = db.OrderItems
            .GroupBy(oi => oi.ProductId)
            .Select(g => new
            {
                ProductName = db.Products.First(p => p.ProductId == g.Key).ProductName,
                TotalQuantitySold = g.Sum(x => x.Quantity)
            });
                foreach (var item in result)
                {
                    Console.WriteLine($"{item.ProductName} - Total Quantity Sold: {item.TotalQuantitySold}");
                }
            }
            break;
        default:
            break;
    }

} while (true);
