namespace ComputerShopWPF;
// Базовий абстрактний клас для всіх комп'ютерів
public abstract class Computer
{
    public int Id { get; set; }
    public string Manufacturer { get; set; } = string.Empty;
    public int Ram { get; set; }          // ОЗП у гігабайтах
    public string Disk { get; set; } = string.Empty;  // Наприклад: "512GB", "1TB"
    public int Cores { get; set; }        // Кількість ядер процесора
    public decimal Price { get; set; }
    public bool IsAvailable { get; set; }

    // Віртуальний метод — похідні класи можуть його перевизначити
    public virtual decimal GetPriceWithDiscount(decimal discount)
    {
        // discount — відсоток знижки (наприклад, 10 означає 10%)
        return Price - Price * discount / 100;
    }

    // Базовий вивід інформації
    public override string ToString()
    {
        string availability = IsAvailable ? "є в наявності" : "немає в наявності";
        return $"ID: {Id} | {Manufacturer} | ОЗП: {Ram} ГБ | Диск: {Disk} | " +
               $"Ядра: {Cores} | Ціна: {Price:F2} грн | {availability}";
    }
}
