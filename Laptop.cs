namespace ComputerShopWPF;
// Клас для ноутбуків
public class Laptop : Computer
{
    public double ScreenDiagonal { get; set; }  // Діагональ екрану в дюймах
    public string Speakers { get; set; } = string.Empty;

    // Перевизначення методу знижки для ноутбука (повна знижка)
    public override decimal GetPriceWithDiscount(decimal discount)
    {
        return Price - Price * discount / 100;
    }

    public override string ToString()
    {
        return $"[Ноутбук] {base.ToString()} | Діагональ: {ScreenDiagonal}\" | Динаміки: {Speakers}";
    }
}
