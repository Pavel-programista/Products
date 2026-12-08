
using StoreInventory;

var inventory = new Inventory();

// начални данни
inventory.Add(new Product { Name = "Хляб", Category = "Храни", Price = 1.80m, Quantity = 20 });
inventory.Add(new Product { Name = "Мляко", Category = "Храни", Price = 2.40m, Quantity = 12 });
inventory.Add(new Product { Name = "Сирене", Category = "Храни", Price = 12.50m, Quantity = 4 });
inventory.Add(new Product { Name = "Яйца", Category = "Храни", Price = 0.45m, Quantity = 30 });
inventory.Add(new Product { Name = "Вода", Category = "Напитки", Price = 0.90m, Quantity = 48 });
inventory.Add(new Product { Name = "Сок", Category = "Напитки", Price = 3.20m, Quantity = 3 });
inventory.Add(new Product { Name = "Кафе", Category = "Напитки", Price = 9.80m, Quantity = 6 });
inventory.Add(new Product { Name = "Чай", Category = "Напитки", Price = 4.50m, Quantity = 2 });

while (true)
{
    Console.WriteLine("\n=== Склад ===");
    Console.WriteLine("1 Всички продукти");
    Console.WriteLine("2 Добави продукт");
    Console.WriteLine("3 Премахни продукт");
    Console.WriteLine("4 Търси продукт");
    Console.WriteLine("5 Справки");
    Console.WriteLine("6 Сортирай по цена");
    Console.WriteLine("7 Продукти от категория");
    Console.WriteLine("0 Изход");
    Console.Write("Избор: ");

    int choice = int.Parse(Console.ReadLine());

    if (choice == 0)
    {
        break;
    }
    else if (choice == 1)
    {
        foreach (Product product in inventory.GetAll())
        {
            Console.WriteLine(product);
        }

        Console.WriteLine("Общо: " + inventory.Count + " продукта");
    }
    else if (choice == 2)
    {
        Console.Write("Име: ");
        string name = Console.ReadLine();

        Console.Write("Категория: ");
        string category = Console.ReadLine();

        Console.Write("Цена: ");
        decimal price = decimal.Parse(Console.ReadLine());

        Console.Write("Количество: ");
        int quantity = int.Parse(Console.ReadLine());

        Product product = new Product
        {
            Name = name,
            Category = category,
            Price = price,
            Quantity = quantity
        };

        inventory.Add(product);
    }
    else if (choice == 3)
    {
        Console.Write("Име: ");
        string name = Console.ReadLine();

        if (inventory.Remove(name))
        {
            Console.WriteLine("Премахнат.");
        }
        else
        {
            Console.WriteLine("Няма такъв продукт.");
        }
    }
    else if (choice == 4)
    {
        Console.Write("Име: ");
        string name = Console.ReadLine();

        Product product = inventory.Find(name);

        if (product != null)
        {
            Console.WriteLine(product);
        }
        else
        {
            Console.WriteLine("Няма такъв продукт.");
        }
    }
    else if (choice == 5)
    {
        Console.WriteLine("Обща стойност: " + Reports.TotalValue(inventory.GetAll()).ToString("F2") + " лв.");

        Product mostExpensive = Reports.MostExpensive(inventory.GetAll());

        Console.WriteLine("Най-скъп продукт: " + mostExpensive);

        Console.WriteLine("Под 5 броя:");

        foreach (Product product in Reports.LowStock(inventory.GetAll(), 5))
        {
            Console.WriteLine(product);
        }
    }
    else if (choice == 6)
    {
        foreach (Product product in Sorter.SortByPrice(inventory.GetAll()))
        {
            Console.WriteLine(product);
        }
    }
    else if (choice == 7)
    {
        Console.Write("Категория: ");
        string category = Console.ReadLine();

        foreach (Product product in Reports.ByCategory(inventory.GetAll(), category))
        {
            Console.WriteLine(product);
        }
    }
    else
    {
        Console.WriteLine("Няма такава опция.");
    }
}
