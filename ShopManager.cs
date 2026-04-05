using System.Text.Json;
using System.Text.Json.Nodes;
using System.Linq;

namespace ComputerShop;

// Менеджер магазину — керує каталогом та операціями
public class ShopManager
{
    private List<Computer> catalog = new();
    private readonly string filePath = "catalog.json";

    // ─── Конструктор — завантажує дані з файлу при запуску ───────────────────
    public ShopManager()
    {
        LoadFromFile();
    }

    // ─── 1. Додати новий пристрій ─────────────────────────────────────────────
    public void AddDevice(Computer device)
    {
        // Генеруємо новий унікальний ID
        device.Id = catalog.Count > 0 ? catalog.Max(c => c.Id) + 1 : 1;
        catalog.Add(device);
        SaveToFile();
        Console.WriteLine($"✔ Пристрій успішно додано з ID = {device.Id}.");
    }

    // ─── 2. Видалити пристрій за ID ───────────────────────────────────────────
    public void RemoveById(int id)
    {
        var device = catalog.FirstOrDefault(c => c.Id == id);
        if (device == null)
        {
            Console.WriteLine($"✘ Пристрій з ID = {id} не знайдено.");
            return;
        }

        catalog.Remove(device);
        SaveToFile();
        Console.WriteLine($"✔ Пристрій з ID = {id} видалено.");
    }

    // ─── 3. Змінити ціну пристрою за ID ──────────────────────────────────────
    public void EditPrice(int id, decimal newPrice)
    {
        var device = catalog.FirstOrDefault(c => c.Id == id);
        if (device == null)
        {
            Console.WriteLine($"✘ Пристрій з ID = {id} не знайдено.");
            return;
        }

        device.Price = newPrice;
        SaveToFile();
        Console.WriteLine($"✔ Ціну пристрою ID = {id} оновлено: {newPrice:F2} грн.");
    }

    // ─── 4. Відобразити моделі ПК, відсортовані за ціною (зростання) ─────────
    public void ShowPCsSortedByPrice()
    {
        var pcs = catalog
            .OfType<PC>()
            .OrderBy(pc => pc.Price)
            .ToList();

        if (!pcs.Any())
        {
            Console.WriteLine("Каталог не містить жодного ПК.");
            return;
        }

        Console.WriteLine("\n─── ПК відсортовані за ціною (від дешевшого) ───");
        foreach (var pc in pcs)
            Console.WriteLine(pc);
    }

    // ─── 5. Відобразити лише ноутбуки ────────────────────────────────────────
    public void ShowAllLaptops()
    {
        var laptops = catalog
            .OfType<Laptop>()
            .ToList();

        if (!laptops.Any())
        {
            Console.WriteLine("Каталог не містить жодного ноутбука.");
            return;
        }

        Console.WriteLine("\n─── Усі ноутбуки ───");
        foreach (var laptop in laptops)
            Console.WriteLine(laptop);
    }

    // ─── 6. Вибрати ноутбуки конкретного виробника ────────────────────────────
    public void ShowLaptopsByBrand(string brand)
    {
        var laptops = catalog
            .OfType<Laptop>()
            .Where(l => l.Manufacturer.Equals(brand, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (!laptops.Any())
        {
            Console.WriteLine($"Ноутбуки виробника \"{brand}\" не знайдено.");
            return;
        }

        Console.WriteLine($"\n─── Ноутбуки виробника: {brand} ───");
        foreach (var laptop in laptops)
            Console.WriteLine(laptop);
    }

    // ─── 7. Знайти ПК за обсягом диска ───────────────────────────────────────
    public void FindPCByDisk(string diskSize)
    {
        var pcs = catalog
            .OfType<PC>()
            .Where(pc => pc.Disk.Equals(diskSize, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (!pcs.Any())
        {
            Console.WriteLine($"ПК з диском \"{diskSize}\" не знайдено.");
            return;
        }

        Console.WriteLine($"\n─── ПК з диском {diskSize} ───");
        foreach (var pc in pcs)
            Console.WriteLine(pc);
    }

    // ─── 8. Знайти ноутбуки в наявності ──────────────────────────────────────
    public void ShowAvailableLaptops()
    {
        var laptops = catalog
            .OfType<Laptop>()
            .Where(l => l.IsAvailable)
            .ToList();

        if (!laptops.Any())
        {
            Console.WriteLine("Немає ноутбуків у наявності.");
            return;
        }

        Console.WriteLine("\n─── Ноутбуки в наявності ───");
        foreach (var laptop in laptops)
            Console.WriteLine(laptop);
    }

    // ─── 9. Показати ціну ноутбука зі знижкою ────────────────────────────────
    public void ShowLaptopDiscountedPrice(int id, decimal discount)
    {
        var laptop = catalog
            .OfType<Laptop>()
            .FirstOrDefault(l => l.Id == id);

        if (laptop == null)
        {
            Console.WriteLine($"✘ Ноутбук з ID = {id} не знайдено.");
            return;
        }

        decimal discountedPrice = laptop.GetPriceWithDiscount(discount);
        Console.WriteLine($"\n─── Знижка на ноутбук ID = {id} ───");
        Console.WriteLine($"Виробник : {laptop.Manufacturer}");
        Console.WriteLine($"Оригінальна ціна : {laptop.Price:F2} грн");
        Console.WriteLine($"Знижка           : {discount}%");
        Console.WriteLine($"Ціна зі знижкою  : {discountedPrice:F2} грн");
    }

    // ─── Відобразити весь каталог ─────────────────────────────────────────────
    public void ShowAll()
    {
        if (!catalog.Any())
        {
            Console.WriteLine("Каталог порожній.");
            return;
        }

        Console.WriteLine("\n─── Увесь каталог ───");
        foreach (var item in catalog)
            Console.WriteLine(item);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // Збереження та завантаження даних (JSON)
    // ─────────────────────────────────────────────────────────────────────────

    private void SaveToFile()
    {
        try
        {
            var options = new JsonSerializerOptions { WriteIndented = true };

            // Зберігаємо кожен елемент як JsonNode, додаючи поле "type"
            var jsonArray = new JsonArray();

            foreach (var item in catalog)
            {
                JsonNode? node = null;

                if (item is PC pc)
                {
                    node = JsonSerializer.SerializeToNode(pc, options);
                    node!["type"] = "PC";
                }
                else if (item is Laptop laptop)
                {
                    node = JsonSerializer.SerializeToNode(laptop, options);
                    node!["type"] = "Laptop";
                }

                if (node != null)
                    jsonArray.Add(node);
            }

            File.WriteAllText(filePath, jsonArray.ToJsonString(options));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✘ Помилка збереження: {ex.Message}");
        }
    }

    private void LoadFromFile()
    {
        try
        {
            if (!File.Exists(filePath))
                return;

            string json = File.ReadAllText(filePath);
            var jsonArray = JsonNode.Parse(json)?.AsArray();

            if (jsonArray == null)
                return;

            catalog.Clear();

            foreach (var node in jsonArray)
            {
                if (node == null) continue;
                string type = node["type"]?.GetValue<string>() ?? "";

                if (type == "PC")
                {
                    var pc = node.Deserialize<PC>();
                    if (pc != null) catalog.Add(pc);
                }
                else if (type == "Laptop")
                {
                    var laptop = node.Deserialize<Laptop>();
                    if (laptop != null) catalog.Add(laptop);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"✘ Помилка завантаження файлу: {ex.Message}");
        }
    }
}
