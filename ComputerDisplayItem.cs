namespace ComputerShopWPF
{
    // Цей клас потрібен ВИКЛЮЧНО для того, щоб красиво малювати таблицю
    public class ComputerDisplayItem
    {
        public int Id { get; set; }
        public string Type { get; set; } // Тут буде писати "PC" або "Laptop"
        public string Manufacturer { get; set; }
        public decimal Price { get; set; }
        public string Details { get; set; } // Сюди ми запхнемо процесори, екрани, корпуси
    }
}