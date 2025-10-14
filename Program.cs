using Microsoft.EntityFrameworkCore;
using Scaffolding.Data;
using Scaffolding.Models;

namespace Scaffolding
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext _db = new();
            var Customers = _db.Customers.AsQueryable();
            var Orders = _db.Orders.AsQueryable();
            var Products = _db.Products.AsQueryable();
            var Categories = _db.Categories.AsQueryable();
            var Stocks = _db.Stocks.AsQueryable();
            var OrderItems = _db.OrderItems.AsQueryable();
            var Staffs = _db.Staffs.AsQueryable();
            var Brands = _db.Brands.AsQueryable();
            var Stores = _db.Stores.AsQueryable();

            //1
            var customers2 = _db.Customers.Select(e => new
            {
                e.FirstName,
                e.LastName,
                e.Email,
            });

            foreach (var item in Customers)
            {
                Console.WriteLine($"FirstName: {item.FirstName} ,LastName:{item.LastName}, Email:{item.Email}");
            }

            //2
            Orders = Orders.Where(e => e.StaffId == 3);

            foreach (var item in Orders)
            {
                Console.WriteLine($"Id:{item}");
            }

            //3
            var result = from p in Products
                         join c in Categories
                         on p.CategoryId equals c.CategoryId
                         where c.CategoryName == "Mountain Bikes"
                         select p;

            foreach (var item in Products)
            {
                Console.WriteLine($"product{item.ProductId}: {item}");
            }

            //4
            var ordersPerStore =
            from s in Stores
            join o in Orders
            on s.StoreId equals o.StoreId into storeOrders
            select new
            {
                StoreName = s.StoreName,
                TotalOrders = storeOrders.Count()
            };

            foreach (var item in ordersPerStore)
            {
                Console.WriteLine($"Store: {item.StoreName}, Total Orders: {item.TotalOrders}");
            }



            //5
            Orders = Orders.Where(e => e.ShippedDate == null);
            foreach (var item in Orders)
            {
                Console.WriteLine($"{item}");
            }

            //6
            var Customer = _db.Customers.Select(e => new
            {
                e.FirstName,
                e.LastName,
                OrderCount = e.Orders.Count(),
            });

            foreach(var item in Customer)
            {
                Console.WriteLine($"Full name:{item.FirstName} {item.LastName}, number of orders:{item.OrderCount}");
            }

            //7
            Products = Products.Where(e => e.OrderItems == null);

            foreach(var item in Products)
            {
                Console.WriteLine($"product: {item}");
            }

            //8
            var output =  from s in Stocks
                          join p in Products
                          on s.ProductId equals p.ProductId
                          where s.Quantity < 5
                          select new {p.ProductId ,p.ProductName };

            foreach (var item in output)
            {
                Console.WriteLine($"product{item.ProductId}: {item.ProductName}");
            }

            //9
            var Product = _db.Products.First();
            if(Product is not null)
            {
                Console.WriteLine($"ProductId:{Product.ProductId}, ProductName: {Product.ProductName} ,List Price:{Product.ListPrice},ModelYear:{Product.ModelYear}");
            }
            //10
            Products = Products.Where(e=>e.ModelYear == 2000);
            foreach (var item in Products)
            {
                Console.WriteLine($"{item.ProductId},{item.ProductName},{item.ListPrice},{item.ModelYear}");
            }

            //11
            var productOrderCounts =
                from p in Products
                join oi in OrderItems
                on p.ProductId equals oi.ProductId into productOrders
                select new
                {
                    p.ProductId,
                    p.ProductName,
                    OrderCount = productOrders.Count()
                };

                foreach (var item in productOrderCounts)
                {
                    Console.WriteLine($"Product: {item.ProductName}, Number of Orders: {item.OrderCount}");
                }

            //12  Count the number of products in a specific category
            var ProductsInCategories =
                from c in Categories
                join p in Products
                on c.CategoryId equals p.CategoryId into productCategories
                select new
                {
                    c.CategoryName,
                    ProductsCount = productCategories.Count(),
                };

            foreach (var item in ProductsInCategories)
            {
                Console.WriteLine($"CategoryName:{item.CategoryName} ,Products Count:{item.ProductsCount}");
            }

            //13
            var avgListPrice = _db.Products.Average(e => e.ListPrice);
            Console.WriteLine($"Average List Price: {avgListPrice}");

            //14 - Retrieve a specific product from the products table by ID.
             void FindByID(int id) {
                var PK = _db.Products.Find(id);
                Console.WriteLine($"Product Name:{PK.ProductName},List Price:{PK.ListPrice},Model Year:{PK.ModelYear}");
            }


            //15 - List all products that were ordered with a quantity greater than 3 in any order.
            var productOrderCounts2 =
               from p in Products
               join oi in OrderItems
               on p.ProductId equals oi.ProductId
               where oi.Quantity >3
               select new
               {
                   p.ProductName,
                   p.ModelYear,
                   p.ListPrice
               };

            foreach (var item in productOrderCounts2)
            {
                Console.WriteLine($"Product Name:{item.ProductName}, Model Year:{item.ModelYear},List Price:{item.ListPrice}");
            }

            //16 - Display each staff member’s name and how many orders they processed
            var StaffOrders =
                from s in Staffs
                join o in Orders
                on s.StaffId equals o.StaffId into output3
                select new {
                    s.FirstName, s.LastName,
                    NoOfOrders = output3.Count()
                };
            foreach(var item in StaffOrders)
            {
                Console.WriteLine($"Staff Name: {item.FirstName} {item.LastName},Number of orders:{item.NoOfOrders}");
            }


            //17  List active staff members only (active = true) along with their phone numbers.
            Staffs = Staffs.Where(e => e.Active ==1);
            foreach (var item in Staffs)
            {
                Console.WriteLine($"{item.FirstName}{item.LastName} ---> {item.Phone}");
            }

            //18 -List all products with their brand name and category name.
            var ProductsBrandCategory =
                from p in Products
                join b in Brands
                on p.BrandId equals b.BrandId
                join c in Categories
                on p.CategoryId equals c.CategoryId
                select new
                {
                    p.ProductName,
                    b.BrandName,
                    c.CategoryName
                };

            foreach (var item in ProductsBrandCategory)
            {
                Console.WriteLine($"Product Name: {item.ProductName},Brand Name:{item.BrandName},Category Name:{item.CategoryName}");
            }
            //19 -Retrieve orders that are completed.
            void Stock(int x) {
                Orders = Orders.Where(e => e.OrderStatus == x);
                foreach (var item in Orders)
                {
                    Console.WriteLine($"{item.OrderDate}");
                }
            }
            //20 -List each product with the total quantity sold (sum of quantity from order_items)
               var ProductsSold =
               from p in Products
               join oi in OrderItems
               on p.ProductId equals oi.ProductId into TotalQuantitySold
               select new
               {
                   p.ProductName,
                   sum = TotalQuantitySold.Sum(e => e.Quantity)
               };

            foreach (var item in ProductsSold)
            {
                Console.WriteLine($"Product Name:{item.ProductName}, total quantity sold:{item.sum}");
            }

        }
    }
}
