namespace c_advanced_session02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
            {
                List<Product> result = new();

                foreach (Product product in products)
                {
                    if (filter(product))
                        result.Add(product);
                }

                return result;
            }


            static void PrintReport(List<Product> products, Action<Product> print)
            {
                foreach (Product product in products)
                    print(product);
            }
            static List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
            {
                List<string> result = new();

                foreach (Product product in products)
                    result.Add(transform(product));

                return result;
            }
            static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
            {
                List<Product> result = new();

                foreach (Product product in products)
                {
                    if (condition(product))
                        result.Add(product);
                }

                return result;
            }
            List<Product> catalog = new()
            {
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
                new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
                new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
                new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
                new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
                new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
                new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
                new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
                new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },
                new Product { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
            };

            // ---------- Task 01 ----------
            // One Action reused to print search results
            Action<Product> printSearchResult =
                p => Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

            Console.WriteLine("--- Electronics ---");
            PrintReport(SearchProducts(catalog, p => p.Category == "Electronics"), printSearchResult);

            Console.WriteLine("\n--- Under $50 ---");
            PrintReport(SearchProducts(catalog, p => p.Price < 50), printSearchResult);

            Console.WriteLine("\n--- In Stock ---");
            PrintReport(SearchProducts(catalog, p => p.Stock > 0), printSearchResult);

            Console.WriteLine("\n--- Clothing Under $100 ---");
            PrintReport(SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100), printSearchResult);

            // ---------- Task 03.1 ----------
            // Scenario 1: Short Report
            Console.WriteLine("\n--- Short Report ---");
            PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

            // Scenario 2: Detailed Report
            Console.WriteLine("\n--- Detailed Report ---");
            PrintReport(catalog, p => Console.WriteLine(
                $"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));

            // ---------- Task 03.2 ----------
            // Scenario 3: Summary List
            Console.WriteLine("\n--- Summary List ---");
            List<string> summaries = TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
            foreach (string summary in summaries)
                Console.WriteLine(summary);

            // Scenario 4: Price Labels
            Console.WriteLine("\n--- Price Labels ---");
            List<string> labels = TransformProducts(catalog,
                p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");
            foreach (string label in labels)
                Console.WriteLine(label);

            // ---------- Task 03.3 ----------
            // Scenario 5: Low-Stock Alert
            Console.WriteLine("\n--- Low-Stock Alert ---");
            List<Product> lowStock = FilterProducts(catalog, p => p.Stock < 20);
            PrintReport(lowStock, p => Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!"));
        }
    }
}

   