namespace CozyService.Models;

public class Product
{
    public int Id { get; set; }
    public string ModelName { get; set; } = string.Empty;
    public string Material { get; set; } = string.Empty;
    public int StockLevel { get; set; }
    public decimal Price { get; set; }
}