using Ass11;

// ===================== Task 01: =====================
// Delegate type used: Func<Product, bool>
// Why: the filter takes a Product and returns true/false, so Func<Product,bool> fits exactly.
// The caller passes ANY condition (lambda), so this method never needs to change.
static List<Product> SearchProducts(List<Product> products, Func<Product, bool> condition)
{
    List<Product> result = new List<Product>();
    foreach (Product p in products)
    {
        if (condition(p))
            result.Add(p);
    }
    return result;
}

// ===================== Task 03.1:=====================
// Delegate type used: Action<Product>
// Why: we only want to DO something with each product (print it) and return nothing -> Action.
static void PrintReport(List<Product> products, Action<Product> action)
{
    foreach (Product p in products)
        action(p);
}

// ===================== Task 03.2: =====================
// Delegate type used: Func<Product, string>
// Why: we take a Product and RETURN a value (a string) built from it -> Func.
static List<string> TransformProducts(List<Product> products, Func<Product, string> transform)
{
    List<string> result = new List<string>();
    foreach (Product p in products)
        result.Add(transform(p));
    return result;
}

// ===================== Task 03.3:=====================
// Delegate type used: Predicate<Product>
// Why: a Predicate is a delegate that takes one value and returns bool -> a pure condition check.
static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
{
    List<Product> result = new List<Product>();
    foreach (Product p in products)
    {
        if (condition(p))
            result.Add(p);
    }
    return result;
}


List<Product> catalog = new()
{
    new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
    new Product { Id=2,Name="Phone", Category="Electronics", Price=800, Stock=25 },
    new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
    new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
    new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
    new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
    new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
    new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
    new Product { Id=9,Name="Headphones", Category="Electronics", Price=150, Stock=40 },
    new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
};

// ---------- Task 01 ----------
Console.WriteLine("--- Electronics ---");
List<Product> electronics = SearchProducts(catalog, p => p.Category == "Electronics");
foreach (Product item in electronics)
    Console.WriteLine($"{item.Name} - ${item.Price} (Stock: {item.Stock})");

Console.WriteLine("--- Under $50 ---");
List<Product> cheap = SearchProducts(catalog, p => p.Price < 50);
foreach (Product item in cheap)
    Console.WriteLine($"{item.Name} - ${item.Price} (Stock: {item.Stock})");

Console.WriteLine("--- In Stock ---");
List<Product> inStock = SearchProducts(catalog, p => p.Stock > 0);
foreach (Product item in inStock)
    Console.WriteLine($"{item.Name} - ${item.Price} (Stock: {item.Stock})");

Console.WriteLine("--- Clothing Under $100 ---");
List<Product> clothingUnder100 = SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);
foreach (Product item in clothingUnder100)
    Console.WriteLine($"{item.Name} - ${item.Price} (Stock: {item.Stock})");

// ---------- Task 03.1 ----------
Console.WriteLine("--- Short Report ---");
PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

Console.WriteLine("--- Detailed Report ---");
PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));

// ---------- Task 03.2 ----------
Console.WriteLine("--- Summary List ---");
List<string> summaries = TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
foreach (string s in summaries)
    Console.WriteLine(s);

Console.WriteLine("--- Price Labels ---");
List<string> labels = TransformProducts(catalog, p => p.Price > 100 ? "Expensive!" : "Affordable");
for (int i = 0; i < catalog.Count; i++)
    Console.WriteLine($"{catalog[i].Name}: {labels[i]}");

// ---------- Task 03.3 ----------
Console.WriteLine("--- Low-Stock Alert ---");
List<Product> lowStock = FilterProducts(catalog, p => p.Stock < 20);
foreach (Product item in lowStock)
    Console.WriteLine($"[LOW STOCK] {item.Name}: only {item.Stock} left!");