using System.Text.Json;
using System.Text.Json.Nodes;
using System.IO;

namespace ComputerShopWPF;

public class ShopManager
{
    private List<Computer> catalog = new();
    private readonly string filePath = "catalog.json";

    public ShopManager()
    {
        LoadFromFile();
    }

    // ─── Зверни увагу: раніше тут був Console.WriteLine ─────────────────────
    public void AddDevice(Computer device)
    {
        device.Id = catalog.Count > 0 ? catalog.Max(c => c.Id) + 1 : 1;
        catalog.Add(device);
        SaveToFile();
    }

    // ─── Зверни увагу: тепер повертає bool (вийшло чи ні) ───────────────────
    public bool RemoveById(int id)
    {
        var device = catalog.FirstOrDefault(c => c.Id == id);
        if (device == null)
            return false; // Не знайшли — повертаємо брехню (офіціант скаже клієнту про помилку)

        catalog.Remove(device);
        SaveToFile();
        return true; // Знайшли і видалили — повертаємо правду
    }

    public bool EditPrice(int id, decimal newPrice)
    {
        var device = catalog.FirstOrDefault(c => c.Id == id);
        if (device == null)
            return false;

        device.Price = newPrice;
        SaveToFile();
        return true;
    }

    // ─── Зверни увагу: замість друку повертаємо СПИСОК (List) ───────────────
    public List<Computer> GetAll() => catalog.ToList();

    public List<PC> GetPCsSortedByPrice()
    {
        return catalog.OfType<PC>().OrderBy(pc => pc.Price).ToList();
    }

    public List<Laptop> GetAllLaptops()
    {
        return catalog.OfType<Laptop>().ToList();
    }

    public List<Laptop> GetLaptopsByBrand(string brand)
    {
        return catalog.OfType<Laptop>()
            .Where(l => l.Manufacturer.Equals(brand, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<PC> GetPCByDisk(string diskSize)
    {
        return catalog.OfType<PC>()
            .Where(pc => pc.Disk.Equals(diskSize, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Laptop> GetAvailableLaptops()
    {
        return catalog.OfType<Laptop>().Where(l => l.IsAvailable).ToList();
    }

    // ─── Хитрий трюк: повертаємо одразу два значення (Tuple) ────────────────
    public (Laptop? laptop, decimal discountedPrice) GetLaptopDiscount(int id, decimal discount)
    {
        var laptop = catalog.OfType<Laptop>().FirstOrDefault(l => l.Id == id);
        if (laptop == null)
            return (null, 0);

        return (laptop, laptop.GetPriceWithDiscount(discount));
    }

    // ─── Збереження (Тепер викидає помилку нагору, якщо щось не так) ────────
    private void SaveToFile()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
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

            if (node != null) jsonArray.Add(node);
        }

        File.WriteAllText(filePath, jsonArray.ToJsonString(options));
    }

    private void LoadFromFile()
    {
        if (!File.Exists(filePath)) return;

        string json = File.ReadAllText(filePath);
        var jsonArray = JsonNode.Parse(json)?.AsArray();

        if (jsonArray == null) return;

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
}