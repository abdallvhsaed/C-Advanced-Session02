namespace C__Advanced_Session02
{
    using System;
    using System.Collections.Generic;

    namespace ShopMaster
    {
        public class Product
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Category { get; set; } = string.Empty; // "Electronics", "Clothing", "Food", "Books"
            public double Price { get; set; }
            public int Stock { get; set; }
        }

        internal class Program
        {
            static void Main()
            {
                // Shared starter catalog[cite: 2]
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

                // =========================================================
                // Task 01: Smart Product Search[cite: 3]
                // =========================================================

                // Func<Product, bool> is used because the search needs a reusable predicate returning bool[cite: 3].
                var electronics = SearchProducts(catalog, delegate (Product p) { return p.Category == "Electronics"; });
                PrintProductSection("--- Electronics ---", electronics);

                var under50 = SearchProducts(catalog, delegate (Product p) { return p.Price < 50; });
                PrintProductSection("--- Under $50 ---", under50);

                var inStock = SearchProducts(catalog, delegate (Product p) { return p.Stock > 0; });
                PrintProductSection("--- In Stock ---", inStock);

                var clothingUnder100 = SearchProducts(catalog, delegate (Product p)
                {
                    return p.Category == "Clothing" && p.Price < 100;
                });
                PrintProductSection("--- Clothing Under $100 ---", clothingUnder100);

                // =========================================================
                // Task 03: Custom Report Generator[cite: 4]
                // =========================================================

                // 3.1 Print Reports — Action<Product> encapsulates a void method taking 1 argument (side-effect/output)[cite: 4].
                Console.WriteLine("--- Short Report ---");
                PrintReport(catalog, delegate (Product p)
                {
                    Console.WriteLine($"{p.Name} - ${p.Price}");
                });

                Console.WriteLine("\n--- Detailed Report ---");
                PrintReport(catalog, delegate (Product p)
                {
                    Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}");
                });

                // 3.2 Transform Products — Func<Product, TResult> maps each Product to a new generic type TResult[cite: 5].
                Console.WriteLine("\n--- Summary List ---");
                List<string> summaryList = TransformProducts(catalog, delegate (Product p)
                {
                    return $"{p.Name} (${p.Price})";
                });
                PrintItems(summaryList);

                Console.WriteLine("\n--- Price Labels ---");
                List<string> priceLabels = TransformProducts(catalog, delegate (Product p)
                {
                    string label = p.Price > 100 ? "Expensive!" : "Affordable";
                    return $"{p.Name}: {label}";
                });
                PrintItems(priceLabels);

                // 3.3 Filter Products — Predicate<Product> specifically expresses a boolean condition on Product[cite: 6].
                Console.WriteLine("\n--- Low-Stock Alert ---");
                List<Product> lowStock = FilterProducts(catalog, delegate (Product p)
                {
                    return p.Stock < 20;
                });
                PrintReport(lowStock, delegate (Product p)
                {
                    Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
                });
            }

            // Generic helper demonstrating type-safe filtering across any entity T.
            static List<T> FilterGeneric<T>(List<T> items, Func<T, bool> condition)
            {
                List<T> result = new();
                foreach (T item in items)
                {
                    if (condition(item))
                    {
                        result.Add(item);
                    }
                }
                return result;
            }

            // Task 01: Uses Func<Product, bool> so callers can pass any inline filter without modifying the method[cite: 3].
            static List<Product> SearchProducts(List<Product> products, Func<Product, bool> predicate)
            {
                return FilterGeneric(products, predicate);
            }

            // Task 3.1: Uses Action<Product> because formatting/printing has no return value[cite: 4].
            static void PrintReport(List<Product> products, Action<Product> action)
            {
                foreach (Product product in products)
                {
                    action(product);
                }
            }

            // Task 3.2: Uses generic Func<Product, TResult> so output projection can return string or any other type[cite: 5].
            static List<TResult> TransformProducts<TResult>(List<Product> products, Func<Product, TResult> transformer)
            {
                List<TResult> results = new();
                foreach (Product product in products)
                {
                    results.Add(transformer(product));
                }
                return results;
            }

            // Task 3.3: Uses Predicate<Product> to match the assignment's explicit delegate requirement[cite: 6].
            static List<Product> FilterProducts(List<Product> products, Predicate<Product> match)
            {
                List<Product> matches = new();
                foreach (Product product in products)
                {
                    if (match(product))
                    {
                        matches.Add(product);
                    }
                }
                return matches;
            }

            static void PrintProductSection(string header, List<Product> products)
            {
                Console.WriteLine(header);
                foreach (Product p in products)
                {
                    Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");
                }
                Console.WriteLine();
            }

            static void PrintItems<T>(IEnumerable<T> items)
            {
                foreach (T item in items)
                {
                    Console.WriteLine(item);
                }
            }
        }
    }
}
