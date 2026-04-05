using ComputerShop;

// ─────────────────────────────────────────────────────────────────────────────
// Інтернет-магазин комп'ютерної техніки
// Лабораторна робота з ООП та LINQ на C#
// ─────────────────────────────────────────────────────────────────────────────

Console.OutputEncoding = System.Text.Encoding.UTF8;

var manager = new ShopManager();

// Наповнюємо тестовими даними лише якщо каталог порожній
SeedDataIfEmpty(manager);

bool running = true;

while (running)
{
    PrintMenu();
    string choice = Console.ReadLine()?.Trim() ?? "";

    switch (choice)
    {
        case "1":
            HandleAddDevice(manager);
            break;

        case "2":
            HandleRemoveDevice(manager);
            break;

        case "3":
            HandleEditPrice(manager);
            break;

        case "4":
            manager.ShowPCsSortedByPrice();
            break;

        case "5":
            manager.ShowAllLaptops();
            break;

        case "6":
            HandleLaptopsByBrand(manager);
            break;

        case "7":
            HandlePCByDisk(manager);
            break;

        case "8":
            manager.ShowAvailableLaptops();
            break;

        case "9":
            HandleLaptopDiscount(manager);
            break;

        case "0":
            manager.ShowAll();
            break;

        case "q":
        case "Q":
            running = false;
            Console.WriteLine("\nДо побачення! Дякуємо за використання системи.");
            break;

        default:
            Console.WriteLine("✘ Невідома команда. Спробуйте ще раз.");
            break;
    }

    if (running)
    {
        Console.WriteLine("\nНатисніть Enter для продовження...");
        Console.ReadLine();
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// Допоміжні методи для меню
// ─────────────────────────────────────────────────────────────────────────────

static void PrintMenu()
{
    Console.Clear();
    Console.WriteLine("╔══════════════════════════════════════════════════════╗");
    Console.WriteLine("║       ІНТЕРНЕТ-МАГАЗИН КОМП'ЮТЕРНОЇ ТЕХНІКИ         ║");
    Console.WriteLine("╠══════════════════════════════════════════════════════╣");
    Console.WriteLine("║  1. Додати новий пристрій                            ║");
    Console.WriteLine("║  2. Видалити пристрій за ID                          ║");
    Console.WriteLine("║  3. Змінити ціну пристрою за ID                     ║");
    Console.WriteLine("║  4. ПК, відсортовані за ціною (зростання)            ║");
    Console.WriteLine("║  5. Усі ноутбуки                                     ║");
    Console.WriteLine("║  6. Ноутбуки за виробником                           ║");
    Console.WriteLine("║  7. Пошук ПК за обсягом диска                        ║");
    Console.WriteLine("║  8. Ноутбуки в наявності                             ║");
    Console.WriteLine("║  9. Ціна ноутбука зі знижкою                         ║");
    Console.WriteLine("║  0. Показати весь каталог                             ║");
    Console.WriteLine("║  Q. Вийти                                            ║");
    Console.WriteLine("╚══════════════════════════════════════════════════════╝");
    Console.Write("Ваш вибір: ");
}

static void HandleAddDevice(ShopManager manager)
{
    Console.WriteLine("\nЩо додати?");
    Console.WriteLine("  1 — ПК");
    Console.WriteLine("  2 — Ноутбук");
    Console.Write("Вибір: ");
    string typeChoice = Console.ReadLine()?.Trim() ?? "";

    try
    {
        if (typeChoice == "1")
        {
            var pc = new PC();
            FillBaseProperties(pc);

            Console.Write("Модель ПК: ");
            pc.Model = Console.ReadLine() ?? "";

            Console.WriteLine("Тип корпусу: 1=ATX  2=MicroATX  3=MiniITX  4=Desktop");
            Console.Write("Вибір: ");
            string caseInput = Console.ReadLine() ?? "1";
            pc.CaseType = caseInput switch
            {
                "2" => CaseType.MicroATX,
                "3" => CaseType.MiniITX,
                "4" => CaseType.Desktop,
                _   => CaseType.ATX
            };

            manager.AddDevice(pc);
        }
        else if (typeChoice == "2")
        {
            var laptop = new Laptop();
            FillBaseProperties(laptop);

            Console.Write("Діагональ екрану (дюймів, напр. 15.6): ");
            laptop.ScreenDiagonal = double.Parse(Console.ReadLine() ?? "15.6");

            Console.Write("Динаміки (напр. Stereo 2W): ");
            laptop.Speakers = Console.ReadLine() ?? "";

            manager.AddDevice(laptop);
        }
        else
        {
            Console.WriteLine("✘ Невідомий тип пристрою.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✘ Помилка вводу: {ex.Message}");
    }
}

static void FillBaseProperties(Computer device)
{
    Console.Write("Виробник (напр. ASUS, Dell, HP): ");
    device.Manufacturer = Console.ReadLine() ?? "";

    Console.Write("ОЗП (ГБ, напр. 16): ");
    device.Ram = int.Parse(Console.ReadLine() ?? "8");

    Console.Write("Диск (напр. 512GB або 1TB): ");
    device.Disk = Console.ReadLine() ?? "";

    Console.Write("Кількість ядер процесора: ");
    device.Cores = int.Parse(Console.ReadLine() ?? "4");

    Console.Write("Ціна (грн): ");
    device.Price = decimal.Parse(Console.ReadLine() ?? "0");

    Console.Write("В наявності? (1=так / 0=ні): ");
    device.IsAvailable = (Console.ReadLine()?.Trim() == "1");
}

static void HandleRemoveDevice(ShopManager manager)
{
    Console.Write("Введіть ID пристрою для видалення: ");
    try
    {
        int id = int.Parse(Console.ReadLine() ?? "0");
        manager.RemoveById(id);
    }
    catch
    {
        Console.WriteLine("✘ Невірний формат ID.");
    }
}

static void HandleEditPrice(ShopManager manager)
{
    try
    {
        Console.Write("ID пристрою: ");
        int id = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Нова ціна (грн): ");
        decimal price = decimal.Parse(Console.ReadLine() ?? "0");

        manager.EditPrice(id, price);
    }
    catch
    {
        Console.WriteLine("✘ Невірний формат даних.");
    }
}

static void HandleLaptopsByBrand(ShopManager manager)
{
    Console.Write("Введіть назву виробника (напр. ASUS): ");
    string brand = Console.ReadLine()?.Trim() ?? "";
    manager.ShowLaptopsByBrand(brand);
}

static void HandlePCByDisk(ShopManager manager)
{
    Console.Write("Введіть обсяг диска (напр. 512GB або 1TB): ");
    string disk = Console.ReadLine()?.Trim() ?? "";
    manager.FindPCByDisk(disk);
}

static void HandleLaptopDiscount(ShopManager manager)
{
    try
    {
        Console.Write("ID ноутбука: ");
        int id = int.Parse(Console.ReadLine() ?? "0");

        Console.Write("Відсоток знижки (напр. 10): ");
        decimal discount = decimal.Parse(Console.ReadLine() ?? "0");

        manager.ShowLaptopDiscountedPrice(id, discount);
    }
    catch
    {
        Console.WriteLine("✘ Невірний формат даних.");
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// Початкове наповнення каталогу тестовими даними
// ─────────────────────────────────────────────────────────────────────────────

static void SeedDataIfEmpty(ShopManager manager)
{
    // Перевіряємо через виклик ShowAll — якщо файл вже існує, пропускаємо
    if (File.Exists("catalog.json"))
        return;

    // ПК
    manager.AddDevice(new PC
    {
        Manufacturer = "Dell",
        Ram = 16,
        Disk = "512GB",
        Cores = 8,
        Price = 28500,
        IsAvailable = true,
        Model = "OptiPlex 7090",
        CaseType = CaseType.MicroATX
    });

    manager.AddDevice(new PC
    {
        Manufacturer = "HP",
        Ram = 32,
        Disk = "1TB",
        Cores = 12,
        Price = 45000,
        IsAvailable = true,
        Model = "EliteDesk 800",
        CaseType = CaseType.ATX
    });

    manager.AddDevice(new PC
    {
        Manufacturer = "ASUS",
        Ram = 8,
        Disk = "256GB",
        Cores = 4,
        Price = 15000,
        IsAvailable = false,
        Model = "ROG Strix",
        CaseType = CaseType.MiniITX
    });

    manager.AddDevice(new PC
    {
        Manufacturer = "Lenovo",
        Ram = 16,
        Disk = "1TB",
        Cores = 6,
        Price = 22000,
        IsAvailable = true,
        Model = "ThinkCentre M90q",
        CaseType = CaseType.Desktop
    });

    // Ноутбуки
    manager.AddDevice(new Laptop
    {
        Manufacturer = "ASUS",
        Ram = 16,
        Disk = "512GB",
        Cores = 8,
        Price = 32000,
        IsAvailable = true,
        ScreenDiagonal = 15.6,
        Speakers = "Stereo 2W"
    });

    manager.AddDevice(new Laptop
    {
        Manufacturer = "ASUS",
        Ram = 32,
        Disk = "1TB",
        Cores = 12,
        Price = 55000,
        IsAvailable = false,
        ScreenDiagonal = 17.3,
        Speakers = "Harman Kardon 4W"
    });

    manager.AddDevice(new Laptop
    {
        Manufacturer = "Dell",
        Ram = 8,
        Disk = "256GB",
        Cores = 4,
        Price = 18500,
        IsAvailable = true,
        ScreenDiagonal = 14.0,
        Speakers = "Stereo 1.5W"
    });

    manager.AddDevice(new Laptop
    {
        Manufacturer = "HP",
        Ram = 16,
        Disk = "512GB",
        Cores = 8,
        Price = 26000,
        IsAvailable = true,
        ScreenDiagonal = 15.6,
        Speakers = "Bang & Olufsen 2W"
    });

    Console.WriteLine("✔ Тестові дані успішно завантажено до каталогу.\n");
}
