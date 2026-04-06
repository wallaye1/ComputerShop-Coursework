namespace ComputerShopWPF;
// Клас для настільного ПК
public class PC : Computer
{
    public string Model { get; set; } = string.Empty;
    public CaseType CaseType { get; set; }

    // Перевизначення методу знижки для ПК (знижка менша — лише 80% від заявленої)
    public override decimal GetPriceWithDiscount(decimal discount)
    {
        decimal effectiveDiscount = discount * 0.8m;
        return Price - Price * effectiveDiscount / 100;
    }

    public override string ToString()
    {
        return $"[ПК] {base.ToString()} | Модель: {Model} | Корпус: {CaseType}";
    }
}
