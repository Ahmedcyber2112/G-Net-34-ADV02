namespace G_Net_34_ADV02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> catalog = new()
            {
              new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
              new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
              new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
              new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
              new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
              new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
              new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
              new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
              new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
              new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
           };

            #region Task 01 : Smart Product Search

            //Console.WriteLine("--- Electronics ---");
            //var electronics = InventoryManager.SearchProducts(catalog, p => p.Category == "Electronics");
            //PrintProducts(electronics);

            //Console.WriteLine("\n--- Under $50 ---");
            //var cheap = InventoryManager.SearchProducts(catalog, p => p.Price < 50);
            //PrintProducts(cheap);

            //Console.WriteLine("\n--- In Stock ---");
            //var inStock = InventoryManager.SearchProducts(catalog, p => p.Stock > 0);
            //PrintProducts(inStock);

            //Console.WriteLine("\n--- Clothing Under $100 ---");
            //var cheapClothing = InventoryManager.SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);
            //PrintProducts(cheapClothing);

            //Console.WriteLine("\nPress any key to exit...");
            //Console.ReadKey();




            #endregion
            #region Task 03 : Custom Report Generator
            #region 3.1  Print Reports 
            //Console.WriteLine("--- Short Report ---");
            //InventoryManager.PrintReport(catalog, p =>
            //    Console.WriteLine($"{p.Name} - ${p.Price}"));

            //Console.WriteLine("\n--- Detailed Report ---");
            //InventoryManager.PrintReport(catalog, p =>
            //    Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));

            #endregion

            #region 3.2. Transform Products 
            //Console.WriteLine("--- Summary List ---");
            //var summaries = InventoryManager.TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
            //foreach (var s in summaries) Console.WriteLine(s);

            //Console.WriteLine("\n--- Price Labels ---");
            //var labels = InventoryManager.TransformProducts(catalog, p =>
            //    $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");
            //foreach (var l in labels) Console.WriteLine(l);

            #endregion

            #region 3.3. Filter Products 
            Console.WriteLine("--- Low-Stock Alert ---");

            var lowStockProducts = InventoryManager.FilterProducts(catalog, p => p.Stock < 20);

            foreach (var p in lowStockProducts)
            {
                Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
            }
            #endregion
            #endregion

        }


        #region Task1
        static void PrintProducts(List<Product> products)
        {
            if (products.Count == 0)
            {
                Console.WriteLine("No products found.");
                return;
            }

            foreach (var p in products)
            {
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");
            }
        } 
        #endregion

    }
}
