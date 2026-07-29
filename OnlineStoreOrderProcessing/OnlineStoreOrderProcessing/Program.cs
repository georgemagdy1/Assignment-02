namespace OnlineStoreOrderProcessing
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Product> catalog = ProductCatalog.GetCatalog();

            Console.WriteLine("--- Electronics ---");
            List<Product> electronics = ProductOperations.SearchProducts(catalog, p => p.Category == "Electronics");
            foreach (Product p in electronics)
                Console.WriteLine(p.Name + " - $" + p.Price + " (Stock: " + p.Stock + ")");

            Console.WriteLine();
            Console.WriteLine("--- Under $50 ---");
            List<Product> underFifty = ProductOperations.SearchProducts(catalog, p => p.Price < 50);
            foreach (Product p in underFifty)
                Console.WriteLine(p.Name + " - $" + p.Price + " (Stock: " + p.Stock + ")");

            Console.WriteLine();
            Console.WriteLine("--- In Stock ---");
            List<Product> inStock = ProductOperations.SearchProducts(catalog, p => p.Stock > 0);
            foreach (Product p in inStock)
                Console.WriteLine(p.Name + " - $" + p.Price + " (Stock: " + p.Stock + ")");

            Console.WriteLine();
            Console.WriteLine("--- Clothing Under $100 ---");
            List<Product> clothingUnder100 = ProductOperations.SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);
            foreach (Product p in clothingUnder100)
                Console.WriteLine(p.Name + " - $" + p.Price + " (Stock: " + p.Stock + ")");

            Console.WriteLine();
            Console.WriteLine("--- Short Report ---");
            ProductOperations.PrintReport(catalog, p => Console.WriteLine(p.Name + " - $" + p.Price));

            Console.WriteLine();
            Console.WriteLine("--- Detailed Report ---");
            ProductOperations.PrintReport(catalog, p => Console.WriteLine("[" + p.Category + "] " + p.Name + " | Price: $" + p.Price + " | Stock: " + p.Stock));

            Console.WriteLine();
            Console.WriteLine("--- Summary List ---");
            List<string> summaries = ProductOperations.TransformProducts(catalog, p => p.Name + " ($" + p.Price + ")");
            foreach (string s in summaries)
                Console.WriteLine(s);

            Console.WriteLine();
            Console.WriteLine("--- Price Labels ---");
            List<string> labels = ProductOperations.TransformProducts(catalog, p => p.Name + ": " + (p.Price > 100 ? "Expensive!" : "Affordable"));
            foreach (string s in labels)
                Console.WriteLine(s);

            Console.WriteLine();
            Console.WriteLine("--- Low-Stock Alert ---");
            List<Product> lowStock = ProductOperations.FilterProducts(catalog, p => p.Stock < 20);
            foreach (Product p in lowStock)
                Console.WriteLine("[LOW STOCK] " + p.Name + ": only " + p.Stock + " left!");

            Console.ReadKey();
        }
    }
}
